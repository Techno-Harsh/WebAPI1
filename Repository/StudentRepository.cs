using System.Collections.Generic;
using System.Linq;
using WebAPI1;

public class StudentRepository : IStudentRepository
{
    private readonly PrecticeContext _context;

    public StudentRepository(PrecticeContext context)
    {
        _context = context;
    }

    public IEnumerable<TblStudent> GetAllStudents()
    {
        return _context.TblStudents.ToList();
    }

    public TblStudent GetStudentById(int id)
    {
        return _context.TblStudents.Find(id);
    }

    public void AddStudent(TblStudent student)
    {
        _context.TblStudents.Add(student);
        _context.SaveChanges();
    }

    public void UpdateStudent(TblStudent student)
    {
        _context.TblStudents.Update(student);
        _context.SaveChanges();
    }

    public void DeleteStudent(int id)
    {
        var student = _context.TblStudents.Find(id);
        if (student != null)
        {
            _context.TblStudents.Remove(student);
            _context.SaveChanges();
        }
    }
}
