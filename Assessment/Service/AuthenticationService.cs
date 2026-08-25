using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assessment.Models;

namespace Assessment.Service
{
    internal class AuthenticationService
    {
        private readonly UserService _userService;
        public AuthenticationService(UserService userService)
        {
            this._userService = userService;
        }
        public bool Register(User user)
        {
            
        }

        public bool Login()
        {

        }
    }
}
