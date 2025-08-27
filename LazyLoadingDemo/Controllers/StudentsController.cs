using LazyLoadingDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LazyLoadingDemo.Controllers
{
    public class StudentsController : Controller
    {
        // GET: Students
        private LazyLoadingDBEntities db = new LazyLoadingDBEntities();

        // GET: Students (first 20 records)
        public ActionResult Index()
        {
            var students = db.Students
                             .OrderBy(s => s.StudentId)
                             .Take(20)
                             .ToList();
            return View(students);
        }

        // GET: Students/LoadMore?page=2
        public ActionResult LoadMore(int page)
        {
            int pageSize = 20;
            var students = db.Students
                             .OrderBy(s => s.StudentId)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            if (students == null || students.Count == 0)
            {
                return Content(""); // Bilkul blank return karna, whitespace bhi nahi
            }

            return PartialView("_StudentList", students);
        }
    }
}