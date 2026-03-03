using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FunnyMic.Cross.Audio;

namespace FunnyMic.Cross.ViewModels;

public class MainViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly AudioEngine _engine = new();
    private int _selectedInputIndex;
    private int _selectedOutputIndex;
    private bool _isActive;
    private double _gainDb;
    private double _pitchFactor = 1.0;
    private bool _effectsBypassed;
    private float _inputLevel;
    private float _outputLevel;
    private string _statusText = "Stopped";

    // Reverb
    private bool _reverbEnabled;
    private double _reverbMix = 0.3;
    private double _reverbDecay = 0.5;

    // Robot
    private bool _robotEnabled;
    private double _robotFrequency = 150;

    public MainViewModel()
    {
        InputDevices = _engine.GetInputDevices();
        OutputDevices = _engine.GetOutputDevices();

        ToggleCommand = new RelayCommand(Toggle);
        ToggleBypassCommand = new RelayCommand(ToggleBypass);

        PresetChipmunkCommand = new RelayCommand(ApplyChipmunk);
        PresetDeepVoiceCommand = new RelayCommand(ApplyDeepVoice);
        PresetRobotCommand = new RelayCommand(ApplyRobot);
        PresetResetCommand = new RelayCommand(ApplyReset);

        if (InputDevices.Count > 0) SelectedInputIndex = 0;
        if (OutputDevices.Count > 0) SelectedOutputIndex = 0;
    }

    public System.Collections.Generic.List<string> InputDevices { get; }
    public System.Collections.Generic.List<string> OutputDevices { get; }

    public int SelectedInputIndex
    {
        get => _selectedInputIndex;
        set { _selectedInputIndex = value; OnPropertyChanged(); }
    }

    public int SelectedOutputIndex
    {
        get => _selectedOutputIndex;
        set { _selectedOutputIndex = value; OnPropertyChanged(); }
    }

    public bool IsActive
    {
        get => _isActive;
        set { _isActive = value; OnPropertyChanged(); OnPropertyChanged(nameof(ToggleButtonText)); }
    }

    public string ToggleButtonText => IsActive ? "STOP" : "START";

    public double GainDb
    {
        get => _gainDb;
        set
        {
            _gainDb = value;
            _engine.GainDb = (float)value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(GainDisplayText));
        }
    }

    public string GainDisplayText => $"{_gainDb:+0.0;-0.0;0.0} dB";

    public double PitchFactor
    {
        get => _pitchFactor;
        set
        {
            _pitchFactor = value;
            _engine.PitchFactor = (float)value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PitchDisplayText));
        }
    }

    public string PitchDisplayText
    {
        get
        {
            double semitones = 12.0 * Math.Log2(_pitchFactor);
            return $"{semitones:+0.0;-0.0;0.0} st";
        }
    }

    // --- Reverb ---
    public bool ReverbEnabled
    {
        get => _reverbEnabled;
        set { _reverbEnabled = value; _engine.ReverbEnabled = value; OnPropertyChanged(); }
    }

    public double ReverbMix
    {
        get => _reverbMix;
        set
        {
            _reverbMix = value;
            _engine.ReverbMix = (float)value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ReverbMixDisplayText));
        }
    }

    public string ReverbMixDisplayText => $"{_reverbMix:0.00}";

    public double ReverbDecay
    {
        get => _reverbDecay;
        set
        {
            _reverbDecay = value;
            _engine.ReverbDecay = (float)value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ReverbDecayDisplayText));
        }
    }

    public string ReverbDecayDisplayText => $"{_reverbDecay:0.00}";

    // --- Robot ---
    public bool RobotEnabled
    {
        get => _robotEnabled;
        set { _robotEnabled = value; _engine.RobotEnabled = value; OnPropertyChanged(); }
    }

    public double RobotFrequency
    {
        get => _robotFrequency;
        set
        {
            _robotFrequency = value;
            _engine.RobotFrequency = (float)value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(RobotFrequencyDisplayText));
        }
    }

    public string RobotFrequencyDisplayText => $"{_robotFrequency:0} Hz";

    // --- Levels ---
    public float InputLevel
    {
        get => _inputLevel;
        set { _inputLevel = value; OnPropertyChanged(); }
    }

    public float OutputLevel
    {
        get => _outputLevel;
        set { _outputLevel = value; OnPropertyChanged(); }
    }

    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public bool EffectsBypassed
    {
        get => _effectsBypassed;
        set
        {
            _effectsBypassed = value;
            _engine.BypassEnabled = value;
            OnPropertyChanged();
            if (IsActive)
                StatusText = value ? "Bypass" : "Running";
        }
    }

    public ICommand ToggleCommand { get; }
    public ICommand ToggleBypassCommand { get; }
    public ICommand PresetChipmunkCommand { get; }
    public ICommand PresetDeepVoiceCommand { get; }
    public ICommand PresetRobotCommand { get; }
    public ICommand PresetResetCommand { get; }

    // --- Presets ---
    private void ApplyChipmunk()
    {
        ApplyReset();
        PitchFactor = 1.8;
    }

    private void ApplyDeepVoice()
    {
        ApplyReset();
        PitchFactor = 0.55;
    }

    private void ApplyRobot()
    {
        ApplyReset();
        RobotEnabled = true;
        RobotFrequency = 150;
        ReverbEnabled = true;
        ReverbMix = 0.2;
        ReverbDecay = 0.3;
    }

    private void ApplyReset()
    {
        GainDb = 0;
        PitchFactor = 1.0;
        ReverbEnabled = false;
        ReverbMix = 0.3;
        ReverbDecay = 0.5;
        RobotEnabled = false;
        RobotFrequency = 150;
    }

    private void Toggle()
    {
        if (IsActive)
        {
            _engine.Stop();
            IsActive = false;
            StatusText = "Stopped";
        }
        else
        {
            if (SelectedInputIndex < 0 || SelectedOutputIndex < 0)
            {
                StatusText = "Select input and output devices";
                return;
            }

            try
            {
                _engine.GainDb = (float)_gainDb;
                _engine.PitchFactor = (float)_pitchFactor;
                _engine.Start(SelectedInputIndex, SelectedOutputIndex);
                IsActive = true;
                StatusText = _effectsBypassed ? "Bypass" : "Running";
            }
            catch (Exception ex)
            {
                StatusText = $"Error: {ex.Message}";
            }
        }
    }

    private void ToggleBypass()
    {
        EffectsBypassed = !EffectsBypassed;
    }

    public void UpdateLevels()
    {
        InputLevel = _engine.InputLevel;
        OutputLevel = _engine.OutputLevel;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public void Dispose()
    {
        _engine.Dispose();
    }
}

public class RelayCommand : ICommand
{
    private readonly Action _execute;

    public RelayCommand(Action execute)
    {
        _execute = execute;
    }

#pragma warning disable CS0067
    public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute();
}
