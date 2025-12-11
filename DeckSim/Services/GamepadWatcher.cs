using System.Windows.Threading;
using DeckSim.Models;
using SharpDX.XInput;

namespace DeckSim.Services;

public sealed class GamepadButtonEventArgs : EventArgs
{
    public int ControllerIndex { get; init; }
    public GamepadButtonFlags Buttons { get; init; }
}

public sealed class AnalogEventArgs : EventArgs
{
    public int ControllerIndex { get; init; }
    public AnalogSource Source { get; init; }
    public float Value { get; init; }
}

public sealed class GamepadWatcher : IDisposable
{
    private readonly Controller[] _controllers =
    {
        new(SharpDX.XInput.UserIndex.One),
        new(SharpDX.XInput.UserIndex.Two),
        new(SharpDX.XInput.UserIndex.Three),
        new(SharpDX.XInput.UserIndex.Four)
    };

    private readonly GamepadButtonFlags[] _lastButtons = new GamepadButtonFlags[4];
    private readonly (float x, float y)[] _lastLeft = new (float x, float y)[4];
    private readonly (float x, float y)[] _lastRight = new (float x, float y)[4];
    private readonly DispatcherTimer _timer;
    private const float AnalogThreshold = 0.08f;

    public GamepadWatcher()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _timer.Tick += (_, _) => Poll();
        _timer.Start();
    }

    public event EventHandler<GamepadButtonEventArgs>? ButtonDown;
    public event EventHandler<AnalogEventArgs>? AnalogMoved;

    private void Poll()
    {
        for (var i = 0; i < _controllers.Length; i++)
        {
            var controller = _controllers[i];
            if (!controller.IsConnected)
            {
                continue;
            }

            var state = controller.GetState();
            var buttons = state.Gamepad.Buttons;
            var newlyPressed = buttons & ~_lastButtons[i];
            if (newlyPressed != 0)
            {
                ButtonDown?.Invoke(this, new GamepadButtonEventArgs
                {
                    ControllerIndex = i,
                    Buttons = newlyPressed
                });
            }

            _lastButtons[i] = buttons;

            var left = (x: Normalize(state.Gamepad.LeftThumbX, (short)Gamepad.LeftThumbDeadZone),
                y: Normalize(state.Gamepad.LeftThumbY, (short)Gamepad.LeftThumbDeadZone));
            var right = (x: Normalize(state.Gamepad.RightThumbX, (short)Gamepad.RightThumbDeadZone),
                y: Normalize(state.Gamepad.RightThumbY, (short)Gamepad.RightThumbDeadZone));

            ReportAnalogIfChanged(i, AnalogSource.LeftStickX, left.x, ref _lastLeft[i].x);
            ReportAnalogIfChanged(i, AnalogSource.LeftStickY, left.y, ref _lastLeft[i].y);
            ReportAnalogIfChanged(i, AnalogSource.RightStickX, right.x, ref _lastRight[i].x);
            ReportAnalogIfChanged(i, AnalogSource.RightStickY, right.y, ref _lastRight[i].y);
        }
    }

    private void ReportAnalogIfChanged(int controllerIndex, AnalogSource source, float value, ref float last)
    {
        if (Math.Abs(value - last) < AnalogThreshold)
        {
            return;
        }

        last = value;
        AnalogMoved?.Invoke(this, new AnalogEventArgs
        {
            ControllerIndex = controllerIndex,
            Source = source,
            Value = value
        });
    }

    private static float Normalize(short value, short deadzone)
    {
        if (value > -deadzone && value < deadzone)
        {
            return 0;
        }

        return Math.Clamp(value / 32767f, -1f, 1f);
    }

    public void Dispose()
    {
        _timer.Stop();
    }
}
