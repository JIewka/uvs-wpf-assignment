using System.Collections.ObjectModel;
using System.IO;
using UVS_WPF_Assignment.Commands;
using UVS_WPF_Assignment.Infrastructure;
using UVS_WPF_Assignment.Models;
using UVS_WPF_Assignment.Repositories;
using UVS_WPF_Assignment.Services;

namespace UVS_WPF_Assignment.ViewModels;

public sealed class MainViewModel : ValidatableObservableObject
{
    private const int MaxVisibleItems = 20;
    private const string AllowedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    private readonly ThreadCountValidator _threadCountValidator;
    private readonly IGeneratedDataRepository _repository;
    private readonly IUiDispatcher _uiDispatcher;
    private readonly RecentItemsStore _recentItemsStore;
    private readonly List<Task> _workerTasks = [];
    private CancellationTokenSource? _cancellationTokenSource;
    private string _statusText = "Ready to start";
    private string _visibleItemsText = "0 / 20";
    private string _threadCountInput = "2";
    private int _validatedThreadCount = 2;
    private bool _isRunning;
    private bool _isShuttingDown;

    public MainViewModel()
        : this(
            new ThreadCountValidator(),
            new GeneratedDataRepository(Path.Combine(PathResolver.GetSolutionRoot(), "generated-data.db")),
            new WpfUiDispatcher(App.Current.Dispatcher),
            Path.Combine(PathResolver.GetSolutionRoot(), "generated-data.db"))
    {
    }

    public MainViewModel(
        ThreadCountValidator threadCountValidator,
        IGeneratedDataRepository repository,
        IUiDispatcher uiDispatcher,
        string databasePath)
    {
        _threadCountValidator = threadCountValidator;
        _repository = repository;
        _uiDispatcher = uiDispatcher;
        _recentItemsStore = new RecentItemsStore(MaxVisibleItems);

        DatabasePath = databasePath;
        ThreadOptions = new ObservableCollection<int>(Enumerable.Range(2, 14));
        RecentItems = new ObservableCollection<GeneratedDataItem>();

        StartCommand = new RelayCommand(Start, () => CanStart);
        StopCommand = new AsyncRelayCommand(StopAsync, () => CanStop);

        ValidateThreadCount();
    }

    public ObservableCollection<int> ThreadOptions { get; }

    public ObservableCollection<GeneratedDataItem> RecentItems { get; }

    public RelayCommand StartCommand { get; }

    public AsyncRelayCommand StopCommand { get; }

    public string DatabasePath { get; }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string VisibleItemsText
    {
        get => _visibleItemsText;
        private set => SetProperty(ref _visibleItemsText, value);
    }

    public string ThreadCountInput
    {
        get => _threadCountInput;
        set
        {
            if (SetProperty(ref _threadCountInput, value))
            {
                ValidateThreadCount();
            }
        }
    }

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (SetProperty(ref _isRunning, value))
            {
                OnPropertyChanged(nameof(CanStart));
                OnPropertyChanged(nameof(CanStop));
                StartCommand.RaiseCanExecuteChanged();
                StopCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsShuttingDown
    {
        get => _isShuttingDown;
        private set => SetProperty(ref _isShuttingDown, value);
    }

    public bool CanStart => !IsRunning && !HasErrors;

    public bool CanStop => IsRunning;

    public async Task InitializeAsync()
    {
        try
        {
            await _repository.InitializeAsync();
            StatusText = "Ready to start";
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Failed to initialize the database.{Environment.NewLine}{exception.Message}",
                exception);
        }
    }

    public async Task ShutdownAsync()
    {
        IsShuttingDown = true;

        try
        {
            await StopAsync();
        }
        finally
        {
            IsShuttingDown = false;
        }
    }

    private void Start()
    {
        ValidateThreadCount();

        if (!CanStart)
        {
            return;
        }

        _recentItemsStore.Clear();
        SyncRecentItems();

        _cancellationTokenSource = new CancellationTokenSource();
        _workerTasks.Clear();
        IsRunning = true;
        StatusText = $"Running {_validatedThreadCount} threads";

        for (var threadId = 1; threadId <= _validatedThreadCount; threadId++)
        {
            var workerId = threadId;
            var workerTask = Task.Factory.StartNew(
                    () => RunWorkerAsync(workerId, _cancellationTokenSource.Token),
                    _cancellationTokenSource.Token,
                    TaskCreationOptions.LongRunning,
                    TaskScheduler.Default)
                .Unwrap();

            _workerTasks.Add(workerTask);
        }
    }

    private async Task StopAsync()
    {
        if (!IsRunning || _cancellationTokenSource is null)
        {
            return;
        }

        StatusText = "Stopping...";
        _cancellationTokenSource.Cancel();

        try
        {
            await Task.WhenAll(_workerTasks);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
            _workerTasks.Clear();
            IsRunning = false;
            StatusText = "Stopped";
        }
    }

    private async Task RunWorkerAsync(int threadId, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var delay = Random.Shared.Next(500, 2001);
            await Task.Delay(delay, cancellationToken);

            var generatedText = GenerateRandomString(Random.Shared.Next(5, 11));
            var generatedAt = DateTime.Now;

            await _repository.SaveAsync(threadId, generatedAt, generatedText, cancellationToken);

            await _uiDispatcher.InvokeAsync(() =>
            {
                _recentItemsStore.Add(new GeneratedDataItem
                {
                    ThreadId = threadId,
                    Data = generatedText
                });

                SyncRecentItems();
            });
        }
    }

    private void ValidateThreadCount()
    {
        var validationResult = _threadCountValidator.Validate(ThreadCountInput);

        if (validationResult.IsValid)
        {
            _validatedThreadCount = validationResult.Value!.Value;
            ClearErrors(nameof(ThreadCountInput));
        }
        else
        {
            SetErrors(nameof(ThreadCountInput), [validationResult.ErrorMessage!]);
        }

        OnPropertyChanged(nameof(CanStart));
        StartCommand.RaiseCanExecuteChanged();
    }

    private void SyncRecentItems()
    {
        RecentItems.Clear();

        foreach (var item in _recentItemsStore.Items)
        {
            RecentItems.Add(item);
        }

        VisibleItemsText = $"{RecentItems.Count} / {MaxVisibleItems}";
    }

    private static string GenerateRandomString(int length)
    {
        return new string(
            Enumerable.Range(0, length)
                .Select(_ => AllowedCharacters[Random.Shared.Next(AllowedCharacters.Length)])
                .ToArray());
    }
}
