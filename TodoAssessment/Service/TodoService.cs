using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoAssessment.Model;
using TodoAssessment.Repository;

namespace TodoAssessment.Service
{
    internal class TodoService
    {
        private readonly ITodoRepository _repository;
        public TodoService(ITodoRepository repository)
        {
            this._repository = repository;
        }

        public bool UpdateItem(Todo todo)
        {
            Todo? existing = this._repository.GetItemById(todo.Id);
            if(existing == null)
            {
                return false;
            }
            existing.Heading = todo.Heading;
            existing.Description = todo.Description;
            existing.Date = todo.Date;
            existing.CurrentStatus = todo.CurrentStatus;
            return true;
        }

        public void AddItem(Todo todo)
        {
            this._repository.AddItem(todo);
        }

        public bool DeleteItem(Guid id)
        {
            Todo? item = this._repository.GetItemById(id);
            if(item == null)
            {
                return false;
            }
            this._repository.DeleteItem(item);
            return true;
        }

        public IEnumerable<Todo> GetAllItemsByUser(Guid id)
        {
            return this._repository.GetAllItemByUser(id);
        }

        public IEnumerable<Todo> GetYearWiseItems(Guid id, int year)
        {
            return this._repository.GetAllItemByUser(id).Where(x => x.Date.Year == year);
        }

        public IEnumerable<Todo> GetMonthWiseItems(Guid id, int month)
        {
            return this._repository.GetAllItemByUser(id).Where(x => x.Date.Month == month);
        }

        public IEnumerable<Todo> GetDayWiseItems(Guid id, int date)
        {
            return this._repository.GetAllItemByUser(id).Where(x => x.Date.Day == date);
        }

    }
}
