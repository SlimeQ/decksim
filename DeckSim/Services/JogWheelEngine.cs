using DeckSim.Models;
using SharpDX.XInput;

namespace DeckSim.Services;

public sealed class JogWheelEventArgs : EventArgs
{
    public required int Deck { get; init; }
    public required float Delta { get; init; }
    public AnalogSource? Source { get; init; }
}

public sealed class JogWheelEngine
{
    private readonly InputBindingService _bindings;
    private int _leftDeck = 1;
    private int _rightDeck = 2;

    public JogWheelEngine(InputBindingService bindings)
    {
        _bindings = bindings;
        EnsureDefaultWheelBindings();
    }

    public int LeftDeck => _leftDeck;
    public int RightDeck => _rightDeck;

    public event EventHandler<JogWheelEventArgs>? WheelMoved;
    public event EventHandler<(int leftDeck, int rightDeck)>? DeckTargetsChanged;

    public void Attach(GamepadWatcher watcher)
    {
        watcher.ButtonDown += OnButtonDown;
        watcher.AnalogMoved += OnAnalogMoved;
    }

    private void EnsureDefaultWheelBindings()
    {
        // Default analog bindings for deck jog wheels.
        SetIfMissing("Wheel1", new AnalogBinding(AnalogSource.LeftStickX, 0, "Default: left stick X controls active left deck"));
        SetIfMissing("Wheel2", new AnalogBinding(AnalogSource.RightStickX, 0, "Default: right stick X controls active right deck"));
    }

    private void SetIfMissing(string controlId, AnalogBinding analog)
    {
        if (_bindings.Bindings.ContainsKey(controlId))
        {
            return;
        }

        _bindings.SetBinding(new ControlBinding
        {
            ControlId = controlId,
            Kind = BindingKind.Analog,
            Analog = analog
        });
    }

    private void OnButtonDown(object? sender, GamepadButtonEventArgs e)
    {
        var buttons = e.Buttons;
        if (buttons.HasFlag(GamepadButtonFlags.LeftShoulder))
        {
            _leftDeck = _leftDeck == 1 ? 3 : 1;
            DeckTargetsChanged?.Invoke(this, (_leftDeck, _rightDeck));
        }

        if (buttons.HasFlag(GamepadButtonFlags.RightShoulder))
        {
            _rightDeck = _rightDeck == 2 ? 4 : 2;
            DeckTargetsChanged?.Invoke(this, (_leftDeck, _rightDeck));
        }
    }

    private void OnAnalogMoved(object? sender, AnalogEventArgs e)
    {
        var deck = e.Source switch
        {
            AnalogSource.LeftStickX or AnalogSource.LeftStickY => _leftDeck,
            AnalogSource.RightStickX or AnalogSource.RightStickY => _rightDeck,
            _ => 0
        };

        if (deck == 0)
        {
            return;
        }

        _bindings.TryHandleAnalog(e.Source, e.Value, deck);
        WheelMoved?.Invoke(this, new JogWheelEventArgs
        {
            Deck = deck,
            Delta = e.Value,
            Source = e.Source
        });
    }

    public void ProcessMouseJog(int deck, float deltaX)
    {
        if (deck < 1 || deck > 4)
        {
            return;
        }

        _bindings.TryHandleAnalog(AnalogSource.MouseX, deltaX, deck);
        WheelMoved?.Invoke(this, new JogWheelEventArgs
        {
            Deck = deck,
            Delta = deltaX,
            Source = AnalogSource.MouseX
        });
    }
}
