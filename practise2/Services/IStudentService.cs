using practise2.DTO;
using practise2.Models;

namespace practise2.Services
{
    public interface IStudentService
    {

        Task<List<StudentDTO>> GetAllStudentsAsync();

        Task<Student?> GetStudentByIdAsync(int id);

        Task<Student> AddStudentAsync(Student student);

        Task<Student> UpdateStudentAsync(Student student);

        Task<bool> DeleteStudentAsync(int id);
    }
}
