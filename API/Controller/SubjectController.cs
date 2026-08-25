using Microsoft.AspNetCore.Mvc;
using StudentAPIw6.Services;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _service;

        public SubjectController(ISubjectService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationRequest request)
        {
            var result = await _service.GetAllSubject(request);
            return Ok(result);
        }

        [HttpGet("{maSubject}")]
        public async Task<IActionResult> GetByMa(string maSubject)
        {
            var result = await _service.GetSubjectByMa(maSubject);
            return Ok(result);
        }
        [HttpGet("Subject/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetSubjectById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SubjectRequestDTO.CreateSubjectDTO createDTO)
        {
            var result = await _service.CreateSubject(createDTO);
            return CreatedAtAction(nameof(GetById), new { id = result.id }, result);
        }

        [HttpPut("{maSubject}")]
        public async Task<IActionResult> Update(string maSubject, [FromBody] SubjectRequestDTO.UpdateSubjectDTO updateDTO)
        {
            var result = await _service.UpdateSubject(maSubject, updateDTO);
            return Ok(result);
        }

        [HttpDelete("{maSubject}")]
        public async Task<IActionResult> Delete(string maSubject)
        {
            await _service.DeleteSubject(maSubject);
            return NoContent();
        }
    }
}