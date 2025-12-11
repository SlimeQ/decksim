using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DeckSim.Models;
using DeckSim.Services;
using SharpDX.XInput;

namespace DeckSim.Views;

public partial class BindingDialog : Window
{
    private readonly string _controlId;
    private readonly GamepadWatcher? _watcher;
    private bool _completed;

    public ControlBinding? Result { get; private set; }

    public BindingDialog(string controlId, GamepadWatcher? watcher)
    {
        InitializeComponent();
        _controlId = controlId;
        _watcher = watcher;
        AnalogSourceBox.SelectedIndex = 0;
        DeckBox.SelectedIndex = 0;

        if (_watcher != null)
        {
            _watcher.ButtonDown += OnGamepadButton;
        }
    }

    private void OnDialogKeyDown(object sender, KeyEventArgs e)
    {
        if (_completed)
        {
            return;
        }

        if (e.Key == Key.Escape)
        {
            DialogResult = false;
            Close();
            return;
        }

        _completed = true;
        Result = new ControlBinding
        {
            ControlId = _controlId,
            Kind = BindingKind.Keyboard,
            Key = e.Key
        };
        StatusText.Text = $"Assigned keyboard: {e.Key}";
        DialogResult = true;
        Close();
    }

    private void OnGamepadButton(object? sender, GamepadButtonEventArgs e)
    {
        if (_completed || e.Buttons == 0)
        {
            return;
        }

        Dispatcher.Invoke(() =>
        {
            _completed = true;
            Result = new ControlBinding
            {
                ControlId = _controlId,
                Kind = BindingKind.GamepadButton,
                GamepadButton = e.Buttons
            };
            StatusText.Text = $"Assigned gamepad: {e.Buttons}";
            DialogResult = true;
            Close();
        });
    }

    private void OnSaveAnalog(object sender, RoutedEventArgs e)
    {
        if (_completed)
        {
            return;
        }

        if (AnalogSourceBox.SelectedItem is not ComboBoxItem selectedSource ||
            DeckBox.SelectedItem is not ComboBoxItem deckItem)
        {
            return;
        }

        var deck = int.Parse(deckItem.Content.ToString() ?? "1");
        var source = (AnalogSource)Enum.Parse(typeof(AnalogSource), selectedSource.Tag!.ToString()!);

        _completed = true;
        Result = new ControlBinding
        {
            ControlId = _controlId,
            Kind = BindingKind.Analog,
            Analog = new AnalogBinding(source, deck)
        };
        StatusText.Text = $"Assigned analog: {source} (Deck {deck})";
        DialogResult = true;
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        if (_watcher != null)
        {
            _watcher.ButtonDown -= OnGamepadButton;
        }
    }
}
