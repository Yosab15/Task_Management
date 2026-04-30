using BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service.Abstraction
{
    public interface IProjectService
    {
        Task<ProjectDto> CreateProject(CreateProjectDto dto, int userId);
        Task<List<ProjectDto>> GetAllProjects(int userId);
        Task<ProjectDto> GetProjectById(int id, int userId);
        Task<ProjectDto> GetProjectWithTasks(int id, int userId);
    }
}
