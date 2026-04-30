using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DAL.Enums;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class UpdateTaskDto
    {
        [Required]
        public int Id { get; set; }


        public string Title { get; set; }
        public string Description { get; set; }

        public TaskItemStatus Status { get; set; }

        public DateTime DueDate { get; set; }

    }
}
