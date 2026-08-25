using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoAssessment.Service;
using TodoAssessment.Model;

namespace TodoAssessment.View
{
    internal class AuthenticationView
    {
        private readonly AuthenticationService _authenticationService;
        private readonly DashboardView _dashboardView;
        public AuthenticationView(AuthenticationService service, DashboardView dashboardView)
        {
            this._authenticationService = service;
            this._dashboardView = dashboardView;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine(@"
Welcome to Todo List Manager
1.Register
2.Login
");
                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                switch (choice)
                {
                    case "1":
                        this.Register();
                        break;
                    case "2":
                        this.Login();
                        break;
                    default:
                        Console.WriteLine("Invalid input.");
                        break;

                }
            }
        }
        private void Register()
        {
            Console.Write("Enter Employee id: ");
            string employeeId = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Enter your Name: ");
            string name = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine("Enter Password: ");
            string password = (Console.ReadLine() ?? string.Empty).Trim();
            User user = new User(Guid.NewGuid(), employeeId, name, password);
            this._authenticationService.Register(user);
            Console.WriteLine("User Successfully registered");
            Helper.ConsoleHelper.ClearScreen();
        }

        private void Login()
        {
            Console.Write("Enter Employee id: ");
            string employeeId = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine("Enter Password: ");
            string password = (Console.ReadLine() ?? string.Empty).Trim();
            Guid? id = this._authenticationService.GetIdByemployeeId(employeeId);
            if (id == null)
            {
                Console.WriteLine("User doesn't exist.");
            }
            bool isLoggedIn = this._authenticationService.Login(id.Value, password);
            if (isLoggedIn)
            {
                Console.WriteLine("User successfully Logged In");
            }
            else
            {
                Console.WriteLine("Invalid password.");
            }
            Helper.ConsoleHelper.ClearScreen();
            this._dashboardView.Show(id.Value);
        }
    }
}
