using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoAssessment.Service;
using TodoAssessment.Model;

namespace TodoAssessment.View
{
    internal class DashboardView
    {
        private readonly TodoService _todoService;
        private readonly AuthenticationView _authenticationView;

        public DashboardView(TodoService todoservice)
        {
            this._todoService = todoservice;
        }
        //Guid CurrentUserId = Helper.UserSession.CurentUserId;
        //string CurrentUser = Helper.UserSession.CurrentName;
        public void Show(Guid id)
        {
            while (true)
            {
                Console.WriteLine(@"
DASHBOARD OPTIONS
1.VIEW ALL ITEMS
2.ADD NEW TODO
3.DELETE A TODO ITEM
4.UPDATE A TODO ITEM
5.LOGOUT
");
                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                switch (choice)
                {
                    case "1":
                        int count = 0;
                        this.DisplayItems(out count, id);
                        Helper.ConsoleHelper.ClearScreen();
                        break;
                    case "2":
                        Console.WriteLine("Add a new todo item");
                        Console.Write("Enter Heading: ");
                        string heading = (Console.ReadLine() ?? string.Empty).Trim();
                        Console.Write("Enter your Description: ");
                        string description = (Console.ReadLine() ?? string.Empty).Trim();
                        Console.WriteLine("Enter date: ");
                        DateTime date;
                        bool CanParse = DateTime.TryParse(Console.ReadLine(), out date);
                        Todo todo = new Todo(Guid.NewGuid(), id, heading, description, date, Status.Pending);
                        this._todoService.AddItem(todo);
                        Console.WriteLine("Todo successfully added");
                        Helper.ConsoleHelper.ClearScreen();
                        break;
                    case "3":
                        Console.WriteLine("Delete a todo item");
                        this.DeleteItem(id);
                        break;
                    case "4":
                        Console.WriteLine("Delete a todo item");
                        this.DeleteItem(id);
                        break;
                    default:
                        Console.WriteLine("Invalid input.");
                        return;

                }
            }

        }

        public void DisplayItems(out int count,Guid id)
        {
            Console.WriteLine("View all items");
            List<Todo> todolist = this._todoService.GetAllItemsByUser(id).ToList();
            foreach (Todo item in todolist)
            {
                Console.WriteLine($"{item.Heading,-15} {item.Date,-15} {item.Description,-15} {item.CurrentStatus}");
            }
            count = todolist.Count();
        }

        public void DeleteItem(Guid id)
        {
            Console.WriteLine("Select position to delete");
            List<Todo> todolist = this._todoService.GetAllItemsByUser(id).ToList();
            int position;
            bool isValid= int.TryParse(Console.ReadLine(), out position);
            if(position<0 || position > todolist.Count())
            {
                Console.WriteLine("Invalid position entered");
            }
            Todo deleteItem = todolist[position];
            this._todoService.DeleteItem(deleteItem.Id);
        }
        public void UpdateItem(Guid id) {
            Console.WriteLine("Select position to update");
            List<Todo> todolist = this._todoService.GetAllItemsByUser(id).ToList();
            int position;
            bool isValid = int.TryParse(Console.ReadLine(), out position);
            if (position < 0 || position > todolist.Count())
            {
                Console.WriteLine("Invalid position entered");
            }
            Todo deleteItem = todolist[position];
            Console.Write("Enter Heading: ");
            string heading = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Enter your Description: ");
            string description = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine("Enter date: ");
            DateTime date;
            bool CanParse = DateTime.TryParse(Console.ReadLine(), out date);
            Console.Write(@"
Enter your status:
1.Completed
2.Pending");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            switch (choice) {
                case "1":
                    Todo newtodo = new Todo(Guid.NewGuid(), id, heading, description, date, Status.Completed);
                    this._todoService.UpdateItem(newtodo);
                    break;
                case "2":
                    newtodo = new Todo(Guid.NewGuid(), id, heading, description, date, Status.Pending);
                    this._todoService.UpdateItem(newtodo);
                    break;
                default:
                    Console.WriteLine("Invalid input.");
                    return;
            }
            Helper.ConsoleHelper.ClearScreen();
        }

    }
}
