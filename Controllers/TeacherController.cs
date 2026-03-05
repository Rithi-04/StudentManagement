using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using StudentManagement.Models;
using StudentManagement.ModelsDTO;
using StudentManagement.Repositories;

namespace StudentManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherRepository _repository;
        private readonly IMapper _mapper;

        public TeacherController(ITeacherRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedResponse<TeacherReadDTO>>> GetAll([FromQuery] PaginationParams paginationParams)
        {
            var (teachers, totalCount) = await _repository.GetTeachersAsync(paginationParams);

            var dtos = _mapper.Map<IEnumerable<TeacherReadDTO>>(teachers);

            var response = new PagedResponse<TeacherReadDTO>(dtos, totalCount, paginationParams.PageNumber, paginationParams.PageSize);

            return Ok(response);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<TeacherReadDTO>> GetById(int id)
        {
            var teacher = await _repository.GetTeacherByIdAsync(id);

            if (teacher == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<TeacherReadDTO>(teacher));
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TeacherReadDTO>> Create(TeacherCreateDTO dto)
        {
            var teacher = _mapper.Map<Teacher>(dto);

            if (dto.SubjectIds != null && dto.SubjectIds.Any())
            {
                teacher.Subjects = await _repository.GetSubjectsByIdsAsync(dto.SubjectIds);
            }

            var created = await _repository.CreateTeacherAsync(teacher);
            var fullTeacher = await _repository.GetTeacherByIdAsync(created.TeacherId);

            if (fullTeacher == null)
            {
                return StatusCode(500, "A problem happened while handling your request.");
            }

            var resultDto = _mapper.Map<TeacherReadDTO>(fullTeacher);

            return CreatedAtAction(nameof(GetById), new { id = resultDto.TeacherId }, resultDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, TeacherUpdateDTO dto)
        {
            if (id != dto.TeacherId) return BadRequest();
            var teacher = _mapper.Map<Teacher>(dto);
            await _repository.UpdateTeacherAsync(teacher, dto.SubjectIds);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteTeacherAsync(id);
            return NoContent();
        }
    }
}

