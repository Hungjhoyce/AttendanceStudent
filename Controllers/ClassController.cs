using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttendanceStudent.DTOs.ClassDTO;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace AttendanceStudent.Controllers
{
    [Route("api/classes")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ClassController : ControllerBase
    {
        private readonly UnitWork _unit;
        private readonly IMapper _mapper;

        public ClassController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL CLASSES ======================

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieves all Classes",
            Description = "Fetches a list of all Classes in the school"
        )]
        [SwaggerResponse(200, "Successfully retrieved the list of Classes", typeof(List<SelectClassDTO>))]
        [SwaggerResponse(404, "No classes found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectAllClasses()
        {
            var classes = await _unit.ClassRepo.selectAll();

            if (classes == null || classes.Count == 0)
                return NotFound("No classes found.");

            var classDTOs = _mapper.Map<List<SelectClassesDTO>>(classes);
            return Ok(classDTOs);
        }

        // ====================== GET CLASS BY ID ======================

        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Retrieves a class by ID", Description = "Fetches a single class details based on its unique ID")]
        [SwaggerResponse(200, "Successfully retrieved the class", typeof(SelectClassDTO))]
        [SwaggerResponse(404, "Class not found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectClassById(Guid id)
        {
            var Class = await _unit.ClassRepo.selectById(id);

            if (Class == null)
                return NotFound("Class not found.");

            var classDTO = _mapper.Map<SelectClassDTO>(Class);
            return Ok(classDTO);
        }

        // ====================== CREATE CLASS ======================

        [HttpPost]
        [SwaggerOperation(
            Summary = "Creates a new Class",
            Description = "Adds a new Class info to the system. Requires admin privileges."
        )]
        [SwaggerResponse(201, "The Class was created")]
        [SwaggerResponse(400, "The Class data is invalid")]
        public async Task<IActionResult> addClass([FromBody] AddClassDTO classDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data provided.");

            // Map DTO -> Entity
            var newClass = _mapper.Map<Class>(classDTO);

            // Gán Students nếu có
            //if (classDTO.StudentsIds != null && classDTO.StudentsIds.Any())
            //{
            //    var studentIds = classDTO.StudentsIds.ToList(); // List<Guid>

            //    var Students = await _unit.Context.Students
            //        .Where(s => studentIds.Contains(s.Id))
            //        .ToListAsync();

            //    newClass.Students = Students;
            //}

            await _unit.ClassRepo.add(newClass);
            await _unit.Save();

            var createdDto = _mapper.Map<SelectClassDTO>(newClass);

            return CreatedAtAction(
                nameof(selectClassById),
                new { id = newClass.ClassID },
                createdDto
            );
        }

        // ====================== EDIT CLASS ======================

        [HttpPut]
        [SwaggerOperation(Summary = "Edit an existing Class", Description = "Updates an existing Class with new details. Requires admin privileges.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Class updated successfully.")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid Class data.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Class not found.")]
        [Produces("application/json")]
        [Consumes("application/json")]
        public async Task<IActionResult> editClass([FromBody] EditClassDTO classDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data provided.");

            var Class = await _unit.ClassRepo.selectById(classDTO.ClassID);
            if (Class == null)
                return NotFound("Class not found.");

            // Map các field cơ bản (ClassName, ClassSize, ...)
            _mapper.Map(classDTO, Class);

            // Nếu DTO có danh sách học sinh
            if (classDTO.StudentsIds != null && classDTO.StudentsIds.Any())
            {
                var studentIds = classDTO.StudentsIds.ToList(); // List<Guid>

                // Lấy tất cả student theo Id
                var Students = await _unit.Context.Students
                    .Where(s => studentIds.Contains(s.Id))
                    .ToListAsync();

                if (classDTO.flagAddOrOverwrite)
                {
                    // Ghi đè toàn bộ danh sách học sinh
                    Class.Students.Clear();
                    Class.Students = Students;
                }
                else
                {
                    // Chỉ thêm mới, không xoá cái cũ
                    foreach (var st in Students)
                    {
                        if (!Class.Students.Any(x => x.Id == st.Id))
                        {
                            Class.Students.Add(st);
                        }
                    }
                }
            }

            _unit.ClassRepo.update(Class);
            await _unit.Save();

            return Ok("Class updated successfully.");
        }

        // ====================== DELETE CLASS ======================

        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Delete a Class", Description = "Deletes a Class by its ID. Requires admin privileges.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Class deleted successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Class not found.")]
        [Produces("application/json")]
        public async Task<IActionResult> deleteClassById(Guid id)
        {
            var Class = await _unit.ClassRepo.selectById(id);
            if (Class == null)
                return NotFound("Class not found.");

            _unit.ClassRepo.remove(Class);
            await _unit.Save();

            return Ok("Class deleted successfully.");
        }
    }
}
