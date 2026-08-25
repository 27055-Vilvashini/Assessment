using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoAssessment.Model
{
    internal class User
    {
        public User(Guid userId,string employeeId, string name, string password)
        {
            this.UserId = userId;
            this.EmployeeId = employeeId;
            this.Name = name;
            this.Password = password;

        }
        public Guid UserId { get; set; }
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

    }
}
