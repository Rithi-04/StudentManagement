using System.Linq;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using StudentManagement.Models;
using StudentManagement.ModelsDTO;
using StudentManagement.Repositories;

namespace StudentManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;
        private readonly IMapper _mapper;

        public StudentController(IStudentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Accept PaginationParams from query and return PagedResponse<StudentReadDTO>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedResponse<StudentReadDTO>>> GetAll([FromQuery] PaginationParams paginationParams)
        {
            var (students, totalCount) = await _repository.GetStudentsAsync(paginationParams);

            var dtos = _mapper.Map<IEnumerable<StudentReadDTO>>(students);

            var response = new PagedResponse<StudentReadDTO>(dtos, totalCount, paginationParams.PageNumber, paginationParams.PageSize);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<StudentReadDTO>> GetById(int id)
        {
            var student = await _repository.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<StudentReadDTO>(student));
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudentReadDTO>> Create(StudentCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Call the heavy-lifting logic from the repository
            var fullStudent = await _repository.CreateStudentFromDTOAsync(dto);

            // Use AutoMapper to convert output to a readable format
            var resultDto = _mapper.Map<StudentReadDTO>(fullStudent);

            return CreatedAtAction(nameof(GetById), new { id = resultDto.StudentId }, resultDto);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Update(int id, StudentUpdateDTO dto)
        {
            if (id != dto.StudentId) return BadRequest();

            var existing = await _repository.GetStudentByIdAsync(id);
            if (existing == null) return NotFound();

            var student = _mapper.Map<Student>(dto);

            await _repository.UpdateStudentAsync(student, dto.CourseIds);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repository.GetStudentByIdAsync(id);
            if (existing == null) return NotFound();

            await _repository.DeleteStudentAsync(id);
            return NoContent();
        }
    }
}