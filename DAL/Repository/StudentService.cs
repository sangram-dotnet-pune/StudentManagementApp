using Microsoft.IdentityModel.Tokens;
using StudentManagementApp.DAL.Interface;
using StudentManagementApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagementApp.DAL.Repository
{
    public class StudentManagementService : IStudentInterface
    {
        private IStudentRepository _repo;
        public StudentManagementService(IStudentRepository repo)
        {
            this._repo = repo;
        }

        public Student AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException("The STudent Object is null");

            if (student.FirstName.IsNullOrEmpty()) throw new ArgumentNullException("Invaild Name");
            if (student.LastName.IsNullOrEmpty()) throw new ArgumentNullException("Invaild Name");

            var s=_repo.GetStudentById(student.StudentId);
            if (s != null)
            {
                throw new Exception("The Student already exits !!!");

            }

            _repo.AddStudent(student);
            return student;

        }

        public Student DeleteStudent(int studentId)
        {
            var s = _repo.GetStudentById(studentId);

            if (s == null)
            {
              throw new Exception($"Student {studentId} does not exist");
            }
            var st = _repo.DeleteStudent(studentId);
            return st;
        }

        public IEnumerable<Student> GetAllStudents()
        {
           var students= _repo.GetAllStudents();
            return students;
        }

        public Student GetStudentById(int studentId)
        {
           var s= _repo.GetStudentById(studentId);
            if (s != null) { return s; }
            else
            {
                throw new ArgumentNullException($"Student with Id= {studentId }Not Found");
            }
        }

        public Student UpdateStudent(Student student)
        {
            var s = _repo.GetStudentById(student.StudentId);

            if (s == null)
            {
                throw new ArgumentNullException($"Student with Id= {student.StudentId}Not Found");
            }

            var st = _repo.UpdateStudent(student);
            return st;

        }
    }
}