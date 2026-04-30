using AutoMapper;
using BLL.DTOs;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Mapper
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            // Project Mapping
            CreateMap<CreateProjectDto, Project>();
            CreateMap<Project, ProjectDto>();


            // Task Mapping
            CreateMap<CreateTaskDto, TaskItem>();
            CreateMap<TaskItem, TaskDto>(); 
        }

    }
}
