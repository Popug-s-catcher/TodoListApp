using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApi.Client.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagController(ILogger<TagController> logger, ITagService tagService)
    : ControllerBase
{
    private const string AbsenceMessage = "No tags were found :(";
    private const string ExistenceMessage = "Found {ListCount} tags";
    private readonly ILogger<TagController> logger = logger;
    private readonly ITagService tagService = tagService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagWebApiModel>>> GetAllAsync()
    {
        var tagsDto = await this.tagService.GetAllAsync();

        if (tagsDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tagsWebApi = tagsDto.Adapt<IEnumerable<TagWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tagsWebApi.Count());
        return this.Ok(tagsWebApi);
    }

    [HttpGet]
    [Route("user/{userId:int}")]
    public async Task<ActionResult<IEnumerable<TagWebApiModel>>> GetTagsForUserAsync(int userId)
    {
        var tagsDto = await this.tagService.GetTagsForUserAsync(userId);

        if (tagsDto == null)
        {
            this.logger.LogWarning(AbsenceMessage);
            return this.NotFound();
        }

        var tagsWebApi = tagsDto.Adapt<IEnumerable<TagWebApiModel>>();

        this.logger.LogInformation(ExistenceMessage, tagsWebApi.Count());
        return this.Ok(tagsWebApi);
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TagWebApiModel>> GetByIdAsync(int id)
    {
        var tagsDto = await this.tagService.GetByIdAsync(id);

        if (tagsDto == null)
        {
            this.logger.LogWarning("No tags with id:{ID} were found :(", id);
            return this.NotFound();
        }

        var tagsWebApi = tagsDto.Adapt<TagWebApiModel>();

        this.logger.LogInformation("An instance of tag with id:{Id} was found", tagsWebApi.Id);
        return this.Ok(tagsWebApi);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTagAsync(TagWebApiModel model)
    {
        try
        {
            var tagDto = model.Adapt<TagDto>();
            var listRespose = await this.tagService.AddAsync(tagDto);

            this.logger.LogDebug("Successfully appended new tag with an id:{Id}", listRespose.Id);
            return this.Created("/api/todolist", listRespose);
        }
        catch (Exception ex)
        {
            return ExceptionHandler.HandleException(ex, this.logger);
        }
    }

    [HttpPut]
    [Route("{id:int}")]
    public async Task<IActionResult> UpdateTagAsync(int id, TagWebApiModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest();
        }

        try
        {
            var tagDto = model.Adapt<TagDto>();
            await this.tagService.UpdateAsync(tagDto);

            this.logger.LogDebug("Task with an id:{Id} was updated", tagDto.Id);
            return this.NoContent();
        }
        catch (Exception ex)
        {
            return ExceptionHandler.HandleException(ex, this.logger);
        }
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<ActionResult> DeleteTagAsync(int id)
    {
        await this.tagService.DeleteAsync(id);
        return this.NoContent();
    }
}
