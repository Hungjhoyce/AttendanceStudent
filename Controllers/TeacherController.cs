using AttendanceStudent.DTOs.TeacherDTO;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AttendanceStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TeacherController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly UnitWork _unit;

        public TeacherController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL TEACHERS ======================

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieves all Teachers",
            Description = "Fetches a list of all Teachers in the school"
        )]
        [SwaggerResponse(200, "Successfully retrieved the list of Teachers", typeof(List<SelectTeacherDTO>))]
        [SwaggerResponse(404, "No teachers found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectAllTeachers()
        {
            // Lấy trực tiếp từ DbContext thay vì UserReps
            var teachers = await _unit.Context.Teachers
                .Include(t => t.Subject)
                .Include(t => t.Department)
                .ToListAsync();

            if (!teachers.Any())
                return NotFound("No teachers found.");

            var teacherDTOs = _mapper.Map<List<SelectTeacherDTO>>(teachers);
            return Ok(teacherDTOs);
        }

        // ====================== GET TEACHER BY ID ======================

        // Lưu ý: Controller đã có [Authorize(Roles="Admin")]
        // Thêm [Authorize(Roles="Teacher")] nữa nghĩa là phải vừa là Admin vừa là Teacher (AND).
        // Mình giữ nguyên theo code cũ, nhưng bạn nên cân nhắc lại sau.
        [Authorize(Roles = "Teacher")]
        [HttpGet("{id:guid}")]
        [SwaggerOperation(
            Summary = "Retrieves a Teacher by ID",
            Description = "Fetches a single Teacher details based on its unique ID"
        )]
        [SwaggerResponse(200, "Successfully retrieved the Teacher", typeof(SelectTeacherDTO))]
        [SwaggerResponse(404, "Teacher not found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectTeacherById(Guid id)
        {
            var teacher = await _unit.Context.Teachers
                .Include(t => t.Subject)
                .Include(t => t.Department)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound($"No Teacher found with the id: {id}.");

            var teacherDTO = _mapper.Map<SelectTeacherDTO>(teacher);
            return Ok(teacherDTO);
        }

        // ====================== CREATE TEACHER ======================

        [HttpPost]
        [SwaggerOperation(
            Summary = "Creates a new Teacher",
            Description = "Adds a new Teacher info to the system. Requires admin privileges."
        )]
        [SwaggerResponse(201, "The Teacher was created", typeof(SelectTeacherDTO))]
        [SwaggerResponse(400, "The Teacher data is invalid")]
        public async Task<IActionResult> addTeacher([FromBody] AddTeacherDTO teacherDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newTeacher = _mapper.Map<Teacher>(teacherDTO);

            // Map Identity fields
            newTeacher.UserName = teacherDTO.username;
            newTeacher.Email = teacherDTO.Email;
            newTeacher.PhoneNumber = teacherDTO.Phonenumber;

            var createResult = await _unit.UserReps.CreateUser(newTeacher, teacherDTO.password);
            if (!createResult.Succeeded)
                return BadRequest(createResult.Errors);

            var roleResult = await _unit.UserReps.AddRole(newTeacher, "Teacher");
            if (!roleResult.Succeeded)
                return BadRequest(roleResult.Errors);

            var createdDto = _mapper.Map<SelectTeacherDTO>(newTeacher);
            return CreatedAtAction(nameof(selectTeacherById), new { id = newTeacher.Id }, createdDto);
        }

        // ====================== EDIT TEACHER ======================

        [HttpPut]
        [SwaggerOperation(
            Summary = "Edit an existing Teacher",
            Description = "Updates an existing Teacher with new details. Requires admin privileges."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Teacher updated successfully.")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid Teacher data.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Teacher not found.")]
        public async Task<IActionResult> editTeacher([FromBody] EditTeacherDTO teacherDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Giả định EditTeacherDTO.Id là Guid
            var teacher = await _unit.Context.Teachers
                .FirstOrDefaultAsync(t => t.Id == teacherDTO.Id);

            if (teacher == null)
                return NotFound($"No Teacher found with the id: {teacherDTO.Id}.");

            _mapper.Map(teacherDTO, teacher);

            // Nếu DTO cho phép chỉnh Email / phone:
            if (!string.IsNullOrEmpty(teacherDTO.Email))
                teacher.Email = teacherDTO.Email;
            if (!string.IsNullOrEmpty(teacherDTO.Phonenumber))
                teacher.PhoneNumber = teacherDTO.Phonenumber;

            var updateResult = await _unit.UserReps.UpdateUser(teacher);
            if (!updateResult.Succeeded)
                return BadRequest(updateResult.Errors);

            return Ok("Teacher updated successfully.");
        }

        // ====================== DELETE TEACHER ======================

        [HttpDelete("{id:guid}")]
        [SwaggerOperation(
            Summary = "Delete a Teacher",
            Description = "Deletes a Teacher by its ID. Requires admin privileges."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Teacher deleted successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Teacher not found.")]
        [Produces("application/json")]
        public async Task<IActionResult> deleteTeacherById(Guid id)
        {
            var teacher = await _unit.Context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound($"No Teacher found with the id: {id}.");

            // Xoá các role của user
            var roles = await _unit.UserReps.GetRoles(teacher);
            foreach (var role in roles)
            {
                await _unit.UserReps.RemoveUserFromRole(teacher, role);
            }

            var res = await _unit.UserReps.RemoveUser(teacher);
            if (!res.Succeeded)
                return BadRequest(res.Errors);

            return Ok("Teacher deleted successfully with their roles.");
        }
    }
}
