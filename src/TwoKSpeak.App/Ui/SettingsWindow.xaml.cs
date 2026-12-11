using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using TwoKSpeak.App.Audio;
using TwoKSpeak.App.Diagnostics;
using TwoKSpeak.App.Input;
using TwoKSpeak.App.Settings;
using TwoKSpeak.App.Setup;
using TwoKSpeak.Engine;
using TwoKSpeak.Engine.Setup;

namespace TwoKSpeak.App.Ui;

/// <summary>Every control writes straight to the settings store; there is no Save button.</summary>
public partial class SettingsWindow : Window
{
    private static readonly int[] PauseChoicesMs = [300, 500, 750, 1000, 1500];
    private static readonly int[] IdleChoicesMinutes = [1, 5, 10, 30, 60, 0];
    private static readonly int[] SilenceChoicesSeconds = [2, 3, 5, 8];

    private readonly SettingsStore _settings;
    private readonly HistoryStore _history;
    private readonly KeyboardHook _hook;
    private readonly SetupCoordinator _setup;
    private bool _loading;
    /// <summary>Which shortcut a capture in progress is for; null when none is.</summary>
    private Shortcut? _capturing;

    private enum Shortcut { Hold, HandsFree }

    public SettingsWindow(SettingsStore settings, HistoryStore history, KeyboardHook hook, SetupCoordinator setup)
    {
        _settings = settings;
        _history = history;
        _hook = hook;
        _setup = setup;
        InitializeComponent();
        SourceInitialized += (_, _) => Dwm.Apply(this, roundCorners: false);
        var version = typeof(SettingsWindow).Assembly.GetName().Version;
        VersionText.Text = $"2KSpeak {version?.ToString(3)}";

        HotkeyButton.Click += (_, _) => BeginHotkeyCapture(Shortcut.Hold);
        HandsFreeButton.Click += (_, _) => BeginHotkeyCapture(Shortcut.HandsFree);
        HandsFreeSilenceBox.SelectionChanged += (_, _) => Apply(HandsFreeSilenceBox, (s, seconds) => s with { HandsFreeSilenceSeconds = (int)seconds! });
        _hook.CaptureCompleted += outcome => Dispatcher.BeginInvoke(() => EndHotkeyCapture(outcome));
        PauseBox.SelectionChanged += (_, _) => Apply(PauseBox, (s, ms) => s with { PauseMs = (int)ms! });
        TypeSpeakingOption.Checked += (_, _) => Apply(s => s with { TypeWhen = TypeWhen.Speaking });
        TypeReleasedOption.Checked += (_, _) => Apply(s => s with { TypeWhen = TypeWhen.Released });
        CleanupBox.SelectionChanged += (_, _) => Apply(CleanupBox, (s, cleanup) => s with { Cleanup = (Cleanup)cleanup! });
        CleanupGpuOption.Checked += (_, _) => Apply(s => s with { CleanupDevice = RecognitionDevice.Gpu });
        CleanupCpuOption.Checked += (_, _) => Apply(s => s with { CleanupDevice = RecognitionDevice.Cpu });
        MicrophoneBox.SelectionChanged += (_, _) => Apply(MicrophoneBox, (s, name) => s with { Microphone = (string?)name });
        GpuOption.Checked += (_, _) => Apply(s => s with { Device = RecognitionDevice.Gpu });
        CpuOption.Checked += (_, _) => Apply(s => s with { Device = RecognitionDevice.Cpu });
        IdleBox.SelectionChanged += (_, _) => Apply(IdleBox, (s, minutes) => s with { IdleUnloadMinutes = (int)minutes! });
        RamToggle.Click += (_, _) => Apply(s => s with { KeepModelInRam = RamToggle.IsChecked == true });
        SaveHistoryToggle.Click += (_, _) => Apply(s => s with { SaveHistory = SaveHistoryToggle.IsChecked == true });
        ClearHistoryButton.Click += (_, _) => _history.Clear();
        AutostartToggle.Click += (_, _) => SetAutostart(AutostartToggle.IsChecked == true);
        LogsButton.Click += (_, _) => Process.Start(new ProcessStartInfo(AppPaths.Logs) { UseShellExecute = true });

        _settings.Changed += (_, _) => Dispatcher.BeginInvoke(Load);
        _setup.Installed += _ => Dispatcher.BeginInvoke(Load);
        _history.Changed += () => Dispatcher.BeginInvoke(() => ClearHistoryButton.IsEnabled = _history.Entries.Count > 0);
        Load();
    }

    /// <summary>Brings the window up; it is hidden rather than closed so it keeps its state.</summary>
    public void ShowAndActivate()
    {
        Load();
        Show();
        if (WindowState == WindowState.Minimized)
        {
            WindowState = WindowState.Normal;
        }
        Activate();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }

    private void Load()
    {
        _loading = true;
        var s = _settings.Current;
        if (_capturing is null)
        {
            HotkeyButton.Content = Hotkey.Format(s.Hotkey);
            HandsFreeButton.Content = s.HandsFreeHotkey == Modifiers.None ? "Off" : Hotkey.Format(s.HandsFreeHotkey);
        }
        Fill(HandsFreeSilenceBox, SilenceChoicesSeconds.Append(s.HandsFreeSilenceSeconds).Distinct().Order()
            .Select(sec => ((object?)sec, $"{sec} s")), s.HandsFreeSilenceSeconds);
        HandsFreeSilenceBox.IsEnabled = s.HandsFreeHotkey != Modifiers.None;
        Fill(PauseBox, PauseChoicesMs.Append(s.PauseMs).Distinct().Order().Select(ms => ((object?)ms, $"{ms} ms")), s.PauseMs);
        TypeSpeakingOption.IsChecked = s.TypeWhen == TypeWhen.Speaking;
        TypeReleasedOption.IsChecked = s.TypeWhen == TypeWhen.Released;
        Fill(CleanupBox, Enum.GetValues<Cleanup>().Select(c => ((object?)c, CleanupLabel(c))), s.Cleanup);
        CleanupGpuOption.IsChecked = s.CleanupDevice == RecognitionDevice.Gpu;
        CleanupCpuOption.IsChecked = s.CleanupDevice == RecognitionDevice.Cpu;
        CleanupDevicePanel.IsEnabled = s.Cleanup is Cleanup.SmallModel or Cleanup.LargeModel;
        var microphones = Microphone.DeviceNames();
        var choices = new List<(object?, string)> { (null, "Default") };
        choices.AddRange(microphones.Select(name => ((object?)name, name)));
        if (s.Microphone is { } saved && !microphones.Contains(saved))
        {
            choices.Add((saved, $"{saved} (not connected)"));
        }
        Fill(MicrophoneBox, choices, s.Microphone);
        GpuOption.IsChecked = s.Device == RecognitionDevice.Gpu;
        CpuOption.IsChecked = s.Device == RecognitionDevice.Cpu;
        Fill(IdleBox, IdleChoicesMinutes.Append(s.IdleUnloadMinutes).Distinct()
            .Select(m => ((object?)m, m == 0 ? "Never" : $"{m} min")), s.IdleUnloadMinutes);
        IdleBox.IsEnabled = s.Device == RecognitionDevice.Gpu;
        RamToggle.IsChecked = s.KeepModelInRam;
        SaveHistoryToggle.IsChecked = s.SaveHistory;
        ClearHistoryButton.IsEnabled = _history.Entries.Count > 0;
        // The Run key is the truth: a dev build or another tool may have changed it behind the setting's back.
        AutostartToggle.IsChecked = Autostart.IsRegistered();
        _loading = false;
    }

    /// <summary>Models not downloaded yet say so; choosing one queues its download.</summary>
    private string CleanupLabel(Cleanup cleanup)
    {
        var (label, needs) = cleanup switch
        {
            Cleanup.Off => ("Off", []),
            Cleanup.Filter => ("Filler sounds only", []),
            Cleanup.SmallModel => ("Qwen3.5 0.8B", new[] { ComponentId.Cleanup, ComponentId.CleanupSmall }),
            _ => ("Qwen3.5 2B", new[] { ComponentId.Cleanup }),
        };
        return needs.All(_setup.IsReady) ? label : $"{label} (not downloaded)";
    }

    private static void Fill(ComboBox box, IEnumerable<(object? Value, string Label)> choices, object? selected)
    {
        box.Items.Clear();
        foreach (var (value, label) in choices)
        {
            var item = new ComboBoxItem { Content = label, Tag = value };
            box.Items.Add(item);
            if (Equals(value, selected))
            {
                box.SelectedItem = item;
            }
        }
    }

    private void Apply(Func<AppSettings, AppSettings> change)
    {
        if (!_loading)
        {
            _settings.Update(change);
        }
    }

    private void Apply(ComboBox box, Func<AppSettings, object?, AppSettings> change)
    {
        if (box.SelectedItem is ComboBoxItem item)
        {
            Apply(s => change(s, item.Tag));
        }
    }

    private void SetAutostart(bool enabled)
    {
        try
        {
            Autostart.Apply(enabled, Environment.ProcessPath!);
            _settings.Update(s => s with { StartWithWindows = enabled });
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
            Log.Write($"autostart not changed: {ex.Message}");
            AutostartToggle.IsChecked = Autostart.IsRegistered();
        }
    }

    /// <summary>
    /// Hotkey recording happens in the keyboard hook, which hides the keys from Windows meanwhile, so trying a
    /// combination like Win+Alt doesn't also trigger whatever Windows maps to it.
    /// </summary>
    private void BeginHotkeyCapture(Shortcut shortcut)
    {
        if (_capturing is not null)
        {
            return;
        }
        _capturing = shortcut;
        (shortcut == Shortcut.Hold ? HotkeyButton : HandsFreeButton).Content = "Press keys";
        ShowHint(shortcut, "Hold 2 or 3 of Ctrl, Win, Alt, Shift. Esc cancels.");
        _hook.BeginCapture();
    }

    private void EndHotkeyCapture(CaptureOutcome outcome)
    {
        if (_capturing is not { } shortcut)
        {
            return;
        }
        _capturing = null;
        ShowHint(shortcut, null);
        if (outcome.Chord is { } chord)
        {
            var other = shortcut == Shortcut.Hold ? _settings.Current.HandsFreeHotkey : _settings.Current.Hotkey;
            if ((Hotkey.Problem(chord) ?? (chord == other ? "Already used by the other shortcut" : null)) is { } problem)
            {
                ShowHint(shortcut, problem);
            }
            else if (shortcut == Shortcut.Hold)
            {
                _settings.Update(s => s with { Hotkey = chord });
            }
            else
            {
                _settings.Update(s => s with { HandsFreeHotkey = chord });
            }
        }
        Load();
    }

    private void ShowHint(Shortcut shortcut, string? text)
    {
        var hint = shortcut == Shortcut.Hold ? HotkeyHint : HandsFreeHint;
        hint.Text = text ?? "";
        hint.Visibility = text is null ? Visibility.Collapsed : Visibility.Visible;
    }
}
