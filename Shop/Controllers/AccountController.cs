using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataLayer;
using System.Security.Cryptography;
using System.Web.Security;

namespace Shop.Controllers
{
    public class AccountController : Controller
    {
        RepositoryFactory repositoryFactory = new RepositoryFactory();

        [Route("Register")]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Route("Register")]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel register)
        {
            if (ModelState.IsValid)
            {
                if (!repositoryFactory.UsersRepository.IsEmailInDb(register.Email.Trim().ToLower()))
                {
                    Users user = Shop.UserUtils.CreateUser(
                        register.UserName,
                        register.Email.Trim().ToLower(),
                        register.Password
                    );
                    repositoryFactory.UsersRepository.Add(user);
                    repositoryFactory.Save();

                    // Send Active Email
                    string body = PartialToStringClass.RenderPartialView("ManageEmail", "ActivationEmail", user);
                    SendEmail.Send(user.Email, "ایمیل فعالسازی", body);

                    return View("SuccessRegister", user);
                }
                else
                {
                    ModelState.AddModelError("Email", "ایمیل وارد شده تکراری است");
                    return View(register);
                }
            }
            else
            {
                return View(register);
            }
        }

        [Route("Login")]
        public ActionResult Login()
        {
            return View();
        }

        [Route("Login")]
        [HttpPost]
        public ActionResult Login(LoginViewModel login, string ReturnUrl="/")
        {
            if (ModelState.IsValid)
            {

                var user = UserUtils.LoginUser(login.Email, login.Password);
                if (user != null)
                {
                    if (user.IsActive)
                    {
                        FormsAuthentication.SetAuthCookie(user.UserName, login.RememberMe);
                        return Redirect(ReturnUrl);
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "حساب کاربری شما فعال نشده است");
                    }
                }
                else
                {
                    ModelState.AddModelError("Email", "کاربری با اطلاعات وارد شده یافت نشد");
                }
            }
            return View(login);
        }

        [Route("Logout")]
        public ActionResult logout()
        {
            FormsAuthentication.SignOut();
            return Redirect("/");
        }

        public ActionResult ActiveUser(string id) // id is active code
        {
            var user = repositoryFactory.UsersRepository.GetByActiveCode(id);
            if (user == null)
            {
                return HttpNotFound(id);
            }
            repositoryFactory.UsersRepository.Activate(user);
            repositoryFactory.UsersRepository.SetNewActiveCode(user, Security.CreateGuid());
            repositoryFactory.Save();
            return View(user);
        }

        [Route("ForgotPassword")]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [Route("ForgotPassword")]
        [HttpPost]
        public ActionResult ForgotPassword(ForgotPasswordViewModel forgot)
        {
            if (ModelState.IsValid)
            {
                var user = repositoryFactory.UsersRepository.GetByEmail(forgot.Email);
                if (user != null)
                {
                    if (user.IsActive)
                    {
                        string bodyEmail = PartialToStringClass.RenderPartialView("ManageEmail", "RecoveryPassword", user);
                        SendEmail.Send(user.Email, "بازیابی کلمه عبور", bodyEmail);
                        return View("SucessForgotPassword", user);
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "حساب کاربری شما فعال نیست");
                    }
                }
                else
                {
                    ModelState.AddModelError("Email", "کاربری یافت نشد");
                }
            }
            return View();
        }

        public ActionResult RecoveryPassword(string id) // id is ForgotCode
        {
            return View();
        }

        [HttpPost]
        public ActionResult RecoveryPassword(string id, RecoveryPasswordViewModel recovery) // id is ForgotCode
        {
            if (ModelState.IsValid)
            {
                var user = repositoryFactory.UsersRepository.GetByActiveCode(id);
                if (user != null)
                {
                    user.Password = Security.CreateHashPassword(recovery.Password);
                    user.ActiveCode = Security.CreateGuid();
                    repositoryFactory.Save();
                    return Redirect("/Login?recovery=true");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            return View();
        }
    }
}