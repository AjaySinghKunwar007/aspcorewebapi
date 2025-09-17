using aspcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace aspcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        private readonly MyDbContext context;

        public StudentAPIController(MyDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<StudentMa>>> GetStudents()
        {
            var data = await context.StudentMas.ToListAsync();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentMa>> GetStudentByID(int id)
        {
            var student = await context.StudentMas.FindAsync(id);
            if (student == null) 
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public async Task<ActionResult<StudentMa>> AddStudent(StudentMa std)
        {
            await context.StudentMas.AddAsync(std);
            await context.SaveChangesAsync();
            return Ok(std);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<StudentMa>> UpdateStudent(int id, StudentMa std)
        {
            if(id != std.StudentCode)
            {
                return BadRequest();
            }
             context.Entry(std).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(std);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<StudentMa>> DeleteStudent(int id)
        {
            var std = await context.StudentMas.FindAsync(id);
            if(std== null)
            {
                return NotFound();
            }
            context.StudentMas.Remove(std);
            await context.SaveChangesAsync();
            return Ok();
        }
       
    }
}
