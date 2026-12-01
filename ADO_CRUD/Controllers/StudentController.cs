using System.Web.Mvc;
using ADO_CRUD.Models;
namespace ADO_CRUD.Controllers
{
    public class StudentController : Controller
    {
        StudentDAL dal = new StudentDAL();
        public ViewResult DisplayStudents()
        {
            var list = dal.GetAll();
            return View(list);
        }
    }
}