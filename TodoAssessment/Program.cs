using TodoAssessment.Repository;
using TodoAssessment.Service;
using TodoAssessment.View;

namespace TodoAssessment
{
    internal class Program
    {
        static void Main()
        {
            ITodoRepository todorepository = new JsonTodoRepository("todo.json");
            IUserRepository userRepository = new JsonUserRepository("user.json");
            TodoService todoService = new TodoService(todorepository);
            UserService userService = new UserService(userRepository);
            AuthenticationService authenticationService = new AuthenticationService(userService);
            DashboardView dashboardView = new DashboardView(todoService);
            AuthenticationView authenticationView = new AuthenticationView(authenticationService, dashboardView);
            authenticationView.Show();

        }
    }
}
