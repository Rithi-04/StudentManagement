using StudentManagement.Models;
using StudentManagement.ModelsDTO;

namespace StudentManagement.Repositories
{
    public interface ITeacherRepository
    {
        Task<IEnumerable<Teacher>> GetAllTeachersAsync();
        Task<(IEnumerable<Teacher> Items, int TotalCount)> GetTeachersAsync(PaginationParams paginationParams);
        Task<Teacher?> GetTeacherByIdAsync(int id);
        Task<Teacher?> GetTeacherByIdWithSPAsync(int id);
        Task<Teacher> CreateTeacherAsync(Teacher teacher);
        Task UpdateTeacherAsync(Teacher teacher, List<int> subjectIds);
        Task<List<Subject>> GetSubjectsByIdsAsync(List<int> subjectIds);
        Task DeleteTeacherAsync(int id);
    }
}
