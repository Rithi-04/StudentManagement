using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.ModelsDTO;
using StudentManagement.Repositories;

namespace StudentManagement.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly AppDbContext _context;

        public TeacherRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Teacher>> GetAllTeachersAsync() =>
            await _context.Teachers.Include(t => t.Branch).Include(t => t.Address).Include(t => t.Subjects).ToListAsync();

        public async Task<(IEnumerable<Teacher> Items, int TotalCount)> GetTeachersAsync(PaginationParams paginationParams)
        {
            var pageNumber = Math.Max(1, paginationParams.PageNumber);
            var pageSize = paginationParams.PageSize;

            var query = _context.Teachers
                .Include(t => t.Branch)
                .Include(t => t.Address)
                .Include(t => t.Subjects)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(paginationParams.Search))
            {
                query = query.Where(t => t.TeacherName.Contains(paginationParams.Search));
            }

            if (paginationParams.BranchId.HasValue)
            {
                query = query.Where(t => t.BranchID == paginationParams.BranchId.Value);
            }

            if (!string.IsNullOrWhiteSpace(paginationParams.City))
            {
                query = query.Where(t => t.Address != null && t.Address.City.Contains(paginationParams.City));
            }

            var total = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Teacher?> GetTeacherByIdAsync(int id) =>
            await _context.Teachers.Include(t => t.Branch).Include(t => t.Address).Include(t => t.Subjects).FirstOrDefaultAsync(t => t.TeacherId == id);
        public async Task<Teacher?> GetTeacherByIdWithSPAsync(int id)
        {
            // Define the parameter safely to prevent SQL injection
            var idParam = new SqlParameter("@TeacherId", id);

            // Execute the stored procedure and move to client-side evaluation
            var teacher = _context.Teachers
                .FromSqlRaw("EXEC sp_GetTeacherById @TeacherId", idParam)
                .AsEnumerable()
                .FirstOrDefault();

            // Return the result wrapped in a Task to match the async signature
            return await Task.FromResult(teacher);
        }
        public async Task<Teacher> CreateTeacherAsync(Teacher teacher)
        {
            await _context.Teachers.AddAsync(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task<List<Subject>> GetSubjectsByIdsAsync(List<int> subjectIds)
        {
            return await _context.Subjects.Where(s => subjectIds.Contains(s.SubjectId)).ToListAsync();
        }

        public async Task UpdateTeacherAsync(Teacher teacher, List<int> subjectIds)
        {
            var existingTeacher = await _context.Teachers
                .Include(t => t.Subjects)
                .FirstOrDefaultAsync(t => t.TeacherId == teacher.TeacherId);

            if (existingTeacher != null)
            {
                _context.Entry(existingTeacher).CurrentValues.SetValues(teacher);

                existingTeacher.Subjects.Clear();
                var selectedSubjects = await GetSubjectsByIdsAsync(subjectIds);
                foreach (var subject in selectedSubjects)
                {
                    existingTeacher.Subjects.Add(subject);
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteTeacherAsync(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
            }
        }
    }
}