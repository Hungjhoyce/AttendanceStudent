using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttendanceStudent.DTOs.DepartmentDTO;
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
    public class DepartmentController : ControllerBase
    {
        private readonly UnitWork _unit;
        private readonly IMapper _mapper;

        public DepartmentController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL ======================

        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all Departments", Description = "Fetches a list of all Departments in the school")]
        [SwaggerResponse(200, "Successfully retrieved the list of Departments", typeof(List<SelectDepartmentDTO>))]
        [SwaggerResponse(404, "No Departments found")]
        [Produces("application/json")]
        public async Task<IActionResult> SelectAllDepartments()
        {
            var Departments = await _unit.DepartmentRepo.selectAll();

            if (Departments == null || Departments.Count == 0)
                return NotFound("No Departments found.");

            var DepartmentDTOs = _mapper.Map<List<SelectDepartmentDTO>>(Departments);
            return Ok(DepartmentDTOs);
        }

        // ====================== GET BY ID ======================

        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Retrieves a Department by ID", Description = "Fetches a single Department details based on its unique ID")]
        [SwaggerResponse(200, "Successfully retrieved the Department", typeof(SelectDepartmentDTO))]
        [SwaggerResponse(404, "Department not found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectDepartmentById(Guid id)
        {
            var Department = await _unit.DepartmentRepo.selectById(id);

            if (Department == null)
                return NotFound("Department not found.");

            var DepartmentDTO = _mapper.Map<SelectDepartmentDTO>(Department);
            return Ok(DepartmentDTO);
        }

        // ====================== CREATE ======================

        [HttpPost]
        [SwaggerOperation(
            Summary = "Creates a new Department",
            Description = "Adds a new Department info to the system. Requires admin privileges.")]
        [SwaggerResponse(201, "The Department was created")]
        [SwaggerResponse(400, "The Department data is invalid")]
        public async Task<IActionResult> addDepartment([FromBody] AddDepartmentDTO DepartmentDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data provided for the Department.");

            var newDepartment = _mapper.Map<Department>(DepartmentDTO);

            // Gán Teachers
            if (DepartmentDTO.TeachersIDs != null && DepartmentDTO.TeachersIDs.Any())
            {
                var teacherIds = DepartmentDTO.TeachersIDs.ToList(); // List<Guid>

                var teachers = await _unit.Context.Teachers
                    .Where(t => teacherIds.Contains(t.Id))
                    .ToListAsync();

                newDepartment.Teachers = teachers;
            }

            // Gán Subjects
            if (DepartmentDTO.SubjectsIDs != null && DepartmentDTO.SubjectsIDs.Any())
            {
                var subjectIds = DepartmentDTO.SubjectsIDs.ToList(); // List<Guid>

                var subjects = await _unit.Context.Subjects
                    .Where(s => subjectIds.Contains(s.SubjectId))
                    .ToListAsync();

                newDepartment.Subjects = subjects;
            }

            await _unit.DepartmentRepo.add(newDepartment);
            await _unit.Save();

            var createdDto = _mapper.Map<SelectDepartmentDTO>(newDepartment);
            return CreatedAtAction(nameof(selectDepartmentById), new { id = newDepartment.Id }, createdDto);
        }

        // ====================== UPDATE ======================

        [HttpPut]
        [SwaggerOperation(Summary = "Edit an existing Department", Description = "Updates an existing Department with new details. Requires admin privileges.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Department updated successfully.", typeof(SelectDepartmentDTO))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid Department data.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Department not found.")]
        [Produces("application/json")]
        [Consumes("application/json")]
        public async Task<IActionResult> editDepartment([FromBody] EditDepartmentDTO DepartmentDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest("The Department data provided is invalid.");

            var Department = await _unit.DepartmentRepo.selectById(DepartmentDTO.Id);
            if (Department == null)
                return NotFound("Department not found.");

            // Map các field cơ bản (Name, ...)
            _mapper.Map(DepartmentDTO, Department);

            // Chuẩn bị list Teacher/Subject mới (nếu DTO có)
            List<Teacher> newTeachers = new();
            List<Subject> newSubjects = new();

            if (DepartmentDTO.TeachersIDs != null && DepartmentDTO.TeachersIDs.Any())
            {
                var teacherIds = DepartmentDTO.TeachersIDs.ToList(); // List<Guid>
                newTeachers = await _unit.Context.Teachers
                    .Where(t => teacherIds.Contains(t.Id))
                    .ToListAsync();
            }

            if (DepartmentDTO.SubjectsIDs != null && DepartmentDTO.SubjectsIDs.Any())
            {
                var subjectIds = DepartmentDTO.SubjectsIDs.ToList(); // List<Guid>
                newSubjects = await _unit.Context.Subjects
                    .Where(s => subjectIds.Contains(s.SubjectId))
                    .ToListAsync();
            }

            if (DepartmentDTO.flagAddOrOverwrite)
            {
                // Ghi đè toàn bộ
                Department.Teachers.Clear();
                Department.Subjects.Clear();

                Department.Teachers = newTeachers;
                Department.Subjects = newSubjects;
            }
            else
            {
                // Chế độ "add"
                foreach (var t in newTeachers)
                {
                    if (!Department.Teachers.Any(x => x.Id == t.Id))
                        Department.Teachers.Add(t);
                }

                foreach (var s in newSubjects)
                {
                    if (!Department.Subjects.Any(x => x.SubjectId == s.SubjectId))
                        Department.Subjects.Add(s);
                }
            }

            _unit.DepartmentRepo.update(Department);
            await _unit.Save();

            var resultDto = _mapper.Map<SelectDepartmentDTO>(Department);
            return Ok(resultDto);
        }

        // ====================== DELETE ======================

        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Delete a Department", Description = "Deletes a Department by its ID. Requires admin privileges.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Department deleted successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Department not found.")]
        [Produces("application/json")]
        public async Task<IActionResult> deleteDepartmentById(Guid id)
        {
            var Department = await _unit.DepartmentRepo.selectById(id);
            if (Department == null)
                return NotFound("Department not found.");

            _unit.DepartmentRepo.remove(Department);
            await _unit.Save();

            return Ok("Department deleted successfully.");
        }
    }
}
