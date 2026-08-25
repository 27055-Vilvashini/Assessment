using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Assessment.Models;

namespace Assessment.Repository
{
    internal interface IUserRepository
    {
        User? GetUserById(Guid id);
        void AddUser(User user);
    }
}
