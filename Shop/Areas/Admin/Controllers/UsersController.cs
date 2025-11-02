using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DataLayer;
using Shop.Utilities;

namespace Shop.Areas.Admin.Controllers
{
    [ShopAuthorize(Roles = "admin")]
    public class UsersController : Controller
    {
        private RepositoryFactory repositoryFactory = new RepositoryFactory();

        // GET: Admin/Users
        public ActionResult Index()
        {
            var users = repositoryFactory.UsersRepository.GetAll();
            return View(users);
        }

        // GET: Admin/Users/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Users users = repositoryFactory.UsersRepository.GetById(id.Value);
            if (users == null)
            {
                return HttpNotFound();
            }
            return View(users);
        }

        public ActionResult Create()
        {
            ViewBag.RoleId = new SelectList(repositoryFactory.db.Roles, "RoleId", "RoleTitle");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "UserId,RoleId,UserName,Email,Password,IsActive")] Users user)
        {
            if (ModelState.IsValid)
            {
                var newUser = UserUtils.CreateUser(user.UserName, user.Email, user.Password, user.IsActive, user.RoleId);
                repositoryFactory.UsersRepository.Add(newUser);
                repositoryFactory.Save();
                return RedirectToAction("Index");
            }

            ViewBag.RoleId = new SelectList(repositoryFactory.db.Roles, "RoleId", "RoleTitle", user.RoleId);
            return View(user);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Users users = repositoryFactory.UsersRepository.GetById(id.Value);
            if (users == null)
            {
                return HttpNotFound();
            }
            ViewBag.RoleId = new SelectList(repositoryFactory.db.Roles, "RoleId", "RoleTitle", users.RoleId);
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "UserId,RoleId,UserName,Email,IsActive,RegisterDate,Password,ActiveCode")] Users users)
        {
            Console.WriteLine("hi");
            if (ModelState.IsValid)
            {
                repositoryFactory.UsersRepository.Edit(users);
                repositoryFactory.Save();
                return RedirectToAction("Index");
            }
            ViewBag.RoleId = new SelectList(repositoryFactory.db.Roles, "RoleId", "RoleTitle", users.RoleId);
            return View(users);
        }

        // GET: Admin/Users/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Users users = repositoryFactory.UsersRepository.GetById(id.Value);
            if (users == null)
            {
                return HttpNotFound();
            }
            return View(users);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            repositoryFactory.UsersRepository.Delete(id);
            repositoryFactory.Save();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                repositoryFactory.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
