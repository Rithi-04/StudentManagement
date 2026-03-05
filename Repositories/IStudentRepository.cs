using StudentManagement.Models;
using StudentManagement.ModelsDTO;

namespace StudentManagement.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> GetStudentByIdWithSPAsync(int id);
        Task<List<Course>> GetCoursesByIdsAsync(List<int> courseIds);
        Task<Student> CreateStudentAsync(Student student);

        Task<Student> CreateStudentFromDTOAsync(StudentCreateDTO dto);
        Task UpdateStudentAsync(Student student, List<int> courseIds);
        Task DeleteStudentAsync(int id);
        Task<(IEnumerable<Student> Items, int TotalCount)> GetStudentsAsync(PaginationParams paginationParams);


    }
}
