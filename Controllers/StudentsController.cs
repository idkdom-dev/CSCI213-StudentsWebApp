using Microsoft.AspNetCore.Mvc;
using StudentsWebApp.Models;
using StudentsWebApp.Services;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace StudentsWebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentsController(StudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<Student>> Get() => await _service.GetAllAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> Get(int id)
        {
            var s = await _service.GetByIdAsync(id);
            if (s == null) return NotFound();
            return s;
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Student student)
        {
            await _service.AddAsync(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Student student)
        {
            if (id != student.Id) return BadRequest();
            await _service.UpdateAsync(student);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
