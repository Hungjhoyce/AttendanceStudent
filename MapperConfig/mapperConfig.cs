using System;
using AttendanceStudent.DTOs.AdminDTOs;
using AttendanceStudent.DTOs.AttendanceDTOs;
using AttendanceStudent.DTOs.ClassDTO;
using AttendanceStudent.DTOs.DepartmentDTO;
using AttendanceStudent.DTOs.ParentDTOs;
using AttendanceStudent.DTOs.ScheduleDTOs;
using AttendanceStudent.DTOs.StudentDTO;
using AttendanceStudent.DTOs.SubjectDTO;
using AttendanceStudent.DTOs.TeacherDTO;
using AttendanceStudent.DTOs.TimeTableDTO;
using AttendanceStudent.Models;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace AttendanceStudent.MapperConfig
{
    public class mapperConfig : Profile
    {
        public mapperConfig()
        {
            // ================== CLASS ==================
            CreateMap<Class, SelectClassDTO>()
                .ForMember(dest => dest.Students, opt => opt.MapFrom(src => src.Students))
                .ForMember(dest => dest.TimeTable, opt => opt.MapFrom(src => src.TimeTable))
                .ReverseMap();

            CreateMap<AddClassDTO, Class>().ReverseMap();
            CreateMap<EditClassDTO, Class>().ReverseMap();
            CreateMap<Class, SelectClassesDTO>().ReverseMap();

            // ================== SUBJECT ==================
            CreateMap<Subject, SelectSubjectDTO>().ReverseMap();
            CreateMap<AddSubjectDTO, Subject>().ReverseMap();
            CreateMap<EditSubjectDTO, Subject>().ReverseMap();

            // ================== TimeTable ==================
            CreateMap<TimeTable, SelectTimeTableDTO>()
                .ForMember(dest => dest.daySchedules, opt => opt.MapFrom(src => src.DaySchedules))
                .ReverseMap();
            CreateMap<AddTimeTableDTO, TimeTable>().ReverseMap();
            CreateMap<EditTimeTableDTO, TimeTable>().ReverseMap();

            // ================== SCHEDULE ==================
            CreateMap<DaySchedule, DayScheduleDTO>()
               .ForMember(dest => dest.SubjectDaySchedules, opt => opt.MapFrom(src => src.SubjectsScheduled))
               .ReverseMap();

            CreateMap<SubjectDaySchedule, SubjectDayScheduleDTO>()
                .AfterMap((src, dest) =>
                {
                    dest.SubjectName = src.Subject.SubjectName;
                }).ReverseMap();

            // ================== TEACHER ==================
            CreateMap<Teacher, SelectTeacherDTO>().ReverseMap();
            CreateMap<AddTeacherDTO, Teacher>().ReverseMap();
            CreateMap<EditTeacherDTO, Teacher>().ReverseMap();

            // ================== STUDENT ==================
            CreateMap<Student, SelectStudentDTO>()
                .AfterMap((src, dest) =>
                {
                    dest.ClassName = src.Class?.ClassName ?? "UnKnown";
                    dest.ParentName = src.parent?.Fullname ?? "Unknown";
                })
                .ReverseMap();

            CreateMap<AddStudentDTO, Student>().ReverseMap();
            CreateMap<EditStudentDTO, Student>().ReverseMap();

            // ================== ADMIN ==================
            // Tạo IdentityUser<Guid> từ AddAdminDTO
            CreateMap<AddAdminDTO, IdentityUser<Guid>>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

            // Map IdentityUser<Guid> -> AdminDTO (GetAllAdmins, GetAdminById)
            CreateMap<IdentityUser<Guid>, AdminDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()));

            // Nếu sau này bạn chuyển UserManager dùng Admin (entity) thì mới cần map Admin <-> DTO riêng.

            // ================== PARENT ==================
            CreateMap<ParentCreateDto, Parent>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username));

            // Dùng khi GetParentById đang trả IdentityUser<Guid>
            CreateMap<IdentityUser<Guid>, ParentResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

            // Parent entity -> DTO
            CreateMap<Parent, ParentResponseDto>();
            CreateMap<ParentUpdateDto, Parent>();

            CreateMap<Parent, ParentProfileDto>()
                .ForMember(dest => dest.Students, opt => opt.MapFrom(src => src.Students));

            CreateMap<Student, ParentStudentDto>()
                .ForMember(dest => dest.Class, opt => opt.MapFrom(src => src.Class.ClassName ?? "Not Assigned"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.status.ToString()));

            // ================== Department ==================
            CreateMap<Department, SelectDepartmentDTO>().ReverseMap();
            CreateMap<AddDepartmentDTO, Department>().ReverseMap();
            CreateMap<EditDepartmentDTO, Department>().ReverseMap();
            CreateMap<Teacher, CustomSelectTeacherDTO>().ReverseMap();
            CreateMap<Subject, CustomSelectSubjectDTO>().ReverseMap();

            // ================== ATTENDANCE + STUDENTATTENDANCE ==================

            // StudentAttendance -> SelectAttendaceStudentDTO
            CreateMap<StudentAttendance, SelectAttendaceStudentDTO>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AttendanceId))
               .ForMember(dest => dest.DateAttendance, opt => opt.MapFrom(src => src.Attendance.DateAttendance))
               .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Attendance.Teacher.TeacherFullname))
               .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Attendance.Teacher.Subject.SubjectName))
               .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            // StudentAttendance -> SelectStudentDTO (cho các danh sách học sinh trong Attendance)
            CreateMap<StudentAttendance, SelectStudentDTO>()
                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.username, opt => opt.MapFrom(src => src.Student.UserName))
                .ForMember(dest => dest.status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Student.Class.ClassName))
                .ForMember(dest => dest.age, opt => opt.MapFrom(src => src.Student.age))
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Student.parent.Fullname));

            // Attendance -> SelectAttendanceDTO
            CreateMap<Attendance, SelectAttendanceDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Feedback, opt => opt.MapFrom(src => src.Feedback))
                .ForMember(dest => dest.DateAttendance, opt => opt.MapFrom(src => src.DateAttendance))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.TeacherFullname))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Teacher.Subject.SubjectName))
                .ForMember(dest => dest.StudentsAttendance, opt => opt.MapFrom(src => src.StudentsAttendance));

            // AttendanceDTO -> Attendance
            CreateMap<AttendanceDTO, Attendance>()
                .ForMember(dest => dest.DateAttendance, opt => opt.MapFrom(src => src.DateAttendance))
                .ForMember(dest => dest.Feedback, opt => opt.MapFrom(src => src.Feedback))
                .ForMember(dest => dest.TeacherId, opt => opt.MapFrom(src => src.TeacherId))
                .ForMember(dest => dest.StudentsAttendance, opt => opt.Ignore());
            // StudentsAttendance đang được build thủ công trong AttendanceController, nên để Ignore cho an toàn.
        }
    }
}
