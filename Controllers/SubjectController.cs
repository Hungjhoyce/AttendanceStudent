using AttendanceStudent.DTOs.SubjectDTO;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AttendanceStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SubjectController : ControllerBase
    {
        private readonly UnitWork _unit;
        private readonly IMapper _mapper;

        public SubjectController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL ======================

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieves all Subjects",
            Description = "Fetches a list of all Subjects in the school"
        )]
        [SwaggerResponse(200, "Successfully retrieved the list of subjects", typeof(List<SelectSubjectDTO>))]
        [SwaggerResponse(404, "No subjects found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectAllSubjects()
        {
            List<Subject> subjects = await _unit.SubjectRepo.selectAll();

            // Count < 0 sẽ không bao giờ xảy ra, phải check == 0
            if (subjects == null || subjects.Count == 0)
                return NotFound("No subjects were found in the system. Please check again later.");

            var subjectDTOs = _mapper.Map<List<SelectSubjectDTO>>(subjects);
            return Ok(subjectDTOs);
        }

        // ====================== GET BY ID ======================

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("{id:guid}")]
        [SwaggerOperation(
            Summary = "Retrieves a Subject by ID",
            Description = "Fetches a single Subject details based on its unique ID"
        )]
        [SwaggerResponse(200, "Successfully retrieved the Subject", typeof(SelectSubjectDTO))]
        [SwaggerResponse(404, "Subject not found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectSubjectById(Guid id)
        {
            Subject subject = await _unit.SubjectRepo.selectById(id);

            if (subject == null)
                return NotFound("No subjects were found in the system. Please check again later.");

            var subjectDTO = _mapper.Map<SelectSubjectDTO>(subject);
            return Ok(subjectDTO);
        }

        // ====================== CREATE ======================

        [HttpPost]
        [SwaggerOperation(
            Summary = "Creates a new Subject",
            Description = "Adds a new Subject info to the system. Requires admin privileges."
        )]
        [SwaggerResponse(201, "The Subject was created", typeof(SelectSubjectDTO))]
        [SwaggerResponse(400, "The Subject data is invalid")]
        public async Task<IActionResult> addSubject([FromBody] AddSubjectDTO subjectDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Subject newSubject = _mapper.Map<Subject>(subjectDTO);

            await _unit.SubjectRepo.add(newSubject);
            await _unit.Save();

            var createdDto = _mapper.Map<SelectSubjectDTO>(newSubject);

            return CreatedAtAction(
                nameof(selectSubjectById),
                new { id = newSubject.SubjectId },
                createdDto
            );
        }

        // ====================== UPDATE ======================

        [HttpPut]
        [SwaggerOperation(
            Summary = "Edit an existing Subject",
            Description = "Updates an existing Subject with new details. Requires admin privileges."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Subject updated successfully.", typeof(SelectSubjectDTO))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid Subject data.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Subject not found.")]
        public async Task<IActionResult> editSubjectAsync([FromBody] EditSubjectDTO subjectDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Subject subject = await _unit.SubjectRepo.selectById(subjectDTO.SubjectId);
            if (subject == null)
                return NotFound("No subjects were found in the system. Please check again later.");

            _mapper.Map(subjectDTO, subject);
            _unit.SubjectRepo.update(subject);
            await _unit.Save();

            var subjectShow = _mapper.Map<SelectSubjectDTO>(subject);
            return Ok(subjectShow);
        }

        // ====================== DELETE ======================

        [HttpDelete("{id:guid}")]
        [SwaggerOperation(
            Summary = "Delete a Subject",
            Description = "Deletes a Subject by its ID. Requires admin privileges."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Subject deleted successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Subject not found.")]
        [Produces("application/json")]
        public async Task<IActionResult> deleteSubjectById(Guid id)
        {
            var subject = await _unit.SubjectRepo.selectById(id);
            if (subject == null)
                return NotFound("No subjects were found in the system. Please check again later.");

            _unit.SubjectRepo.remove(subject);
            await _unit.Save();

            return Ok("Subject deleted successfully.");
        }
    }
}
