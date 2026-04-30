using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class User
    {

        public int Id { get; set; }

        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();


    }
}
