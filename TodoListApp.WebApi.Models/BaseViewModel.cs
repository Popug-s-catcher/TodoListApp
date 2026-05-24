namespace TodoListApp.WebApp.ViewModels;

public abstract class BaseViewModel
{
    protected BaseViewModel()
    {
        this.Id = 0;
    }

    protected BaseViewModel(int id)
    {
        this.Id = id;
    }

    public int Id { get; set; }

    public int CurrentUserId { get; set; }
}
