using AutoMapper;
using BLL.DTOs;
using BLL.Service.Abstraction;
using DAL.Entities;
using DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service.Impelementation
{
    public class ProjectService : IProjectService
    {

        private readonly IProjectRepository _repo;
        private readonly IMapper _mapper;

        public ProjectService(IProjectRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ProjectDto> CreateProject(CreateProjectDto dto, int userId)
        {
            var project = _mapper.Map<Project>(dto);
            project.UserId = userId;

            var result = await _repo.AddAsync(project);

            return _mapper.Map<ProjectDto>(result);
        }

        public async Task<List<ProjectDto>> GetAllProjects(int userId)
        {
            var projects = await _repo.GetAllAsync(userId);

            return _mapper.Map<List<ProjectDto>>(projects);
        }

        public async Task<ProjectDto> GetProjectById(int id, int userId)
        {
            var project = await _repo.GetByIdAsync(id, userId);

            return _mapper.Map<ProjectDto>(project);
        }

        public async Task<ProjectDto> GetProjectWithTasks(int id, int userId)
        {
            var project = await _repo.GetProjectWithTasks(id, userId);

            return _mapper.Map<ProjectDto>(project);
        }

    }
}
