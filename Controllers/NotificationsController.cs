using AttendanceStudent.DTOs;
using AttendanceStudent.DTOs.NotificationDTOs;
using AttendanceStudent.DTOs.ParentDTOs;
using AttendanceStudent.DTOs.StudentDTO;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class NotificationsController : ControllerBase
    {
        private readonly UnitWork _unit;

        public NotificationsController(UnitWork unit)
        {
            _unit = unit;
        }

        // ====================== SEND NOTIFICATIONS ======================

        [Authorize(Roles = "Admin")]
        [HttpPost("send")]
        [SwaggerOperation(
            Summary = "Send notifications to parents",
            Description = "Sends notifications to parents regarding their Students' attendance status.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Notifications sent successfully.", Type = typeof(List<SelectNotificationDTO>))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid notification data or student/parent/admin not found.")]
        [Produces("application/json")]
        [Consumes("application/json")]
        public async Task<IActionResult> SendNotifications([FromBody] SendNotificationDTO sendNotification)
        {
            if (sendNotification == null)
                return BadRequest("Invalid notification data");

            var currentDate = DateOnly.FromDateTime(DateTime.Now);

            var notifications = new List<Notification>();
            var sts = new List<Student>();

            // Lấy danh sách student từ DTO
            foreach (var StudentselectDto in sendNotification.Students)
            {
                // Giả sử SelectStudentDTO.Id là Guid
                Student student = await _unit.StudentRepo.selectUserById(StudentselectDto.id);
                if (student == null)
                    return BadRequest($"Student with ID {StudentselectDto.id} not found.");

                if (student.parent == null)
                    return BadRequest("Parent information is missing for the student.");

                sts.Add(student);
            }

            // Group theo parent
            var groupedByParent = sts.GroupBy(s => s.parent.Id);

            foreach (var group in groupedByParent)
            {
                // group.Key là Guid của Parent
                Parent parent = await _unit.ParentRepo.selectUserById(group.Key);
                if (parent == null)
                    return BadRequest("Parent not found.");

                // Admin id là Guid
                var admin = await _unit.AdminRepo.selectUserById(sendNotification.AdminId);
                if (admin == null)
                    return BadRequest("Admin not found.");

                var notification = new Notification
                {
                    Message = sendNotification.Message,
                    Type = sendNotification.Type,
                    SendDate = sendNotification.SendDate == default ? currentDate : sendNotification.SendDate,
                    AdminId = admin.Id,      // trước là admin_id (string)
                    ParentId = parent.Id,    // trước là Parent_Id (string)
                    Admin = admin,
                    Parent = parent
                };

                notifications.Add(notification);
            }

            await _unit.NotificationFuncRepository.AddNotifications(notifications);
            await _unit.Save();

            // Build DTO trả về
            var selectNotifications = new List<SelectNotificationDTO>();

            foreach (var notification in notifications)
            {
                var studentDTOs = new List<SudentNotificationDTO>();

                // Tất cả student thuộc những parent này (sts đã chứa hết)
                foreach (var showStudent in sts.Where(s => s.parent.Id == notification.ParentId))
                {
                    var selectStudentDTO = new SudentNotificationDTO
                    {
                        username = showStudent.StudentFullname,
                        status = "Absent",
                        ClassName = showStudent.Class?.ClassName ?? "UnKnown",
                        age = showStudent.age
                    };
                    studentDTOs.Add(selectStudentDTO);
                }

                var selectParentDTO = new SelectParentDTO
                {
                    Name = notification.Parent.Fullname,
                    Address = notification.Parent.Address,
                };

                var selectNotificationDTO = new SelectNotificationDTO
                {
                    Id = notification.Id,
                    Message = notification.Message,
                    Type = notification.Type,
                    SendDate = notification.SendDate,
                    AdminName = notification.Admin.UserName,
                    Parent = selectParentDTO,
                    Students = studentDTOs
                };

                selectNotifications.Add(selectNotificationDTO);
            }

            return Ok(selectNotifications);
        }

        // ====================== RECEIVE NOTIFICATIONS (PARENT) ======================

        [Authorize(Roles = "Parent")]
        [HttpGet]
        [SwaggerOperation(
            Summary = "Receive notifications for a parent with pagination",
            Description = "Retrieves paginated notifications for a specific parent and includes the attendance status of their children.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Notifications received successfully.", Type = typeof(PaginatedResponse<SelectNotificationDTO>))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "No notifications found for the given parent ID.")]
        [Produces("application/json")]
        public async Task<IActionResult> ReceiveNotifications(
            [FromQuery] Guid parent_id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            // Lấy parent theo Guid
            Parent parent = await _unit.ParentRepo.selectUserById(parent_id);
            if (parent == null)
                return BadRequest($"No Parent found with the id: {parent_id}.");

            // Lấy notifications của parent theo Guid
            List<Notification> notifications = await _unit.NotificationFuncRepository.GetNotificationOfParent(parent_id);
            if (!notifications.Any())
                return BadRequest("No notifications found.");

            int totalCount = notifications.Count;
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var paginatedNotifications = notifications
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Lấy tất cả Students của parent
            var Students = await _unit.NotificationFuncRepository.GetStudentsFromParent(parent_id);

            var selectNotifications = new List<SelectNotificationDTO>();

            foreach (var notification in paginatedNotifications)
            {
                var studentDTOs = new List<SudentNotificationDTO>();

                foreach (var showStudent in Students)
                {
                    var attendance = showStudent.viewAttendances
                        .FirstOrDefault(a => a.Attendance.DateAttendance == notification.SendDate);

                    // Nếu không có bản ghi, hoặc không phải "Present" thì coi là vắng
                    if (attendance == null || attendance.Status != "Present")
                    {
                        var selectStudentDTO = new SudentNotificationDTO
                        {
                            username = showStudent.StudentFullname,
                            status = "Absent",
                            age = showStudent.age,
                            ClassName = showStudent.Class?.ClassName ?? "UnKnown"
                        };
                        studentDTOs.Add(selectStudentDTO);
                    }
                }

                var parentDTO = new SelectParentDTO
                {
                    Name = parent.Fullname,
                    Address = parent.Address,
                };

                var selectNotificationDTO = new SelectNotificationDTO
                {
                    Id = notification.Id,
                    Message = notification.Message,
                    Type = notification.Type,
                    SendDate = notification.SendDate,
                    AdminName = notification.Admin.UserName,
                    Parent = parentDTO,
                    Students = studentDTOs,
                };

                selectNotifications.Add(selectNotificationDTO);
            }

            var response = new PaginatedResponse<SelectNotificationDTO>
            {
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                Data = selectNotifications
            };

            return Ok(response);
        }
    }
}
