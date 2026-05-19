namespace TodoListApp.WebApi.Dto;

public class Base
{
    protected Base()
    {
        this.Id = 0;
    }

    protected Base(int id)
    {
        this.Id = id;
    }

    public int Id { get; set; }
}
