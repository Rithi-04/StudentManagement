using AutoMapper;
using StudentManagement.Models;
using StudentManagement.ModelsDTO;

namespace StudentManagement.ModelsDTO
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Student mappings
            CreateMap<Student, StudentReadDTO>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.BranchName : null))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : null))
                .ForMember(dest => dest.CourseNames, opt => opt.MapFrom(src => src.Courses != null ? src.Courses.Select(c => c.CourseName).ToList() : new List<string>()));

            CreateMap<StudentCreateDTO, Student>()
    .ForMember(dest => dest.BranchID, opt => opt.Ignore())
    .ForMember(dest => dest.AddressID, opt => opt.Ignore())
    .ForMember(dest => dest.Courses, opt => opt.Ignore())
    .ForMember(dest => dest.Branch, opt => opt.Ignore())
    .ForMember(dest => dest.Address, opt => opt.Ignore());

            CreateMap<StudentUpdateDTO, Student>();

            // Teacher mappings
            CreateMap<Teacher, TeacherReadDTO>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.BranchName : null))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : null))
                .ForMember(dest => dest.SubjectNames, opt => opt.MapFrom(src => src.Subjects != null ? src.Subjects.Select(s => s.SubjectName).ToList() : new List<string>()));

            CreateMap<TeacherCreateDTO, Teacher>();
            CreateMap<TeacherUpdateDTO, Teacher>();
        }
    }
}
