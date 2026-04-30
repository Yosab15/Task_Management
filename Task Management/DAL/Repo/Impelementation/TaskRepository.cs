using DAL.Database;
using DAL.Entities;
using DAL.Enums;
using DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repo.Impelementation
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }
        public IQueryable<TaskItem> Query()
        {
            return _context.Tasks.AsQueryable();
        }

        public async Task<TaskItem> AddAsync(TaskItem task, int userId)
        {
            task.UserId = userId;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task UpdateAsync(TaskItem task, int userId)
        {
            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == task.Id && t.UserId == userId);

            if (existingTask == null)
                throw new KeyNotFoundException("Task not found or not allowed");

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.Status = task.Status;
            existingTask.DueDate = task.DueDate;

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id, int userId)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null)
                throw new KeyNotFoundException("Task not found or not allowed");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TaskItem>> GetByProjectId(int projectId, int userId)
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId && t.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<TaskItem>> GetByStatus(TaskItemStatus status, int userId)
        {
            return await _context.Tasks
                .Where(t => t.Status == status && t.UserId == userId)
                .ToListAsync();
        }
        public async Task<TaskItem> GetByIdAsync(int id, int userId)
        {
            return await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }
    }
}
