using BLL.DTOs;
using BLL.Service.Abstraction;
using DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Task_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public TasksController(ITaskService service, ILogger<ExceptionMiddleware> logger)
        {
            _service = service;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("Invalid token");

            return int.Parse(userIdClaim);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var userId = GetUserId();
            var result = await _service.CreateTask(dto, userId);
            _logger.LogInformation(JsonSerializer.Serialize(result));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateTaskDto dto)
        {
            var userId = GetUserId();
            _logger.LogInformation($"task id is {dto.Id}");
            await _service.UpdateTask(dto, userId);
            _logger.LogInformation($"this task {dto.Id} updated successfully");
            return Ok(new { success = true, message = "Updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            _logger.LogInformation($"task id is {id}");
            await _service.DeleteTask(id, userId);
            _logger.LogInformation($"this task {id}Deleted successfully");
            return Ok(new { success = true, message = "Deleted successfully" });
        }


        [HttpGet]
        public async Task<IActionResult> GetTasks(int? projectId, TaskItemStatus? status)
        {
            var userId = GetUserId();
            var result = await _service.GetTasks(projectId, status, userId);
            _logger.LogInformation(JsonSerializer.Serialize(result));
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            _logger.LogInformation($"task id is {id}");
            var result = await _service.GetTaskById(id, userId);
            _logger.LogInformation(JsonSerializer.Serialize(result));
            if (result == null)
                return NotFound(new
                {
                    success = false,
                    message = "Task not found"
                });

            return Ok(result);
        }

        
    }
}