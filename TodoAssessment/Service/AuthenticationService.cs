using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoAssessment.Model;

namespace TodoAssessment.Service
{
    internal class AuthenticationService
    {
        private readonly UserService _userService;
        public AuthenticationService(UserService userService)
        {
            this._userService = userService;
        }
        public 
        public void Register(User user)
        {
            this._userService.AddUser(user);
        }

        public bool Login(Guid id, string password)
        {
            User? user = this._userService.GetUserById(id);
            if (user == null)
            {
                return false;
            }
            if (user.Password != password)
            {
                return false;
            }
            Helper.UserSession.LoginSession(user);
            return true;
        }

        public void Logout()
        {
            Helper.UserSession.LogoutSession();
        }

        public Guid? GetIdByemployeeId(string employeeId)
        {
            return this._userService.GetIdByemployeeId(employeeId);
        }
    }
}
