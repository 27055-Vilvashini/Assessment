using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TodoAssessment.Model;


namespace TodoAssessment.Repository
{
    internal class JsonUserRepository : IUserRepository
    {
        private readonly string _filePath;
        private readonly List<User> _users;
        public JsonUserRepository(string filePath)
        {
            this._filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);
            this._users = this.Read();
        }

        private List<User> Read()
        {
            if (!File.Exists(this._filePath))
            {
                return new List<User>();
            }
            string json = File.ReadAllText(this._filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<User>();
            }
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        private void Save(List<User> users)
        {
            string json = JsonSerializer.Serialize(this._users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(this._filePath, json);
        }

        public void AddUser(User user)
        {
            this._users.Add(user);
            this.Save(this._users);
        }

        public User? GetUserById(Guid id)
        {
            return this._users.FirstOrDefault(x => x.UserId == id);
        }

        public Guid? GetIdByemployeeId(string employeeId)
        {
            User? user =  this._users.FirstOrDefault(x => x.EmployeeId.Equals(employeeId));
            return user.UserId;
        }

    }
}
