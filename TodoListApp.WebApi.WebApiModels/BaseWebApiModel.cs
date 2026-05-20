namespace TodoListApp.WebApp.WebApiModels;

public class BaseWebApiModel
{
    protected BaseWebApiModel()
    {
        this.Id = 0;
    }

    protected BaseWebApiModel(int id)
    {
        this.Id = id;
    }

    public int Id { get; set; }
}
