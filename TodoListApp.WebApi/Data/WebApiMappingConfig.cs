using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.WebApiModels;

namespace TodoListApp.WebApi.Data;

public class WebApiMappingConfig
{
    public WebApiMappingConfig()
    {
        // Entity <--> DTO
        TypeAdapterConfig<User, UserDto>.NewConfig()
            .Map(dest => dest.SharedListsIds, src => src.SharedLists!.Select(sl => sl.Id).ToList())
            .Map(dest => dest.AssignedTasksIds, src => src.AssignedTasks!.Select(at => at.Id).ToList())
            .Map(dest => dest.CommentsIds, src => src.Comments!.Select(c => c.Id).ToList());

        TypeAdapterConfig<UserDto, User>.NewConfig()
            .Ignore(dest => dest.SharedLists!)
            .Ignore(dest => dest.AssignedTasks!)
            .Ignore(dest => dest.Comments!);

        TypeAdapterConfig<TodoList, TodoListDto>.NewConfig()
            .Map(dest => dest.TasksIds, src => src.Tasks!.Select(t => t.Id).ToList())
            .Map(dest => dest.SharedUsersIds, src => src.SharedUsers!.Select(u => u.Id).ToList());

        TypeAdapterConfig<TodoListDto, TodoList>.NewConfig()
            .Ignore(dest => dest.Tasks!)
            .Ignore(dest => dest.SharedUsers!)
            .Ignore(dest => dest.Owner);

        TypeAdapterConfig<TaskItem, TaskItemDto>.NewConfig()
            .Map(dest => dest.TagsIds, src => src.Tags!.Select(t => t.Id).ToList())
            .Map(dest => dest.CommentsIds, src => src.Comments!.Select(c => c.Id).ToList());

        TypeAdapterConfig<TaskItemDto, TaskItem>.NewConfig()
            .Ignore(dest => dest.Tags!)
            .Ignore(dest => dest.Comments!)
            .Ignore(dest => dest.TodoList)
            .Ignore(dest => dest.AssignedUser!);

        TypeAdapterConfig<Comment, CommentDto>.NewConfig();
        TypeAdapterConfig<CommentDto, Comment>.NewConfig()
            .Ignore(dest => dest.TaskItem)
            .Ignore(dest => dest.User);

        TypeAdapterConfig<Tag, TagDto>.NewConfig()
            .Map(dest => dest.RelatedTasksIds, src => src.RelatedTasks!.Select(rt => rt.Id).ToList());

        TypeAdapterConfig<TagDto, Tag>.NewConfig()
            .Ignore(dest => dest.RelatedTasks!);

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
