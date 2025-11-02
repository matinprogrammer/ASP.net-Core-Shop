using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Data.Entity;

namespace DataLayer
{
    public class UsersRepository : IUsersRepository
    {
        Shop_DBEntities db;
        public UsersRepository(Shop_DBEntities context) 
        {
            db = context;
        }

        public bool Activate(Users user)
        {
            user.IsActive = true;
            return true;
        }

        public bool Activate(int id)
        {
            try
            {
                var user = GetById(id);
                Activate(user);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Add(Users user)
        {
            try
            {
                db.Users.Add(user);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private IQueryable<Users> GetUser()
        {
            return db.Users.Where(u => u.IsDeleted == false);
        }
        public Users GetById(int id)
        {
            return GetUser().SingleOrDefault(u => u.UserId == id);
        }

        public Users GetByEmail(string email)
        {
            return GetUser().SingleOrDefault(u =>  u.Email == email);
        }

        public Users Authenticate(string email, string password)
        {
            return GetUser().SingleOrDefault(u => u.Email == email && u.Password == password);
        }

        public Users GetByActiveCode(string activeCode)
        {
            return GetUser().SingleOrDefault(u => u.ActiveCode == activeCode);
        }
        public Users GetByUserName(string username)
        {
            return GetUser().SingleOrDefault(u => u.UserName == username);
        }

        public string[] GetUserRule(string username)
        {
            return GetUser().Where(u => u.UserName == username).Select(u => u.Roles.RoleName).ToArray();
        }

        public string[] GetUserRule(Users user)
        {
            return GetUserRule(user.UserName);
        }

        public bool IsEmailInDb(string email)
        {
            return db.Users.Any(u => u.Email == email);
        }

        public void SetNewActiveCode(Users user, string guid)
        {
            user.ActiveCode = guid;
        }

        public IEnumerable<Users> GetAll()
        {
            var users = GetUser().Include(u => u.Roles);
            return users.ToList();
        }

        public bool Delete(Users user)
        {
            try
            {
                user.IsDeleted = true;
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            return Delete(user);
        }

        public bool Edit(Users user)
        {
            try
            {
                db.Entry(user).State = EntityState.Modified;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}
