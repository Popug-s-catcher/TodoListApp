namespace TodoListApp.WebApp.ViewModels;

public class BaseViewModel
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
}
