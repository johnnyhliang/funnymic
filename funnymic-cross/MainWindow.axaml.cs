using System;
using System.ComponentModel;
using System.Threading;
using Avalonia.Threading;
using FunnyMic.Cross.ViewModels;

namespace FunnyMic.Cross;

public partial class MainWindow : Avalonia.Controls.Window
{
    private readonly MainViewModel _viewModel;
    private Timer? _levelTimer;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        Closed += OnWindowClosed;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsActive))
        {
            if (_viewModel.IsActive)
                StartLevelUpdates();
            else
                StopLevelUpdates();
        }
    }

    private void StartLevelUpdates()
    {
        _levelTimer = new Timer(_ =>
        {
            Dispatcher.UIThread.Post(() => _viewModel.UpdateLevels());
        }, null, 0, 50);
    }

    private void StopLevelUpdates()
    {
        _levelTimer?.Dispose();
        _levelTimer = null;
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        StopLevelUpdates();
        _viewModel.Dispose();
    }
}
