using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.ViewModels;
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

        TypeAdapterConfig<FilterTaskDto, FilterTaskWebApiModel>.NewConfig();
        TypeAdapterConfig<FilterTaskWebApiModel, FilterTaskDto>.NewConfig();

        TypeAdapterConfig<SearchDto, SearchWebApiModel>.NewConfig();
        TypeAdapterConfig<SearchWebApiModel, SearchDto>.NewConfig();

        // DTO <-> ViewModel
        TypeAdapterConfig<TagDto, TagViewModel>.NewConfig()
            .Ignore(dest => dest.Id)
            .Map(dest => dest.Name, src => src.Name);
        TypeAdapterConfig<TagViewModel, TagDto>.NewConfig()
            .Ignore(dest => dest.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Ignore(dest => dest.RelatedTasksIds!);

        TypeAdapterConfig<TaskItemDto, TaskItemDetailedViewModel>.NewConfig()
            .Ignore(dest => dest.Tags!)
            .Ignore(dest => dest.Comments!)
            .Map(dest => dest.TodoListId, src => src.TodoListId)
            .Map(dest => dest.TodoListTitle, src => src.TodoListTitle)
            .Map(dest => dest.TodoListOwnerId, src => src.TodoListOwnerId)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.DueDate, src => src.DueDate)
            .Map(dest => dest.AssignedUserId, src => src.AssignedUserId)
            .Map(dest => dest.AssignedUser, src => src.AssignedUser)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt);
        TypeAdapterConfig<TaskItemDetailedViewModel, TaskItemDto>.NewConfig()
            .Ignore(dest => dest.Tags!)
            .Ignore(dest => dest.Comments!)
            .Map(dest => dest.TodoListId, src => src.TodoListId)
            .Map(dest => dest.TodoListTitle, src => src.TodoListTitle)
            .Map(dest => dest.TodoListOwnerId, src => src.TodoListOwnerId)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.DueDate, src => src.DueDate)
            .Map(dest => dest.AssignedUserId, src => src.AssignedUserId)
            .Map(dest => dest.AssignedUser, src => src.AssignedUser)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt);

        TypeAdapterConfig<TaskItemDto, TaskItemViewModel>.NewConfig()
            .Map(dest => dest.TodoListId, src => src.TodoListId)
            .Map(dest => dest.TodoListTitle, src => src.TodoListTitle)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.DueDate, src => src.DueDate)
            .Map(dest => dest.AssignedUserId, src => src.AssignedUserId);
        TypeAdapterConfig<TaskItemViewModel, TaskItemDto>.NewConfig()
            .Ignore(dest => dest.Description!)
            .Ignore(dest => dest.CreatedAt!)
            .Ignore(dest => dest.UpdatedAt!)
            .Ignore(dest => dest.Tags!)
            .Ignore(dest => dest.Comments!)
            .Map(dest => dest.TodoListId, src => src.TodoListId)
            .Map(dest => dest.TodoListTitle, src => src.TodoListTitle)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.DueDate, src => src.DueDate)
            .Map(dest => dest.AssignedUserId, src => src.AssignedUserId);

        TypeAdapterConfig<TodoListDto, TodoListDetailedViewModel>.NewConfig()
            .Ignore(dest => dest.Tasks!)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.OwnerId, src => src.OwnerId);
        TypeAdapterConfig<TodoListDetailedViewModel, TodoListDto>.NewConfig()
            .Ignore(dest => dest.Tasks!)
            .Ignore(dest => dest.SharedUsersIds!)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.OwnerId, src => src.OwnerId);

        TypeAdapterConfig<TodoListDto, TodoListViewModel>.NewConfig()
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.OwnerId, src => src.OwnerId);
        TypeAdapterConfig<TodoListViewModel, TodoListDto>.NewConfig()
            .Ignore(dest => dest.Tasks!)
            .Ignore(dest => dest.SharedUsersIds!)
            .Map(dest => dest.Title, src => src.Title)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.OwnerId, src => src.OwnerId);

        TypeAdapterConfig<UserDto, UserViewModel>.NewConfig()
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Surname, src => src.Surname)
            .Map(dest => dest.Login, src => src.Login)
            .Map(dest => dest.SharedListsIds, src => src.SharedListsIds)
            .Map(dest => dest.AssignedTasksIds, src => src.AssignedTasksIds)
            .Map(dest => dest.CommentsIds, src => src.CommentsIds);
        TypeAdapterConfig<UserViewModel, UserDto>.NewConfig()
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Surname, src => src.Surname)
            .Map(dest => dest.Login, src => src.Login)
            .Map(dest => dest.SharedListsIds, src => src.SharedListsIds)
            .Map(dest => dest.AssignedTasksIds, src => src.AssignedTasksIds)
            .Map(dest => dest.CommentsIds, src => src.CommentsIds);

        TypeAdapterConfig<CommentDto, CommentViewModel>.NewConfig()
            .Ignore(dest => dest.UserName!)
            .Map(dest => dest.TaskItemId, src => src.TaskItemId)
            .Map(dest => dest.Content, src => src.Content)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt);
        TypeAdapterConfig<CommentViewModel, CommentDto>.NewConfig()
            .Ignore(dest => dest.UserId)
            .Map(dest => dest.TaskItemId, src => src.TaskItemId)
            .Map(dest => dest.Content, src => src.Content)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt);
    }
}
