using System.Web.Mvc;
using ADO_CRUD.Models;
namespace ADO_CRUD.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentDAL dal = new StudentDAL();
        public ViewResult DisplayStudents()
        {
            var list = dal.GetAll();
            return View(list);
        }

        public ActionResult DisplayStudent(int id)
        {
            var student = dal.GetStudent(id);
            if(student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        [HttpGet]
        public ViewResult AddStudent() => View();

        [HttpPost]
        public ActionResult AddStudent(Student std)
        {
            if(ModelState.IsValid)
            {
                dal.AddStudent(std);
                return RedirectToAction("DisplayStudents");
            }
            return View(std);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            Student std = dal.GetStudent(id);
            if(std == null)
            {
                return HttpNotFound();
            }
            return View(std);
        }

        [HttpPost]
        public ActionResult UpdateStudent(Student std)
        {
            if(ModelState.IsValid)
            {
                dal.UpdateStudent(std);
                return RedirectToAction("DisplayStudents");
            }
            return View(std);
        }

        public ActionResult DeleteStudent(int id)
        {
            dal.DeleteStudent(id);
            return RedirectToAction("DisplayStudents");
        }
    }
}