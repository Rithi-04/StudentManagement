using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.ModelsDTO;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.Branch)
                .Include(s => s.Address)
                .Include(s => s.Courses)
                .ToListAsync();
        }

        // New: implement paging + filtering
        public async Task<(IEnumerable<Student> Items, int TotalCount)> GetStudentsAsync(PaginationParams paginationParams)
        {
            var pageNumber = Math.Max(1, paginationParams.PageNumber);
            var pageSize = paginationParams.PageSize;

            var query = _context.Students
                .Include(s => s.Branch)
                .Include(s => s.Address)
                .Include(s => s.Courses)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(paginationParams.Search))
            {
                query = query.Where(s => s.StudentName.Contains(paginationParams.Search));
            }

            if (paginationParams.BranchId.HasValue)
            {
                query = query.Where(s => s.BranchID == paginationParams.BranchId.Value);
            }

            if (!string.IsNullOrWhiteSpace(paginationParams.City))
            {
                query = query.Where(s => s.Address != null && s.Address.City.Contains(paginationParams.City));
            }

            var total = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Student?> GetStudentByIdAsync(int id) =>
            await _context.Students
                .Include(s => s.Branch)
                .Include(s => s.Address)
                .Include(s => s.Courses)
                .FirstOrDefaultAsync(s => s.StudentId == id);

        public async Task<Student> CreateStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }
        public async Task<Student> CreateStudentFromDTOAsync(StudentCreateDTO dto)
        {
            // 1. Create the Address automatically
            var address = new Address { City = dto.City };

            // 2. Lookup existing Branch by Name (Create if it doesn't exist)
            var branch = await _context.Branches.FirstOrDefaultAsync(b => b.BranchName == dto.BranchName);
            if (branch == null)
            {
                branch = new Branch { BranchName = dto.BranchName };
            }

            // 3. Lookup existing Courses by Name (Create if they don't exist)
            var courses = new List<Course>();
            if (dto.CourseNames != null)
            {
                foreach (var courseName in dto.CourseNames)
                {
                    var existingCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseName == courseName);
                    if (existingCourse == null)
                    {
                        existingCourse = new Course { CourseName = courseName };
                    }
                    courses.Add(existingCourse);
                }
            }

            // 4. Construct the complete Student Model
            var student = new Student
            {
                StudentName = dto.StudentName,
                Address = address, // EF Core instantly tracks and creates this address!
                Branch = branch,
                Courses = courses
            };

            // 5. Save everything cascading down the graph
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }


        public async Task<Student?> GetStudentByIdWithSPAsync(int id)
        {
            var idParam = new SqlParameter("@StudentId", id);

            var student = _context.Students
                .FromSqlRaw("EXEC sp_GetStudentById @StudentId", idParam)
                .AsEnumerable()
                .FirstOrDefault();

            return await Task.FromResult(student);
        }

        public async Task<List<Course>> GetCoursesByIdsAsync(List<int> courseIds)
        {
            return await _context.Courses.Where(c => courseIds.Contains(c.CourseId)).ToListAsync();
        }

        public async Task UpdateStudentAsync(Student student, List<int> courseIds)
        {
            var existingStudent = await _context.Students
                .Include(s => s.Courses)
                .FirstOrDefaultAsync(s => s.StudentId == student.StudentId);

            if (existingStudent != null)
            {
                _context.Entry(existingStudent).CurrentValues.SetValues(student);

                existingStudent.Courses.Clear();
                var selectedCourses = await GetCoursesByIdsAsync(courseIds);
                foreach (var course in selectedCourses)
                {
                    existingStudent.Courses.Add(course);
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
    }
}