using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoAssessment.Model;
using TodoAssessment.Repository;

namespace TodoAssessment.Service
{
    internal class UserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository repository)
        {
            this._userRepository = repository;
        }

        public void AddUser(User user)
        {
            this._userRepository.AddUser(user);
        }

        public User? GetUserById(Guid id)
        {
            return this._userRepository.GetUserById(id);
        }
        public Guid? GetIdByemployeeId(string employeeId)
        {
            return this._userRepository.GetIdByemployeeId(employeeId);
        }

    }
}
