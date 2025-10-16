using StudentManagementApp.DAL.Interface;
using StudentManagementApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace StudentManagementApp.DAL.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private StudentDbContext _context;
        public StudentRepository(StudentDbContext Context)
        {
            this._context = Context;
        }
      
        public Student GetStudentById(int studentId)
        {
            var s= _context.Students.FirstOrDefault(x => x.StudentId == studentId);

            if(s == null)
            {
                return null;
            }
            return s;
        }

        public IEnumerable<Student> GetAllStudents()
        {
            var Students=_context.Students.ToList();
            return Students;
        }

        public Student AddStudent(Student student)
        {
         _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }


        public Student UpdateStudent(Student updatedStudent)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == updatedStudent.StudentId);
            if (student==null)
            {
                return null;      
               
            
            }


            student.Email = updatedStudent.Email;
            student.FirstName = updatedStudent.FirstName;
            student.LastName = updatedStudent.LastName;
            student.DateOfBirth = updatedStudent.DateOfBirth;

            _context.SaveChanges();

            return student;


        }

        public Student DeleteStudent(int studentId)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == studentId);


            if (student == null) return null;
            _context.Students.Remove(student);
            _context.SaveChanges();
            return student;
        }
    }
}
