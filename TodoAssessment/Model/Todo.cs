using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoAssessment.Model
{
    internal enum Status
    {
        Completed,
        Pending,
    }
    internal class Todo
    {

        public Todo(Guid id, Guid userId, string heading, string description, DateTime date, Status currentStatus)
        {
            this.Id = id; ;
            this.UserId = userId ;
            this.Heading = heading;
            this.Description = description;
            this.Date = date;
            this.CurrentStatus = currentStatus;
        }
        public Guid Id { get; }

        public Guid UserId { get; }
        public string Heading { get; set; }
        public string Description {  get; set; }
        public DateTime Date {  get; set; } 
        public Status CurrentStatus { get; set; }

    }
}
