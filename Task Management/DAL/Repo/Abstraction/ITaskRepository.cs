using DAL.Entities;
using DAL.Enums;

namespace DAL.Repo.Abstraction
{
    public interface ITaskRepository
    {
        Task<TaskItem> AddAsync(TaskItem task, int userId);
        Task UpdateAsync(TaskItem task, int userId);
        Task DeleteAsync(int id, int userId);
        Task<TaskItem> GetByIdAsync(int id, int userId);
        IQueryable<TaskItem> Query(); 
    }
}