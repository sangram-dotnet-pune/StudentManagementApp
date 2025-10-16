using Microsoft.AspNetCore.Mvc;
using StudentManagementApp.DAL.Interface;
using StudentManagementApp.Models;

namespace StudentManagementApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentInterface _studentRepository;

        public StudentController(IStudentInterface studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // GET: /Student/Index
        public IActionResult Index()
        {
            var students=_studentRepository.GetAllStudents();

            return View(students);
        }

        // GET: /Student/Details/{id}
        public IActionResult Details(int id)
        {
           if(id == 0)
            {
                return BadRequest(new Response
                {
                    status="Fail",
                    message="Id not Found"
                    
                });
            }

           var student= _studentRepository.GetStudentById(id);
            return View(student);


        }

        // GET: /Student/Create
        public IActionResult Create()
        {
           return View();
        }

        // POST: /Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            try
            {
                _studentRepository.AddStudent(student);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) {

                return View("error" + ex.Message);
            }
        }

        // GET: /Student/Edit/{id}
        public IActionResult Edit(int id)
        {
            try
            {
                var s = _studentRepository.GetStudentById(id);
                if (s == null)
                {
                    throw new Exception("Student Not FOund");
                }

                return View(s);
            }

            catch (Exception ex) { return View("Error" + ex.Message); }
        }


        // POST: /Student/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student updatedStudent)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    throw new Exception("Something is wrong");
                }

                _studentRepository.UpdateStudent(updatedStudent);
                return RedirectToAction(nameof(Index));

            }

            catch (Exception ex) {

                return View("Error" + ex.Message);
            
            }
        }

        // GET: /Student/Delete/{id}
        public IActionResult Delete(int id)
        {
            try
            {
                if (id < 0)
                {
                    throw new Exception("Invaild Id");
                }

                var st = _studentRepository.GetStudentById(id);
                if (st == null)
                {
                    throw new Exception("Student does not exit");
                }
                return View(st);

            }
            catch (Exception ex) {
               return View(ex.Message);
            }
        }

        // POST: /Student/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {

            _studentRepository.DeleteStudent(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
