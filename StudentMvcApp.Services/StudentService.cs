using StudentMvcApp.Data.Models;
using StudentMvcApp.Entities.DTOs;

namespace StudentMvcApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentDbContext _context;

        public StudentService(StudentDbContext context)
        {
            _context = context;
        }

        public List<StudentDto> GetAll()
        {
            return _context.Students.Select(s => new StudentDto
            {
                Id = (int)s.Id,
                Name = s.Name ?? string.Empty,
                Age = (int)(s.Age ?? 0),
                Course = s.Course ?? string.Empty
            }).ToList();
        }

        public StudentDto GetById(int id)
        {
            var student = _context.Students.Find((long)id);
            if (student == null) return null!;

            return new StudentDto
            {
                Id = (int)student.Id,
                Name = student.Name ?? string.Empty,
                Age = (int)(student.Age ?? 0),
                Course = student.Course ?? string.Empty
            };
        }

        public void Add(StudentDto studentDto)
        {
            var student = new Student
            {
                Name = studentDto.Name,
                Age = studentDto.Age,
                Course = studentDto.Course
            };
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(StudentDto studentDto)
        {
            var student = _context.Students.Find((long)studentDto.Id);
            if (student != null)
            {
                student.Name = studentDto.Name;
                student.Age = studentDto.Age;
                student.Course = studentDto.Course;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var student = _context.Students.Find((long)id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}