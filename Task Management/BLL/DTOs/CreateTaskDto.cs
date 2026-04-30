using DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class CreateTaskDto
    {

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public int ProjectId { get; set; }

        public DateTime DueDate { get; set; }

        public TaskItemStatus Status { get; set; } = TaskItemStatus.New;



    }
}
