using BLL.DTOs;
using BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Task_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _service;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ProjectsController(IProjectService service, ILogger<ExceptionMiddleware> logger)
        {
            _service = service;
            _logger = logger;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("UserId")?.Value);
        }





        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectDto dto)
        {
            
            
                var userId = GetUserId();
                var result = await _service.CreateProject(dto, userId);
                 _logger.LogInformation(JsonSerializer.Serialize(result));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          
                var userId = GetUserId();
                var result = await _service.GetAllProjects(userId);
                _logger.LogInformation(JsonSerializer.Serialize(result));
            return Ok(result);
         
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            
                var userId = GetUserId();
                var result = await _service.GetProjectById(id, userId);
                 _logger.LogInformation(JsonSerializer.Serialize(result));   


            if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Project not found"
                    });

                return Ok(result);   
        }

        [HttpGet("{id}/tasks")]
        public async Task<IActionResult> GetWithTasks(int id)
        {
            
                var userId = GetUserId();
                var result = await _service.GetProjectWithTasks(id, userId);
                 _logger.LogInformation(JsonSerializer.Serialize(result));
            if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Project not found"
                    });

                return Ok(result);
           
        }
    }
}