namespace UVS_WPF_Assignment.Infrastructure;

public interface IUiDispatcher
{
    Task InvokeAsync(Action action);
}
