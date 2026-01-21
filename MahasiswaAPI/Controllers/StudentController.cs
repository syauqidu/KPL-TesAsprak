using MahasiswaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MahasiswaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly string _filePath = "Data/students.json";

        public StudentController()
        {
            if (!System.IO.File.Exists(_filePath))
            {
                System.IO.File.WriteAllText(_filePath, "[]");
            }
        }

        private List<Student> ReadStudents()
        {
            if (!System.IO.File.Exists(_filePath))
            {
                return new List<Student>();
            }
            var json = System.IO.File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
        }

        private void WriteStudents(List<Student> students)
        {
            var json = JsonConvert.SerializeObject(students, Formatting.Indented);
            System.IO.File.WriteAllText(_filePath, json);
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = ReadStudents();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var students = ReadStudents();
            var student = students.FirstOrDefault(o => o.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult CreateStudent([FromBody] Student student)
        {
            var students = ReadStudents();
            if (students != null && students.Any())
            {
                student.Id = students.Max(m => m.Id) + 1;
            }
            else
            {
                student.Id = 1;
            }
            students.Add(student);

            WriteStudents(students);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Student updatedStudent)
        {
            var students = ReadStudents();
            var student = students.FirstOrDefault(o => o.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            student.Nama = updatedStudent.Nama;
            student.Umur = updatedStudent.Umur;
            student.Jurusan = updatedStudent.Jurusan;

            WriteStudents(students);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var students = ReadStudents();
            var student = students.FirstOrDefault(o => o.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            students.Remove(student);
            WriteStudents(students);
            return NoContent();
        }
    }
}
