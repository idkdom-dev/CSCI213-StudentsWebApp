using Microsoft.AspNetCore.Mvc;
using StudentsWebApp.Models;
using StudentsWebApp.Services;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace StudentsWebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly CourseService _service;

        public CoursesController(CourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<Course>> Get() => await _service.GetAllAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> Get(int id)
        {
            var c = await _service.GetByIdAsync(id);
            if (c == null) return NotFound();
            return c;
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Course course)
        {
            await _service.AddAsync(course);
            return CreatedAtAction(nameof(Get), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Course course)
        {
            if (id != course.Id) return BadRequest();
            await _service.UpdateAsync(course);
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
