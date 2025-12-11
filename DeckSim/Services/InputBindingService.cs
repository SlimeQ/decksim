using System.IO;
using System.Text.Json;
using System.Windows.Input;
using DeckSim.Models;
using SharpDX.XInput;

namespace DeckSim.Services;

public sealed class InputBindingService
{
    private readonly Dictionary<string, ControlBinding> _bindings = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _bindingStorePath;

    public InputBindingService()
    {
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DeckSim");
        Directory.CreateDirectory(appData);
        _bindingStorePath = Path.Combine(appData, "bindings.json");
        LoadBindings();
    }

    public event EventHandler<BindingActivation>? BindingTriggered;

    public IReadOnlyDictionary<string, ControlBinding> Bindings => _bindings;

    public void SetBinding(ControlBinding binding)
    {
        _bindings[binding.ControlId] = binding;
        SaveBindings();
    }

    public void ClearBinding(string controlId)
    {
        if (_bindings.Remove(controlId))
        {
            SaveBindings();
        }
    }

    public string GetBindingDisplay(string controlId)
    {
        return _bindings.TryGetValue(controlId, out var binding)
            ? binding.Describe()
            : "Unassigned";
    }

    public bool TryHandleKey(Key key)
    {
        foreach (var binding in _bindings.Values)
        {
            if (binding.Kind == BindingKind.Keyboard && binding.Key == key)
            {
                BindingTriggered?.Invoke(this, new BindingActivation(binding.ControlId, BindingKind.Keyboard, 1));
                return true;
            }
        }

        return false;
    }

    public bool TryHandleGamepad(GamepadButtonFlags pressedButtons)
    {
        foreach (var binding in _bindings.Values)
        {
            if (binding.Kind == BindingKind.GamepadButton && binding.GamepadButton is { } gp &&
                pressedButtons.HasFlag(gp))
            {
                BindingTriggered?.Invoke(this, new BindingActivation(binding.ControlId, BindingKind.GamepadButton, 1));
                return true;
            }
        }

        return false;
    }

    public bool TryHandleAnalog(AnalogSource source, float value, int deck)
    {
        foreach (var binding in _bindings.Values)
        {
            if (binding.Kind == BindingKind.Analog &&
                binding.Analog is { } analog &&
                analog.Source == source &&
                (analog.Deck == deck || analog.Deck == 0))
            {
                BindingTriggered?.Invoke(this,
                    new BindingActivation(binding.ControlId, BindingKind.Analog, value));
                return true;
            }
        }

        return false;
    }

    private void LoadBindings()
    {
        if (!File.Exists(_bindingStorePath))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(_bindingStorePath);
            var stored = JsonSerializer.Deserialize<List<ControlBinding>>(json);
            if (stored is null)
            {
                return;
            }

            _bindings.Clear();
            foreach (var binding in stored)
            {
                _bindings[binding.ControlId] = binding;
            }
        }
        catch
        {
            // ignore parse errors and start clean
        }
    }

    private void SaveBindings()
    {
        var json = JsonSerializer.Serialize(_bindings.Values, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_bindingStorePath, json);
    }
}
