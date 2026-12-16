using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Data.Converters;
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
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        WorkMinutesInput.TextConverter = MinutesTextConverter.Instance;
        BreakMinutesInput.TextConverter = MinutesTextConverter.Instance;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _timer.Tick += OnTimerTick;

        _remaining = WorkDuration;
        UpdateDisplay();
    }

    private TimeSpan WorkDuration => TimeSpan.FromSeconds(ReadSeconds(WorkMinutesInput, 25));

    private TimeSpan BreakDuration => TimeSpan.FromSeconds(ReadSeconds(BreakMinutesInput, 5));

    // The timer shows whole seconds, so a length is counted in whole seconds.
    private static int ReadSeconds(NumericUpDown input, decimal fallbackMinutes)
    {
        var value = input.Value;
        var minutes = value is null || value < input.Minimum ? fallbackMinutes : value.Value;
        return (int)Math.Round(minutes * 60, MidpointRounding.AwayFromZero);
    }

    // Snaps minutes to a multiple of 3 seconds (0.05 min). These are exactly the whole-second
    // lengths that can be written as minutes with at most two decimals, so the field always
    // shows precisely what the timer counts (25,5 = 25:30, 25,55 = 25:33).
    private static decimal SnapMinutes(decimal minutes)
    {
        var seconds = Math.Round(minutes * 60 / 3, MidpointRounding.AwayFromZero) * 3;
        return seconds / 60;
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
        if (sender is NumericUpDown input)
        {
            // An emptied field goes back to its previous length instead of silently using a default.
            // Typed text is already snapped by the converter; this also covers any other source.
            // Either correction raises this handler again, which then updates the timer.
            var corrected = e.NewValue is null ? e.OldValue : SnapMinutes(e.NewValue.Value);
            if (corrected != e.NewValue && corrected is not null)
            {
                input.Value = corrected;
                return;
            }
        }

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
            _history.Add($"{DateTime.Now:HH:mm:ss} — Cykl #{_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();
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

    // Shows minutes Polish style ("25,5") and reads them with a comma or a dot.
    // Handles both directions by the type it gets, so it works whichever way the control calls it.
    private sealed class MinutesTextConverter : IValueConverter
    {
        public static readonly MinutesTextConverter Instance = new();

        private static readonly NumberFormatInfo Format = new()
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = "",
            NegativeSign = "-",
        };

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            Transform(value);

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            Transform(value);

        private static object? Transform(object? value) => value switch
        {
            decimal minutes => minutes.ToString("0.##", Format),
            string text => Parse(text),
            _ => null,
        };

        private static decimal? Parse(string text)
        {
            text = text.Trim().Replace('.', ',');
            if (text.Length == 0)
            {
                return null;
            }

            // Throwing makes the control restore the previous value, as it does for any bad input.
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, Format, out var minutes))
            {
                throw new FormatException($"'{text}' is not a number of minutes.");
            }

            return SnapMinutes(minutes);
        }
    }
}
