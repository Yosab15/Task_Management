using BLL.DTOs;
using DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service.Abstraction
{
    public interface ITaskService
    {
        Task<TaskDto> CreateTask(CreateTaskDto dto, int userId);
        Task UpdateTask(UpdateTaskDto dto, int userId);
        Task<TaskDto> GetTaskById(int id, int userId);
        Task DeleteTask(int id, int userId);
        Task<List<TaskDto>> GetTasks(int? projectId, TaskItemStatus? status, int userId);


    }
}
