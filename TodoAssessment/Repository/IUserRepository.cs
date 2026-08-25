using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TodoAssessment.Model;

namespace TodoAssessment.Repository
{
    internal interface IUserRepository
    {
        User? GetUserById(Guid id);
        void AddUser(User user);
        Guid? GetIdByemployeeId(string employeeId);
    }
}
