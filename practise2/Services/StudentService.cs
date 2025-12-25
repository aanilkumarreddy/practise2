using Microsoft.EntityFrameworkCore;
using practise2.Data;
using practise2.DTO;
using practise2.Models;

namespace practise2.Services
{
    public class StudentService(AppDbContext context) : IStudentService
    {
        public async Task<Student> AddStudentAsync(Student student)
        {
           context.Students.Add(student);
            await   context.SaveChangesAsync();
            return student;
        }

        public Task<bool> DeleteStudentAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<StudentDTO>> GetAllStudentsAsync()
        {
            return await context.Students.Select(x => new StudentDTO
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
            }).ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await context.Students.FindAsync(id);
        }

        public Task<Student> UpdateStudentAsync(Student student)
        {
            throw new NotImplementedException();
        }
    }
}
