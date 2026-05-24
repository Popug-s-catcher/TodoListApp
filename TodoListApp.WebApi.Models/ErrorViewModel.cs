namespace TodoListApp.WebApp.ViewModels;

public class ErrorViewModel : BaseViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
}
