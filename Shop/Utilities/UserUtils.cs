using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace Shop
{
    public static class UserUtils
    {
        public static Users CreateUser(string username, string Email, string password, bool isActive = false, int roleId = 1)
        {
            Users user = new Users()
            {
                Email = Email,
                UserName = username,
                Password = Security.CreateHashPassword(password),
                ActiveCode = Security.CreateGuid(),
                IsActive = isActive,
                RegisterDate = DateTime.Now,
                RoleId = roleId,
                IsDeleted = false
            };
            return user;
        }

        public static Users LoginUser(string email, string password)
        {
            using (var RF = new RepositoryFactory())
            {
                var user = RF.UsersRepository.GetByEmail(email);
                if (user == null)
                {
                    return null;
                }
                if (Security.VerifyPassword(password, user.Password))
                {
                    return user;
                }
                return null;
            }
        }
    }
}