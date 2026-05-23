using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApi.Client.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskItemController(ILogger<TaskItemController> logger, ITaskItemService taskItemService)
    : ControllerBase
{
    private const string AbsenceMessage = "No tasks were found :(";
    private const string ExistenceMessage = "Found {ListCount} tasks";
    private readonly ILogger<TaskItemController> logger = logger;
    private readonly ITaskItemService taskItemService = taskItemService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItemWebApiModel>>> GetAllAsync()
    {
        var tasksDto = await this.taskItemService.GetAllAsync();

        if (tasksDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tasksWebApi = tasksDto.Adapt<IEnumerable<TaskItemWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tasksWebApi.Count());
        return this.Ok(tasksWebApi);
    }

    [HttpGet]
    [Route("user/{userId:int}/tag/{tagId:int}")]
    public async Task<ActionResult<IEnumerable<TaskItemWebApiModel>>> GetTasksByTagAsync(int userId, int tagId)
    {
        var tasksDto = await this.taskItemService.GetTasksByTagAsync(userId, tagId);

        if (tasksDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tasksWebApi = tasksDto.Adapt<IEnumerable<TaskItemWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tasksWebApi.Count());
        return this.Ok(tasksWebApi);
    }

    [HttpPost]
    [Route("assigned/{userId:int}")]
    public async Task<ActionResult<IEnumerable<TaskItemWebApiModel>>> GetAllAssignedTasksFilteredAsync(int userId, FilterTaskWebApiModel filterModel)
    {
        var filter = filterModel.Adapt<FilterTaskDto>();
        var tasksDto = await this.taskItemService.GetAllAssignedTasksFilteredAsync(userId, filter);

        if (tasksDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tasksWebApi = tasksDto.Adapt<IEnumerable<TaskItemWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tasksWebApi.Count());
        return this.Ok(tasksWebApi);
    }

    [HttpPost]
    [Route("search/{userId:int}")]
    public async Task<ActionResult<IEnumerable<TaskItemWebApiModel>>> SearchAsync(int userId, SearchWebApiModel searchModel)
    {
        var search = searchModel.Adapt<SearchDto>();
        var tasksDto = await this.taskItemService.SearchAsync(userId, null, search);

        if (tasksDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tasksWebApi = tasksDto.Adapt<IEnumerable<TaskItemWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tasksWebApi.Count());
        return this.Ok(tasksWebApi);
    }

    [HttpPost]
    [Route("search-by-todoList/{todoListId:int}")]
    public async Task<ActionResult<IEnumerable<TaskItemWebApiModel>>> SearchByTodoListAsync(int todoListId, SearchWebApiModel searchModel)
    {
        var search = searchModel.Adapt<SearchDto>();
        var tasksDto = await this.taskItemService.SearchAsync(null, todoListId, search);

        if (tasksDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tasksWebApi = tasksDto.Adapt<IEnumerable<TaskItemWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tasksWebApi.Count());
        return this.Ok(tasksWebApi);
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TaskItemWebApiModel>> GetByIdAsync(int id)
    {
        var tasksDto = await this.taskItemService.GetByIdAsync(id);

        if (tasksDto == null)
        {
            this.logger.LogWarning("No tasks with id:{ID} were found :(", id);
            return this.NotFound();
        }

        var tasksWebApi = tasksDto.Adapt<TaskItemWebApiModel>();

        this.logger.LogInformation("An instance of task with id:{Id} was found", tasksWebApi.Id);
        return this.Ok(tasksWebApi);
    }

    [HttpGet]
    [Route("detailed/{id:int}")]
    public async Task<ActionResult<TaskItemWebApiModel>> GetByIdDetailedAsync(int id)
    {
        var taskDto = await this.taskItemService.GetByIdDetailedAsync(id);

        if (taskDto == null)
        {
            this.logger.LogWarning("No tasks with id:{ID} were found :(", id);
            return this.NotFound();
        }

        var tasksWebApi = taskDto.Adapt<TaskItemWebApiModel>();

        this.logger.LogInformation("An instance of task with id:{Id} was found", tasksWebApi.Id);
        return this.Ok(tasksWebApi);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTaskItemAsync(TaskItemWebApiModel model)
    {
        try
        {
            var taskDto = model.Adapt<TaskItemDto>();
            var listRespose = await this.taskItemService.AddAsync(taskDto);

            this.logger.LogDebug("Successfully appended new task with an id:{Id}", listRespose.Id);
            return this.Created("/api/todolist", listRespose);
        }
        catch (Exception ex)
        {
            return ExceptionHandler.HandleException(ex, this.logger);
        }
    }

    [HttpPut]
    [Route("{id:int}")]
    public async Task<IActionResult> UpdateTaskItemAsync(int id, TaskItemWebApiModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest();
        }

        try
        {
            var taskDto = model.Adapt<TaskItemDto>();
            await this.taskItemService.UpdateAsync(taskDto);

            this.logger.LogDebug("Task with an id:{Id} was updated", taskDto.Id);
            return this.NoContent();
        }
        catch (Exception ex)
        {
            return ExceptionHandler.HandleException(ex, this.logger);
        }
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<ActionResult> DeleteTaskItemAsync(int id)
    {
        await this.taskItemService.DeleteAsync(id);
        return this.NoContent();
    }
}
