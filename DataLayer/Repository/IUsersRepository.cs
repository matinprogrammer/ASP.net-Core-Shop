using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IUsersRepository
    {
        bool IsEmailInDb(string email);
        bool Add(Users user);
        Users GetById(int id);
        Users GetByEmail(string email);
        Users GetByActiveCode(string activeCode);
        Users GetByUserName(string userName);
        Users Authenticate(string email, string password);
        IEnumerable<Users> GetAll();
        bool Activate(Users user);
        bool Activate(int id);
        bool Delete(Users user);
        bool Delete(int id);
        bool Edit(Users user);
        void SetNewActiveCode(Users user, string guid);
        string[] GetUserRule(string username);
        string[] GetUserRule(Users user);
    }
}
