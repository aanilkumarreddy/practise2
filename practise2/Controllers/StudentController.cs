using Microsoft.AspNetCore.Mvc;
using practise2.DTO;
using practise2.Models;
using practise2.Services;

namespace practise2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(IStudentService service) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<StudentDTO>>> GetStudents()
        {
          
            return Ok(await service.GetAllStudentsAsync());


        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student?>> GetStudentById(int id)
        {

            var student = service.GetStudentByIdAsync(id);

            return student is null ? NotFound("Student not found") : Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> AddStudent(Student student)
        {
            var createdStudent = await service.AddStudentAsync(student);

            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }
    }
}
