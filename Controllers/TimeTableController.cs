using AttendanceStudent.DTOs.TimeTableDTO;
using AttendanceStudent.DTOs.ScheduleDTOs;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace AttendanceStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TimeTableController : ControllerBase
    {
        private readonly UnitWork _unit;
        private readonly IMapper _mapper;

        public TimeTableController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL TimeTableS ======================

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieves all TimeTables",
            Description = "Fetches a list of all TimeTables in the school"
        )]
        [SwaggerResponse(200, "Successfully retrieved the list of TimeTables", typeof(List<SelectTimeTableDTO>))]
        [SwaggerResponse(404, "No TimeTables found")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAll()
        {
            var TimeTables = await _unit.Context.TimeTables
                .Include(t => t.DaySchedules)
                    .ThenInclude(ds => ds.SubjectsScheduled)
                        .ThenInclude(sds => sds.Subject)
                .Include(t => t.Class)
                .ToListAsync();

            if (TimeTables == null || TimeTables.Count == 0)
                return NotFound("No TimeTables found.");

            var dto = _mapper.Map<List<SelectTimeTableDTO>>(TimeTables);
            return Ok(dto);
        }

        // ====================== GET TimeTable BY ID ======================

        [HttpGet("{id:int}")]
        [SwaggerOperation(
            Summary = "Retrieves a TimeTable by ID",
            Description = "Fetches a single TimeTable with its schedule based on its unique ID"
        )]
        [SwaggerResponse(200, "Successfully retrieved the TimeTable", typeof(SelectTimeTableDTO))]
        [SwaggerResponse(404, "TimeTable not found")]
        [Produces("application/json")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var TimeTable = await _unit.Context.TimeTables
                .Include(t => t.DaySchedules)
                    .ThenInclude(ds => ds.SubjectsScheduled)
                        .ThenInclude(sds => sds.Subject)
                .Include(t => t.Class)
                .FirstOrDefaultAsync(t => t.TimeTableId == id);

            if (TimeTable == null)
                return NotFound($"No TimeTable found with Id {id}.");

            var dto = _mapper.Map<SelectTimeTableDTO>(TimeTable);
            return Ok(dto);
        }

        // ====================== CREATE TimeTable ======================

        [HttpPost]
        [SwaggerOperation(
            Summary = "Creates a new TimeTable",
            Description = "Creates a new TimeTable for a specific class"
        )]
        [SwaggerResponse(201, "The TimeTable was created", typeof(SelectTimeTableDTO))]
        [SwaggerResponse(400, "The TimeTable data is invalid")]
        public async Task<IActionResult> Create([FromBody] AddTimeTableDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check class tồn tại
            var @class = await _unit.Context.Classes.FindAsync(dto.ClassID);
            if (@class == null)
                return BadRequest($"Class with ID {dto.ClassID} not found.");

            // Đảm bảo mỗi class chỉ có 1 TimeTable
            var existing = await _unit.Context.TimeTables
                .FirstOrDefaultAsync(t => t.ClassId == dto.ClassID);
            if (existing != null)
                return BadRequest("This class already has a TimeTable.");

            var TimeTable = new TimeTable
            {
                CreatedDate = DateTime.UtcNow,
                ClassId = @class.ClassID
            };

            _unit.Context.TimeTables.Add(TimeTable);
            await _unit.Context.SaveChangesAsync();

            var result = _mapper.Map<SelectTimeTableDTO>(TimeTable);
            return CreatedAtAction(nameof(GetById), new { id = TimeTable.TimeTableId }, result);
        }

        // ====================== UPDATE TimeTable ======================

        [HttpPut]
        [SwaggerOperation(
            Summary = "Edit an existing TimeTable",
            Description = "Updates an existing TimeTable (e.g., change its class)"
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "TimeTable updated successfully.", typeof(SelectTimeTableDTO))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid TimeTable data.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "TimeTable not found.")]
        public async Task<IActionResult> Update([FromBody] EditTimeTableDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var TimeTable = await _unit.Context.TimeTables.FindAsync(dto.TimeTableId);
            if (TimeTable == null)
                return NotFound("TimeTable not found.");

            // Nếu đổi ClassID
            if (dto.ClassID != Guid.Empty && dto.ClassID != TimeTable.ClassId)
            {
                var @class = await _unit.Context.Classes.FindAsync(dto.ClassID);
                if (@class == null)
                    return BadRequest($"Class with ID {dto.ClassID} not found.");

                var existing = await _unit.Context.TimeTables
                    .FirstOrDefaultAsync(t =>
                        t.ClassId == dto.ClassID &&
                        t.TimeTableId != dto.TimeTableId);

                if (existing != null)
                    return BadRequest("Another TimeTable already exists for this class.");

                TimeTable.ClassId = dto.ClassID;
            }

            await _unit.Context.SaveChangesAsync();

            var result = _mapper.Map<SelectTimeTableDTO>(TimeTable);
            return Ok(result);
        }

        // ====================== DELETE TimeTable ======================

        [HttpDelete("{id:int}")]
        [SwaggerOperation(
            Summary = "Delete a TimeTable",
            Description = "Deletes a TimeTable by its ID. Requires admin privileges."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "TimeTable deleted successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "TimeTable not found.")]
        [Produces("application/json")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var TimeTable = await _unit.Context.TimeTables
                .Include(t => t.DaySchedules)
                    .ThenInclude(ds => ds.SubjectsScheduled)
                .FirstOrDefaultAsync(t => t.TimeTableId == id);

            if (TimeTable == null)
                return NotFound($"No TimeTable found with Id {id}.");

            // Tuỳ chiến lược xoá: ở đây chỉ xoá TimeTable,
            // DaySchedule sẽ được xử lý theo DeleteBehavior bạn cấu hình (hiện đang SetNull).
            _unit.Context.TimeTables.Remove(TimeTable);
            await _unit.Context.SaveChangesAsync();

            return Ok("TimeTable deleted successfully.");
        }
    }
}
