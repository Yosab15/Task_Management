using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repo.Abstraction
{
    public interface IProjectRepository
    {
        Task<Project> AddAsync(Project project);
        Task<List<Project>> GetAllAsync(int userId);
        Task<Project> GetByIdAsync(int id,int userId);
        Task<Project> GetProjectWithTasks(int id,int userId);

    }
}
