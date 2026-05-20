using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services;

public class WebAppMappingConfig
{
    public WebAppMappingConfig()
    {
        // DTO <-> WebApiModel
        TypeAdapterConfig<UserDto, UserWebApiModel>.NewConfig();
        TypeAdapterConfig<UserWebApiModel, UserDto>.NewConfig();

        TypeAdapterConfig<TodoListDto, TodoListWebApiModel>.NewConfig();
        TypeAdapterConfig<TodoListWebApiModel, TodoListDto>.NewConfig();

        TypeAdapterConfig<TaskItemDto, TaskItemWebApiModel>.NewConfig();
        TypeAdapterConfig<TaskItemWebApiModel, TaskItemDto>.NewConfig();

        TypeAdapterConfig<CommentDto, CommentWebApiModel>.NewConfig();
        TypeAdapterConfig<CommentWebApiModel, CommentDto>.NewConfig();

        TypeAdapterConfig<TagDto, TagWebApiModel>.NewConfig();
        TypeAdapterConfig<TagWebApiModel, TagDto>.NewConfig();
    }
}
