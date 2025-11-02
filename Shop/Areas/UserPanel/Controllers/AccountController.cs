using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Shop.Areas.UserPanel.Controllers
{
    public class AccountController : Controller
    {
        RepositoryFactory repositoryFactory = new RepositoryFactory();
        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ChangePassword(ChangePasswordViewModel change)
        {
            if (ModelState.IsValid)
            {
                var user = repositoryFactory.UsersRepository.GetByUserName(User.Identity.Name);
                if (Security.VerifyPassword(change.OldPassword, user.Password))
                {
                    user.Password = Security.CreateHashPassword(change.Password);
                    repositoryFactory.Save();
                    ViewBag.IsSuccess = true;
                }
                else
                {
                    ModelState.AddModelError("OldPassword", "کلمه عبور فعبی درست نمیباشد.");
                }
            }
            return View();
        }
    }
}