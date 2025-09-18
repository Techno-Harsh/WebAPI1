using System.Collections.Generic;
using WebAPI1;

public interface IStudentRepository
{
    IEnumerable<TblStudent> GetAllStudents();
    TblStudent GetStudentById(int id);
    void AddStudent(TblStudent student);
    void UpdateStudent(TblStudent student);
    void DeleteStudent(int id);
}
