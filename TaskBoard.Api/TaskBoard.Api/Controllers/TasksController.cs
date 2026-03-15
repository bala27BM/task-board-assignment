using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskService service, ILogger<TasksController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            _logger.LogInformation("Fetching tasks");

            var tasks = await _service.GetTasksAsync();

            return Ok(tasks);
        }
        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskDto dto)
        {
            try
            {
                var task = new TaskItem
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Status = "Todo",
                    CreatedAt = DateTime.UtcNow
                };

                var createdTask = await _service.CreateTaskAsync(task);
                _logger.LogInformation("Creating task with title {Title}", dto.Title);

                return Ok(createdTask);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var task = await _service.GetTaskAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }
        [HttpPut("{id}")] //update api
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
        {
            var task = await _service.GetTaskAsync(id);

            if (task == null)
                return NotFound();

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;

            await _service.UpdateTaskAsync(task);
            _logger.LogInformation("Updating task {Id}", id);

            return NoContent();
        }
        [HttpDelete("{id}")] //delete
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _service.GetTaskAsync(id);

            if (task == null)
                return NotFound();

            await _service.DeleteTaskAsync(id);
            _logger.LogInformation("Deleting task {Id}", id);

            return NoContent();
        }

    }
}
