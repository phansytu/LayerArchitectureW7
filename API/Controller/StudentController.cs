
using Microsoft.AspNetCore.Mvc;
using StudentAPIw6.API.DTOs.Request;

using StudentAPIw6.Services;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }
        //getAll
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] StudentQueryRequest request
        )
        {
            var result = await _service.GetAll(request);
            return Ok(result);
        }
        //getbyid
        [HttpGet("{StudentCode}")]
        public async Task<IActionResult> GetByMsv([FromRoute] string StudentCode)
        {
            var result = await _service.GetStudentByMsv(StudentCode);

            return Ok(result);
        }
        [HttpGet("Student/{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _service.GetStudentById(id);

            return Ok(result);
        }

        //create
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] StudentRequestDTO.StudentCreateDTO dto)
        {
            var result = await _service.CreateStudent(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
            );
        }
        //update
        [HttpPut("{StudentCode}")]
        public async Task<IActionResult> Update(
            string StudentCode,
            [FromBody] StudentRequestDTO.StudentUpdateDTO dto)
        {
            var result = await _service.UpdateStudent(
                StudentCode,
                dto
            );

            return Ok(result);
        }
        //update
        [HttpPatch("{StudentCode}")]
        public async Task<IActionResult> PacthUpdate(
            string StudentCode,
            [FromBody] StudentRequestDTO.StudentPatchDTO dto)
        {
            var result = await _service.PatchUpdateStudent(
                StudentCode,
                dto
            );

            return Ok(result);
        }
        [HttpDelete("{StudentCode}")]
        public async Task<IActionResult> Delete(string StudentCode)
        {
            await _service.DeleteStudent(StudentCode);

            return NoContent();
        }
        [HttpGet("advanced")]
        public async Task<IActionResult> getAdvancedPage(
             [FromQuery] StudentAdvancedRequest request
        )
        {
            var rs = await _service.GetPagedAdvancedAsync(request);
            return Ok(rs);
        }

    }
}