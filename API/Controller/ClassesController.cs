using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Services;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IClassesService _service;
        public ClassesController(IClassesService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> getAll([FromQuery] PaginationRequest request)
        {
            var all = await _service.GetAllClasses(request);
            return Ok(all);
        }
        [HttpGet("{key}")]
        public async Task<IActionResult> GetClassesById([FromRoute] string key)
        {
            var rs = await _service.GetClassesById(key);
            return Ok(rs);
        }
        [HttpPost]
        public async Task<IActionResult> CreateClasses([FromBody] ClassesRequestDTO.ClassesCreateDTO createDTO)
        {
            var rs = await _service.CreateClasses(createDTO);
            return CreatedAtAction(
                nameof(GetClassesById),
                new { key = rs.Id },
                rs
            );
        }
        [HttpDelete("{key}")]
        public async Task<IActionResult> DeleteClasses([FromRoute] string key)
        {
            await _service.DeleteClasses(key);

            return NoContent();
        }

        [HttpPut("{ClassCode}")]
        public async Task<IActionResult> Update(
            string ClassCode,
            [FromBody] ClassesRequestDTO.ClassesUpdateDTO dto)
        {
            var result = await _service.UpdateClasses(
                ClassCode,
                dto
            );

            return Ok(result);
        }
        [HttpGet("thong-ke")]
        public async Task<IActionResult> ThongKe()
        {
            var result = await _service.ThongKeClasses();

            return Ok(result);
        }
    }
}