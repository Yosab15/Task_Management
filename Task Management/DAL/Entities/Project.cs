using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Project
    {

        
            public int Id { get; set; }

            public string Name { get; set; }
            public string Description { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.Now;
            public int UserId { get; set; }

             // Navigation Property 
              public User User { get; set; }

            // Navigation Property
            public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();



    }
}
