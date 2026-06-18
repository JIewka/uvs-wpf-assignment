using UVS_WPF_Assignment.Infrastructure;
using UVS_WPF_Assignment.Repositories;
using UVS_WPF_Assignment.Services;
using UVS_WPF_Assignment.ViewModels;

namespace UVS_WPF_Assignment.Tests.ViewModels;

public sealed class MainViewModelTests
{
    [Fact]
    public void ThreadCountInput_DisablesStart_WhenValueIsInvalid()
    {
        var viewModel = CreateViewModel();

        viewModel.ThreadCountInput = "20";

        Assert.True(viewModel.HasErrors);
        Assert.False(viewModel.CanStart);
        Assert.Contains("Thread count must be between 2 and 15.", viewModel.GetErrors(nameof(viewModel.ThreadCountInput)).Cast<string>());
    }

    [Fact]
    public void ThreadCountInput_EnablesStart_WhenValueBecomesValid()
    {
        var viewModel = CreateViewModel();
        viewModel.ThreadCountInput = "1";

        viewModel.ThreadCountInput = "8";

        Assert.False(viewModel.HasErrors);
        Assert.True(viewModel.CanStart);
    }

    private static MainViewModel CreateViewModel()
    {
        return new MainViewModel(
            new ThreadCountValidator(),
            new FakeGeneratedDataRepository(),
            new ImmediateUiDispatcher(),
            "C:\\temp\\generated-data.db");
    }

    private sealed class FakeGeneratedDataRepository : IGeneratedDataRepository
    {
        public Task InitializeAsync()
        {
            return Task.CompletedTask;
        }

        public Task SaveAsync(int threadId, DateTime timestamp, string data, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class ImmediateUiDispatcher : IUiDispatcher
    {
        public Task InvokeAsync(Action action)
        {
            action();
            return Task.CompletedTask;
        }
    }
}
