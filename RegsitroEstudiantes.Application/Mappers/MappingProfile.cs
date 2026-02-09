using AutoMapper;
using RegsitroEstudiantes.Application.DTOs;
using RegsitroEstudiantes.Domain.Entities;

namespace RegsitroEstudiantes.Application.Mappers
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			CreateMap<Student, StudentDto>();

			CreateMap<Instructor, InstructorDto>()
				.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

			CreateMap<Course, CourseDto>();

			CreateMap<Enrollment, ClassmateDto>()
				.ForMember(dest => dest.StudentFullName, opt => opt.MapFrom(src => $"{src.Student.FirstName} {src.Student.LastName}"));

			CreateMap<Enrollment, EnrolledCourseDto>()
				.ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name))
				.ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => $"{src.Course.instructor.FirstName} {src.Course.instructor.LastName}"));

			CreateMap<Account, AccountDto>();
		}
	}
}