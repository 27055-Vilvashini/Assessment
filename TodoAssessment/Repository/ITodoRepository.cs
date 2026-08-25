using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoAssessment.Model;

namespace TodoAssessment.Repository
{
    internal interface ITodoRepository
    {
        void AddItem(Todo todo);
        void UpdateItem(Todo todo);
        void DeleteItem(Todo todo);
        Todo? GetItemById(Guid id);
        IEnumerable<Todo> GetAllTodoByUser(Guid userId);

    }
}
