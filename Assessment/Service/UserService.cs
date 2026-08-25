using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assessment.Repository;
using Assessment.Models;
using Assessment.Repository;

namespace Assessment.Service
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
        
        public 
    }
}
