using DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class TaskItem
    {

        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public TaskItemStatus Status { get; set; }

        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // FK
        public int ProjectId { get; set; }

        // Navigation
        public Project Project { get; set; }
        public int? UserId { get; set; }
        public User User { get; set; }


    }
}
