namespace TodoListApp.WebApi.Dto;

public class SearchDto
{
    public string? Title { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }
}
