using System.Text.Json.Serialization;
using System.Windows.Input;
using SharpDX.XInput;

namespace DeckSim.Models;

public enum BindingKind
{
    Keyboard,
    GamepadButton,
    Analog
}

public enum AnalogSource
{
    MouseX,
    MouseY,
    LeftStickX,
    LeftStickY,
    RightStickX,
    RightStickY
}

public sealed record AnalogBinding(
    AnalogSource Source,
    int Deck,
    string? Notes = null);

public sealed class ControlBinding
{
    public required string ControlId { get; init; }
    public required BindingKind Kind { get; init; }
    public Key? Key { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadButtonFlags? GamepadButton { get; init; }
    public AnalogBinding? Analog { get; init; }

    public string Describe()
    {
        return Kind switch
        {
            BindingKind.Keyboard when Key is { } key => $"Key: {key}",
            BindingKind.GamepadButton when GamepadButton is { } gp => $"Gamepad: {gp}",
            BindingKind.Analog when Analog is { } analog => $"Analog: {analog.Source} (Deck {analog.Deck})",
            _ => "Not set"
        };
    }
}

public sealed record BindingActivation(string ControlId, BindingKind Kind, float Value);
