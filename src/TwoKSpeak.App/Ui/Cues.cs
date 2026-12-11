using System.Media;
using TwoKSpeak.App.Diagnostics;
using TwoKSpeak.App.Dictation;

namespace TwoKSpeak.App.Ui;

/// <summary>
/// Soft ticks for hands-free dictation, which may run while the user looks away or walks around: a higher one when
/// it starts listening on its own, a lower one when it stops. Synthesised once, so there is no sound file to ship.
/// </summary>
internal static class Cues
{
    private const int SampleRate = 44_100;

    private static readonly Lazy<SoundPlayer> Started = new(() => Tick(1320));
    private static readonly Lazy<SoundPlayer> Ended = new(() => Tick(880));

    public static void Play(DictationCue cue)
    {
        try
        {
            (cue == DictationCue.HandsFreeStarted ? Started : Ended).Value.Play(); // asynchronous
        }
        catch (Exception ex) when (ex is InvalidOperationException or TimeoutException)
        {
            Log.Write($"cue not played: {ex.Message}");
        }
    }

    /// <summary>A 70 ms sine with a 4 ms fade-in and an exponential tail, quiet enough not to startle.</summary>
    private static SoundPlayer Tick(double hz)
    {
        var samples = SampleRate * 70 / 1000;
        var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
        {
            writer.Write("RIFF"u8);
            writer.Write(36 + samples * 2);
            writer.Write("WAVEfmt "u8);
            writer.Write(16);
            writer.Write((short)1); // PCM
            writer.Write((short)1); // mono
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write("data"u8);
            writer.Write(samples * 2);
            for (var i = 0; i < samples; i++)
            {
                var t = (double)i / SampleRate;
                var envelope = Math.Min(1, t / 0.004) * Math.Exp(-t / 0.018);
                writer.Write((short)(0.2 * short.MaxValue * envelope * Math.Sin(2 * Math.PI * hz * t)));
            }
        }
        stream.Position = 0;
        var player = new SoundPlayer(stream);
        player.Load();
        return player;
    }
}
