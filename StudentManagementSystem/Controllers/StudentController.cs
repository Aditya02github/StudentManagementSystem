using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        StudentMVCDBEntities db=new StudentMVCDBEntities();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if(Session["User"] == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
        }
        #region Display Students/Display Search Students
        public ActionResult Index(string search)
        {

            var students = db.Students.ToList();
            if(!string.IsNullOrEmpty(search))
            {
                students = students
     .Where(s => s.Name != null && s.Name.ToLower().Contains(search.ToLower()))
     .ToList();
            }
            return View(students);
        }
        #endregion

        #region Add Students
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                TempData["Success"] = "Student added successfully!";

                return RedirectToAction("Index");
            }
            return View(student);
        }

        #endregion

        #region Edit Student
        public ActionResult Edit(int id)
        {
            var student=db.Students.Find(id);
            return View(student);
        }

        [HttpPost]
        public ActionResult Edit(Student student)
        {
            db.Entry(student).State= EntityState.Modified;
            db.SaveChanges();
            TempData["Success"] = "Student updated successfully!";
            return RedirectToAction("Index");

        }

        #endregion

        #region delete Student
        public ActionResult Delete(int id)
        {
            var student=db.Students.Find(id);
            return View(student);
        }

        [HttpPost,ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var student =db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            TempData["Success"] = "Student deleted successfully!";

            return RedirectToAction("Index");
        }

        #endregion
    }
}