using AutoMapper;
using BLL.DTOs;
using BLL.Service.Abstraction;
using DAL.Entities;
using DAL.Enums;
using DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BLL.Service.Impelementation
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<TaskDto> CreateTask(CreateTaskDto dto, int userId)
        {
            var task = _mapper.Map<TaskItem>(dto);

            task.UserId = userId;
            task.ProjectId = dto.ProjectId; 

            var result = await _repo.AddAsync(task, userId);

            return _mapper.Map<TaskDto>(result);
        }

        public async Task UpdateTask(UpdateTaskDto dto, int userId)
        {
            var task = await _repo.GetByIdAsync(dto.Id, userId);

            if (task == null)
                throw new Exception("Task not found");

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.DueDate = dto.DueDate;

            await _repo.UpdateAsync(task, userId);
        }

        public async Task DeleteTask(int id, int userId)
        {
            await _repo.DeleteAsync(id, userId);
        }


        public async Task<List<TaskDto>> GetTasks(int? projectId, TaskItemStatus? status, int userId)
        {
            var query = _repo.Query().Where(t => t.UserId == userId);

            if (projectId.HasValue)
                query = query.Where(t => t.ProjectId == projectId.Value);

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            var tasks = await query.ToListAsync();

            return _mapper.Map<List<TaskDto>>(tasks);
        }
        public async Task<TaskDto> GetTaskById(int id, int userId)
        {
            var task = await _repo.GetByIdAsync(id, userId);

            if (task == null)
                return null;

            return _mapper.Map<TaskDto>(task);
        }
    }
}
