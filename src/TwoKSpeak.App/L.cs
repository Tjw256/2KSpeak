using System.Globalization;

namespace TwoKSpeak.App;

/// <summary>
/// Every user-visible string, in English and Czech. Czech when Windows' display language is Czech, English otherwise.
/// Czech speaks to the user informally (ty), and buttons are infinitives. XAML reads these with x:Static.
/// </summary>
public static class L
{
    public static bool Cs { get; } = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "cs";

    private static string T(string en, string cs) => Cs ? cs : en;

    /// <summary>Czech counts: 1 minuta, 2–4 minuty, 5+ minut.</summary>
    private static string Plural(int n, string one, string few, string many) => n == 1 ? one : n is >= 2 and <= 4 ? few : many;

    // Dictation
    public static string MicrophoneUnavailable => T("Microphone unavailable", "Mikrofon není dostupný");
    public static string MicrophoneStopped => T("Microphone stopped", "Mikrofon přestal nahrávat");
    public static string MicrophoneSilent => T("Microphone is silent", "Mikrofon nic nesnímá");
    public static string NoSpeech => T("No speech heard", "Žádná řeč nezachycena");
    public static string DictationFailed => T("Dictation failed", "Diktování selhalo");
    public static string CantType => T("Can't type into this window", "Do tohoto okna nejde psát");
    public static string HandsFree => T("Hands-free", "Handsfree");
    public static string SpeechDownloadStopped => T("Speech model download stopped", "Stahování modelu řeči se zastavilo");
    public static string SpeechDownloading(double percent) =>
        T($"Speech model still downloading · {percent:0}%", $"Model řeči se ještě stahuje · {percent:0} %");

    // Shortcuts
    public static string TooFewKeys => T("Use at least two modifier keys", "Použij aspoň dvě modifikační klávesy");
    public static string TooManyKeys => T("Use at most three modifier keys", "Použij nejvýš tři modifikační klávesy");
    public static string AltGr => T("Ctrl+Alt is AltGr on many keyboard layouts", "Ctrl+Alt je na mnoha klávesnicích AltGr");
    public static string PressKeys => T("Press keys", "Stiskni klávesy");
    public static string CaptureHint => T("Hold 2 or 3 of Ctrl, Win, Alt, Shift. Esc cancels.", "Podrž 2 nebo 3 z Ctrl, Win, Alt, Shift. Esc ruší.");
    public static string ShortcutTaken => T("Already used by the other shortcut", "Už ji používá druhá zkratka");

    // Settings
    public static string SettingsTitle => T("2KSpeak Settings", "Nastavení 2KSpeak");
    public static string Dictation => T("Dictation", "Diktování");
    public static string Shortcut => T("Hold to dictate", "Podržet a diktovat");
    public static string HandsFreeShortcut => T("Hands-free", "Handsfree");
    public static string StopsAfterSilence => T("Stops after silence", "Konec po tichu");
    public static string TypeText => T("Type text", "Psát text");
    public static string AsISpeak => T("As I speak", "Průběžně");
    public static string OnRelease => T("On release", "Po puštění");
    public static string PhrasePause => T("Phrase pause", "Pauza mezi frázemi");
    public static string Cleanup => T("Cleanup", "Čištění");
    public static string CleanupRunsOn => T("Cleanup runs on", "Čištění běží na");
    public static string Microphone => T("Microphone", "Mikrofon");
    public static string Default => T("Default", "Výchozí");
    public static string NotConnected(string name) => T($"{name} (not connected)", $"{name} (nepřipojený)");
    public static string Recognition => T("Recognition", "Rozpoznávání");
    public static string RunOn => T("Run on", "Běží na");
    public static string FreeVramAfter => T("Free VRAM after", "Uvolnit VRAM po");
    public static string Never => T("Never", "Nikdy");
    public static string KeepModelInRam => T("Keep model in RAM", "Držet model v RAM");
    public static string History => T("History", "Historie");
    public static string KeepHistory => T("Keep history after restart", "Pamatovat si historii po restartu");
    public static string LastTranscripts => T("Last 5 transcripts", "Posledních 5 přepisů");
    public static string Clear => T("Clear", "Smazat");
    public static string SystemCard => T("System", "Systém");
    public static string StartWithWindows => T("Start with Windows", "Spouštět s Windows");
    public static string Logs => T("Logs", "Logy");
    public static string Open => T("Open", "Otevřít");
    public static string Off => T("Off", "Vypnuto");
    public static string FillerOnly => T("Filler sounds only", "Jen vycpávková slova");
    public static string NotDownloaded(string label) => T($"{label} (not downloaded)", $"{label} (nestažený)");

    // Tray panel
    public static string Settings => T("Settings", "Nastavení");
    public static string Details => T("Details", "Podrobnosti");
    public static string Restart => T("Restart", "Restartovat");
    public static string HoldToDictate(string hotkey) => T($"Hold {hotkey} to dictate", $"Podrž {hotkey} a diktuj");
    public static string Listening => T("Listening", "Poslouchám");
    public static string SettingUp => T("Setting up", "Připravuje se");
    public static string Ready => T("Ready", "Připraveno");
    public static string Loading => T("Loading", "Načítá se");
    public static string ModelFailed => T("Model failed to load", "Model se nenačetl");
    public static string Idle => T("Idle", "V klidu");
    public static string CpuForNow => T("CPU for now", "zatím CPU");
    public static string GpuUnavailable => T("CPU, GPU unavailable", "CPU, GPU nedostupné");
    public static string DownloadStoppedOf(string title) => T($"Download stopped · {title}", $"Stahování se zastavilo · {title}");
    public static string WaitingForInternetOf(string title) => T($"Waiting for internet · {title}", $"Čeká se na internet · {title}");
    public static string DownloadingOf(string title, double percent) => T($"Downloading {title} · {percent:0}%", $"Stahuje se {title} · {percent:0} %");
    public static string UpdateReadyOf(string? version) => T($"Update ready · {version}", $"Aktualizace připravena · {version}");
    public static string Speech => T("Speech", "Řeč");
    public static string Filter => T("Filter", "Filtr");
    public static string Copied => T("Copied", "Zkopírováno");
    public static string CopyOf(string text) => T($"Copy: {text}", $"Kopírovat: {text}");
    public static string Now => T("now", "teď");

    // Setup
    public static string SetupTitle => T("2KSpeak Setup", "Instalace 2KSpeak");
    public static string SettingUpApp => T("Setting up 2KSpeak", "Příprava 2KSpeak");
    public static string AppReady => T("2KSpeak is ready", "2KSpeak je připravený");
    public static string SetupIntro => T(
        "2KSpeak types what you say. Speech recognition runs on this PC, so it needs a few one-time downloads. Your voice never leaves your computer.",
        "2KSpeak píše, co říkáš. Rozpoznávání řeči běží na tomhle počítači, takže potřebuje pár jednorázových stažení. Tvůj hlas počítač nikdy neopustí.");
    public static string TryAgain => T("Try again", "Zkusit znovu");
    public static string WaitingForInternet => T(
        "Waiting for an internet connection. The download continues by itself when you're back online.",
        "Čeká se na internet. Stahování samo pokračuje, až budeš zase online.");
    public static string AllDownloaded => T("Everything is downloaded.", "Všechno je stažené.");
    public static string StartingDownload => T("Starting the download…", "Spouští se stahování…");
    public static string TimeLeft(TimeSpan left) => left.TotalMinutes switch
    {
        < 1 => T("About a minute left.", "Zbývá asi minuta."),
        < 60 when (int)Math.Ceiling(left.TotalMinutes) is var m => T($"About {m} minutes left.", $"Zbývá asi {m} {Plural(m, "minuta", "minuty", "minut")}."),
        _ => T($"About {left.TotalHours:0.0} hours left.", $"Zbývá asi {left.TotalHours:0.0} h."),
    };
    public static string HowToDictate(string hotkey) => T(
        $"To dictate, click into any text field, hold {hotkey}, speak, and let go. Your words are typed where the cursor is.",
        $"Diktování: klikni do libovolného textového pole, podrž {hotkey}, mluv a pusť. Slova se napíšou tam, kde je kurzor.");
    public static string RestInBackground => T(
        " The rest finishes in the background; you can close this window.",
        " Zbytek se dokončí na pozadí, okno můžeš zavřít.");
    public static string CloseWhileDownloading => T(
        "You can close this window: the download continues in the background. 2KSpeak lives in the tray, next to the clock.",
        "Okno můžeš zavřít, stahování pokračuje na pozadí. 2KSpeak najdeš v oznamovací oblasti vedle hodin.");
    public static string Done => T("Done", "Hotovo");
    public static string Close => T("Close", "Zavřít");
    public static string StateReady => T("Ready", "Hotovo");
    public static string StateStopped => T("Stopped", "Zastaveno");
    public static string StateWaiting => T("Waiting", "Čeká");
    public static string StateChecking => T("Checking", "Kontrola");
    public static string StateVerifying => T("Verifying", "Ověřování");
    public static string StateUnpacking => T("Unpacking", "Rozbalování");
    public static string StateOffline => T("Offline", "Offline");
    public static string PurposeSpeech => T("Turns your voice into text. Needed to dictate.", "Převádí hlas na text. Bez něj diktovat nejde.");
    public static string PurposeCleanup => T("Removes “um”s and words you corrected yourself.", "Odstraňuje „ehm“ a slova, která sis sám opravil.");
    public static string PurposeCleanupSmall => T("A lighter cleanup model for slower computers.", "Lehčí model čištění pro pomalejší počítače.");
    public static string PurposeGpuTest => T(
        "Tests whether your graphics chip is faster than the processor, and uses it if so.",
        "Vyzkouší, jestli je grafický čip rychlejší než procesor, a když ano, použije ho.");
    public static string PurposeGpu => T("Makes dictation faster on your graphics card.", "Zrychlí diktování na grafické kartě.");
    public static string SetupFailed(string title) => T($"Something went wrong while setting up {title}.", $"Při přípravě části {title} se něco pokazilo.");

    /// <summary>The component names the user sees; the Engine's titles stay English for the log.</summary>
    public static string Title(Engine.Setup.ComponentId id) => id switch
    {
        Engine.Setup.ComponentId.Speech => T("Speech recognition", "Rozpoznávání řeči"),
        Engine.Setup.ComponentId.Cleanup => T("Text cleanup", "Čištění textu"),
        Engine.Setup.ComponentId.CleanupSmall => T("Small text cleanup", "Malé čištění textu"),
        _ => T("GPU mode", "Režim GPU"),
    };

    /// <summary>Why a download stopped, from the installer's problem and its details.</summary>
    public static string InstallError(Engine.Setup.InstallException ex, string title) => ex.Problem switch
    {
        Engine.Setup.InstallProblem.NoSpace => T(
            $"Not enough free space on {ex.Subject}. {title} needs {Size(ex.Needed)}, {Size(ex.Free)} is free.",
            $"Na disku {ex.Subject} není dost místa. {title} potřebuje {Size(ex.Needed)}, volných je {Size(ex.Free)}."),
        Engine.Setup.InstallProblem.Damaged => T($"{ex.Subject} arrived damaged twice.", $"{ex.Subject} dorazil dvakrát poškozený."),
        Engine.Setup.InstallProblem.Gone => T(
            $"{ex.Subject} is no longer available from its publisher ({ex.Status}).",
            $"{ex.Subject} už u vydavatele není k dispozici ({ex.Status})."),
        Engine.Setup.InstallProblem.DiskFull => T(
            $"The disk filled up while downloading {ex.Subject}. Free some space and try again.",
            $"Při stahování {ex.Subject} se zaplnil disk. Uvolni místo a zkus to znovu."),
        _ => T($"{ex.Subject} did not contain the expected files.", $"{ex.Subject} neobsahuje očekávané soubory."),
    };

    public static string Size(long bytes) => bytes < 1_000_000_000 ? $"{bytes / 1e6:0} MB" : $"{bytes / 1e9:0.0} GB";

    // Tray and notifications
    public static string Quit => T("Quit 2KSpeak", "Ukončit 2KSpeak");
    public static string TrayHint(string hold, string? handsFree) => handsFree is null
        ? T($"2KSpeak · hold {hold} to dictate", $"2KSpeak · podrž {hold} a diktuj")
        : T($"2KSpeak · hold {hold} to dictate, tap {handsFree} for hands-free", $"2KSpeak · podrž {hold} a diktuj, ťukni {handsFree} pro handsfree");
    public static string DownloadStopped => T("Download stopped", "Stahování se zastavilo");
    public static string OpenToRetry(string message) => T(
        $"{message} Open 2KSpeak from the tray to try again.",
        $"{message} Otevři 2KSpeak v oznamovací oblasti a zkus to znovu.");
    public static string UpdateReady => T("Update ready", "Aktualizace připravena");
    public static string UpdatesNextStart => T("2KSpeak updates the next time it starts.", "2KSpeak se aktualizuje při příštím spuštění.");
    public static string ReadyToDictate(string hotkey) => T(
        $"Hold {hotkey} and speak to type. The rest keeps downloading in the background.",
        $"Podrž {hotkey} a mluv, text se napíše sám. Zbytek se dál stahuje na pozadí.");
    public static string CleanupOn => T("Text cleanup is on", "Čištění textu je zapnuté");
    public static string CleanupOnDetail => T(
        "2KSpeak now removes “um”s and words you corrected yourself.",
        "2KSpeak teď odstraňuje „ehm“ a slova, která sis sám opravil.");
    public static string GpuOn => T("GPU mode is on", "Režim GPU je zapnutý");
    public static string GpuOnDetail => T(
        "Dictation now runs on your graphics card, which is much faster.",
        "Diktování teď běží na grafické kartě, je mnohem rychlejší.");
    public static string GpuWonDetail => T(
        "Your graphics chip is faster than the processor, so dictation now runs on it.",
        "Grafický čip je rychlejší než procesor, takže diktování teď běží na něm.");
}
