using AttendanceStudent.DTOs.StudentDTO;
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
    public class StudentController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly UnitWork _unit;

        public StudentController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL Students ======================

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieves all Students",
            Description = "Fetches a list of all Students in the school"
        )]
        [SwaggerResponse(200, "Successfully retrieved the list of Students", typeof(List<SelectStudentDTO>))]
        [SwaggerResponse(404, "No Students found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectAllStudents()
        {
            // Lấy thẳng từ DbContext thay vì UserReps
            var Students = await _unit.Context.Students
                .Include(s => s.Class)
                .Include(s => s.parent)
                .ToListAsync();

            if (!Students.Any())
                return NotFound("There are no Students");

            var studentDTOs = _mapper.Map<List<SelectStudentDTO>>(Students);
            return Ok(studentDTOs);
        }

        // ====================== GET BY ID ======================

        // Lưu ý: Class có [Authorize(Roles="Admin")], thêm [Authorize(Roles="Student")]
        // ở đây sẽ yêu cầu user phải vừa là Admin vừa là Student (AND).
        // Nếu sau này bạn muốn Student tự xem info của mình thì cần tách controller hoặc đổi policy.
        [Authorize(Roles = "Student")]
        [HttpGet("{id:guid}")]
        [SwaggerOperation(
            Summary = "Retrieves a Student by ID",
            Description = "Fetches a single Student details based on its unique ID"
        )]
        [SwaggerResponse(200, "Successfully retrieved the Student", typeof(SelectStudentDTO))]
        [SwaggerResponse(404, "Student not found")]
        [Produces("application/json")]
        public async Task<IActionResult> selectStudentById(Guid id)
        {
            var student = await _unit.Context.Students
                .Include(s => s.Class)
                .Include(s => s.parent)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound($"No Student found with the id: {id}.");

            var studentDTO = _mapper.Map<SelectStudentDTO>(student);
            return Ok(studentDTO);
        }

        // ====================== CREATE STUDENT ======================

        [HttpPost]
        [SwaggerOperation(
            Summary = "Creates a new Student",
            Description = "Adds a new Student info to the system. Requires admin privileges."
        )]
        [SwaggerResponse(201, "The Student was created", typeof(SelectStudentDTO))]
        [SwaggerResponse(400, "The Student data is invalid")]
        public async Task<IActionResult> addStudent([FromBody] AddStudentDTO studentDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest("The data provided is not valid. Please check the input values.");

            var newStudent = _mapper.Map<Student>(studentDTO);


            newStudent.UserName = studentDTO.username;
            newStudent.Email = studentDTO.Email;
            newStudent.PhoneNumber = studentDTO.Phonenumber;



            var createResult = await _unit.UserReps.CreateUser(newStudent, studentDTO.password);
            if (!createResult.Succeeded)
                return BadRequest(createResult.Errors);

            var roleResult = await _unit.UserReps.AddRole(newStudent, "Student");
            if (!roleResult.Succeeded)
                return BadRequest(roleResult.Errors);

            var createdDTO = _mapper.Map<SelectStudentDTO>(newStudent);
            return CreatedAtAction(nameof(selectStudentById), new { id = newStudent.Id }, createdDTO);
        }

        // ====================== EDIT STUDENT ======================

        [HttpPut]
        [SwaggerOperation(Summary = "Edit an existing Student", Description = "Updates an existing Student with new details. Requires admin privileges.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Student updated successfully.")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid Student data.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Student not found.")]
        public async Task<IActionResult> editStudent([FromBody] EditStudentDTO studentDTO)
        {
           
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            Guid studentId = studentDTO.Id;

            var student = await _unit.Context.Students
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
                return NotFound($"No Student found with the id: {studentDTO.Id}.");

            _mapper.Map(studentDTO, student);

            
            if (!string.IsNullOrEmpty(studentDTO.Email))
                student.Email = studentDTO.Email;
            if (!string.IsNullOrEmpty(studentDTO.Phonenumber))
                student.PhoneNumber = studentDTO.Phonenumber;

            var updateResult = await _unit.UserReps.UpdateUser(student);
            if (!updateResult.Succeeded)
                return BadRequest(updateResult.Errors);

            return Ok("Student updated successfully.");
        }

        // ====================== DELETE STUDENT ======================

        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Delete a Student", Description = "Deletes a Student by its ID. Requires admin privileges.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Student deleted successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Student not found.")]
        [Produces("application/json")]
        public async Task<IActionResult> deleteStudentById(Guid id)
        {
            var student = await _unit.Context.Students.FindAsync(id);
            if (student == null)
                return NotFound($"No Student found with the id: {id}.");

            // Xóa roles của user trước
            var roles = await _unit.UserReps.GetRoles(student);
            foreach (var role in roles)
            {
                await _unit.UserReps.RemoveUserFromRole(student, role);
            }

            var res = await _unit.UserReps.RemoveUser(student);
            if (!res.Succeeded)
                return BadRequest(res.Errors);

            return Ok("Student deleted successfully with their roles.");
        }
    }
}
