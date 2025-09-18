using Microsoft.AspNetCore.Mvc;
using WebAPI1;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentRepository _studentRepo;

    public StudentController(IStudentRepository studentRepo)
    {
        _studentRepo = studentRepo;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_studentRepo.GetAllStudents());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var student = _studentRepo.GetStudentById(id);
        if (student == null)
            return NotFound();
        return Ok(student);
    }

    [HttpPost]
    public IActionResult Create([FromBody] TblStudent student)
    {
        _studentRepo.AddStudent(student);
        return Ok(student);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] TblStudent student)
    {
        if (id != student.StudId)
            return BadRequest();

        _studentRepo.UpdateStudent(student);
        return Ok(student);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _studentRepo.DeleteStudent(id);
        return NoContent();
    }
}
