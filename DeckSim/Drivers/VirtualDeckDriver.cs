using System.Diagnostics;

namespace DeckSim.Drivers;

/// <summary>
/// Placeholder for a virtual HID/MIDI surface that Rekordbox can see as a controller.
/// This class should be replaced with a real virtual driver (e.g., loopMIDI/rtmidi + a custom HID descriptor).
/// </summary>
public sealed class VirtualDeckDriver : IDisposable
{
    public bool IsRunning { get; private set; }

    public void Start()
    {
        // TODO: Publish a virtual MIDI + HID device so Rekordbox can see the deck.
        IsRunning = true;
        Debug.WriteLine("VirtualDeckDriver started (stub).");
    }

    public void Stop()
    {
        IsRunning = false;
        Debug.WriteLine("VirtualDeckDriver stopped.");
    }

    public void PublishJogMove(int deck, float delta)
    {
        if (!IsRunning)
        {
            return;
        }

        // TODO: Translate delta into MIDI pitch bend / HID report for jog wheel movement.
        Debug.WriteLine($"Deck {deck} jog delta {delta:0.000}");
    }

    public void PublishButton(string controlId, bool pressed)
    {
        if (!IsRunning)
        {
            return;
        }

        // TODO: Translate button presses into note/CC/HID signals.
        Debug.WriteLine($"Control {controlId} => {(pressed ? "down" : "up")}");
    }

    public void Dispose()
    {
        Stop();
    }
}
