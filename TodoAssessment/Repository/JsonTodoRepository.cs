using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TodoAssessment.Model;

namespace TodoAssessment.Repository
{
    internal class JsonTodoRepository : ITodoRepository
    {
        private readonly string _filePath;
        private readonly List<Todo> _todoList;
        public JsonTodoRepository(string filePath)
        {
            this._filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);
            this._todoList = this.Read();
        }

        private List<Todo> Read()
        {
            if (!File.Exists(this._filePath))
            {
                return new List<Todo>();
            }
            string json = File.ReadAllText(this._filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Todo>();
            }
            return JsonSerializer.Deserialize<List<Todo>>(json) ?? new List<Todo>();
        }

        private void Save(List<Todo> todo)
        {
            string json = JsonSerializer.Serialize(this._todoList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(this._filePath, json);
        }
        public void AddItem(Todo todo)
        {
            this._todoList.Add(todo);
            this.Save(this._todoList);

        }
        public void DeleteItem(Todo todo)
        {
            this._todoList.Remove(todo);
            this.Save(this._todoList);
        }
        public IEnumerable<Todo> GetAllItemByUser(Guid userId)
        {
            return this._todoList.Where(x => x.UserId == userId).ToList();
        }

        public Todo? GetItemById(Guid id)
        {
            return this._todoList.FirstOrDefault(x => x.Id == id);
        }

    }
}
