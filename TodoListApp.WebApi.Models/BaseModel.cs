namespace TodoListApp.WebApi.Models;

public class BaseModel
{
    protected BaseModel()
    {
        this.Id = 0;
    }

    protected BaseModel(int id)
    {
        this.Id = id;
    }

    public int Id { get; set; }
}
