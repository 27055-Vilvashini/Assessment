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

        public DashboardView(TodoService todoservice, AuthenticationView authenticationView)
        {
            this._todoService = todoservice;
            this._authenticationView = authenticationView;
        }
        Guid CurrentUserId = Helper.UserSession.CurentUserId;
        string CurrentUser = Helper.UserSession.CurrentName;
        public void Show()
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
                        this.DisplayItems(out count);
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
                        Todo todo = new Todo(Guid.NewGuid(), CurrentUserId, heading, description, date, Status.Pending);
                        this._todoService.AddItem(todo);
                        Console.WriteLine("Todo successfully added");
                        Helper.ConsoleHelper.ClearScreen();
                        break;
                    case "3":
                        Console.WriteLine("Delete a todo item");



                }
            }

        }

        public void DisplayItems(out int count)
        {
            Console.WriteLine("View all items");
            IEnumerable<Todo> todolist = this._todoService.GetAllItemsByUser(CurrentUserId);
            foreach (Todo item in todolist)
            {
                Console.WriteLine($"{item.Heading,-15} {item.Date,-15} {item.Description,-15} {item.CurrentStatus}");
            }
            count = todolist.Count();
        }

        public void DeleteItem()
        {
            Console.WriteLine("Select position to delete");
            List<Todo> todolist = this._todoService.GetAllItemsByUser(CurrentUserId).ToList();
            int position;
            bool isValid= int.TryParse(Console.ReadLine(), out position);
            if(position<0 || position > todolist.Count())
            {
                Console.WriteLine("Invalid position entered");
            }
            Todo deleteItem = todolist[position];
            this._todoService.DeleteItem()
        }
    }
}
