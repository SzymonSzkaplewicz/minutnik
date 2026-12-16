using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private bool _isRunning;
    private bool _isBreak;
    private bool _phaseStarted;
    private int _completedCycles;
    private TimeSpan _remaining;
    private DateTime _phaseEnd;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _timer.Tick += OnTimerTick;

        _remaining = WorkDuration;
        UpdateDisplay();
    }

    private TimeSpan WorkDuration => TimeSpan.FromMinutes(ReadMinutes(WorkMinutesInput, 25));

    private TimeSpan BreakDuration => TimeSpan.FromMinutes(ReadMinutes(BreakMinutesInput, 5));

    private static int ReadMinutes(NumericUpDown input, int fallback)
    {
        var value = input.Value;
        return value is null || value < 1 ? fallback : (int)value.Value;
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            Pause();
        }
        else
        {
            Start();
        }
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isBreak = false;
        _phaseStarted = false;
        _completedCycles = 0;
        _remaining = WorkDuration;
        UpdateDisplay();
    }

    private void OnDurationChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        // The new length applies right away only to a phase that has not started yet;
        // a running or paused phase keeps its time and the change applies from the next one.
        if (_timer is null || _phaseStarted)
        {
            return;
        }

        _remaining = _isBreak ? BreakDuration : WorkDuration;
        UpdateDisplay();
    }

    private void Start()
    {
        _phaseEnd = DateTime.UtcNow + _remaining;
        _phaseStarted = true;
        _isRunning = true;
        _timer.Start();
        UpdateDisplay();
    }

    private void Pause()
    {
        _timer.Stop();
        _remaining = _phaseEnd - DateTime.UtcNow;
        if (_remaining < TimeSpan.Zero)
        {
            _remaining = TimeSpan.Zero;
        }

        _isRunning = false;
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _remaining = _phaseEnd - DateTime.UtcNow;
        if (_remaining > TimeSpan.Zero)
        {
            UpdateDisplay();
            return;
        }

        if (!_isBreak)
        {
            // Work finished: the break starts on its own.
            _isBreak = true;
            _remaining = BreakDuration;
            _phaseEnd = DateTime.UtcNow + _remaining;
        }
        else
        {
            // Break finished: one full cycle done, wait for Start before the next work phase.
            _timer.Stop();
            _isRunning = false;
            _isBreak = false;
            _phaseStarted = false;
            _completedCycles++;
            _remaining = WorkDuration;
        }

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        var totalSeconds = (int)Math.Ceiling(Math.Max(0, _remaining.TotalSeconds));
        TimeText.Text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        CyclesText.Text = _completedCycles.ToString();
        PhaseText.Text = _isBreak ? "Przerwa" : "Praca";
        StartPauseButton.Content = _isRunning ? "Pauza" : "Start";
    }
}
