using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DeckSim.Drivers;
using DeckSim.Models;
using DeckSim.Services;
using DeckSim.Views;

namespace DeckSim;

public partial class MainWindow : Window
{
    private readonly InputBindingService _bindingService;
    private readonly GamepadWatcher _gamepadWatcher;
    private readonly JogWheelEngine _jogEngine;
    private readonly VirtualDeckDriver _driver;
    private readonly UpdateService _updateService;
    private readonly Dictionary<string, TextBlock> _bindingTextBlocks = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, FrameworkElement> _bindingElements = new(StringComparer.OrdinalIgnoreCase);
    private Point? _lastMousePosition;

    public MainWindow()
    {
        InitializeComponent();
        _bindingService = new InputBindingService();
        _gamepadWatcher = new GamepadWatcher();
        _jogEngine = new JogWheelEngine(_bindingService);
        _driver = new VirtualDeckDriver();
        _updateService = new UpdateService();

        _gamepadWatcher.ButtonDown += OnGamepadButtonDown;
        _jogEngine.Attach(_gamepadWatcher);
        _jogEngine.WheelMoved += OnWheelMoved;
        _jogEngine.DeckTargetsChanged += OnDeckTargetsChanged;
        _bindingService.BindingTriggered += OnBindingTriggered;

        WireControls();
        UpdateDeckLabels();
    }

    private void WireControls()
    {
        AttachBinding(LeftWheel, "Wheel1");
        AttachBinding(RightWheel, "Wheel2");
        AttachBinding(Play1Button, "Play1", Play1BindingText);
        AttachBinding(Cue1Button, "Cue1", Cue1BindingText);
        AttachBinding(Sync1Button, "Sync1", Sync1BindingText);
        AttachBinding(Play2Button, "Play2", Play2BindingText);
        AttachBinding(Cue2Button, "Cue2", Cue2BindingText);
        AttachBinding(Sync2Button, "Sync2", Sync2BindingText);
        AttachBinding(Pitch1Slider, "Pitch1");
        AttachBinding(Pitch2Slider, "Pitch2");
        AttachBinding(Channel1Fader, "Channel1Fader");
        AttachBinding(Channel2Fader, "Channel2Fader");
        AttachBinding(CrossFader, "CrossFader");
    }

    private void AttachBinding(FrameworkElement element, string controlId, TextBlock? bindingDisplay = null)
    {
        element.Tag = controlId;
        if (bindingDisplay != null)
        {
            _bindingTextBlocks[controlId] = bindingDisplay;
        }

        _bindingElements[controlId] = element;
        element.ToolTip = $"{controlId}: {_bindingService.GetBindingDisplay(controlId)}";
        UpdateBindingDisplay(controlId);
    }

    private void UpdateBindingDisplay(string controlId)
    {
        var display = _bindingService.GetBindingDisplay(controlId);
        if (_bindingTextBlocks.TryGetValue(controlId, out var textBlock))
        {
            textBlock.Text = display;
        }

        if (_bindingElements.TryGetValue(controlId, out var element))
        {
            element.ToolTip = $"{controlId}: {display}";
        }
    }

    private async void OnUpdateFromGithub(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Checking for updates...";
        var progress = new Progress<string>(msg => StatusText.Text = msg);
        await _updateService.UpdateFromGithubAsync(progress);
    }

    private void OnStartDriver(object sender, RoutedEventArgs e)
    {
        _driver.Start();
        StatusText.Text = "Virtual deck driver started (stub).";
    }

    private void OnStopDriver(object sender, RoutedEventArgs e)
    {
        _driver.Stop();
        StatusText.Text = "Virtual deck driver stopped.";
    }

    private void OnBindingTriggered(object? sender, BindingActivation e)
    {
        Dispatcher.Invoke(() =>
        {
            StatusText.Text = $"{e.ControlId} triggered ({e.Kind})";
            _driver.PublishButton(e.ControlId, pressed: true);
        });
    }

    private void OnGamepadButtonDown(object? sender, GamepadButtonEventArgs e)
    {
        _bindingService.TryHandleGamepad(e.Buttons);
    }

    private void OnWheelMoved(object? sender, JogWheelEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            StatusText.Text = $"Jog wheel deck {e.Deck} moved {e.Delta:0.000}";
            _driver.PublishJogMove(e.Deck, e.Delta);
        });
    }

    private void OnDeckTargetsChanged(object? sender, (int leftDeck, int rightDeck) e)
    {
        Dispatcher.Invoke(UpdateDeckLabels);
    }

    private void UpdateDeckLabels()
    {
        LeftDeckLabel.Text = $"Deck {_jogEngine.LeftDeck} (LB toggles 1/3)";
        RightDeckLabel.Text = $"Deck {_jogEngine.RightDeck} (RB toggles 2/4)";
    }

    private void OnControlRightClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement element)
        {
            return;
        }

        var controlId = element.Tag as string ?? element.Name;
        var dialog = new BindingDialog(controlId, _gamepadWatcher)
        {
            Owner = this
        };
        if (dialog.ShowDialog() == true && dialog.Result is { } binding)
        {
            _bindingService.SetBinding(binding);
            UpdateBindingDisplay(controlId);
            StatusText.Text = $"{controlId} bound to {binding.Describe()}";
        }
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (_bindingService.TryHandleKey(e.Key))
        {
            e.Handled = true;
        }
    }

    private void OnWindowMouseMove(object sender, MouseEventArgs e)
    {
        var position = e.GetPosition(this);
        if (_lastMousePosition is { } last)
        {
            var deltaX = (float)(position.X - last.X);
            var deck = GetMouseJogDeck();
            if (deck.HasValue)
            {
                _jogEngine.ProcessMouseJog(deck.Value, deltaX * 0.02f);
            }
        }
        _lastMousePosition = position;
    }

    private static int? GetMouseJogDeck()
    {
        if (!Keyboard.IsKeyDown(Key.LeftShift) && !Keyboard.IsKeyDown(Key.RightShift))
        {
            return null;
        }

        if (Keyboard.IsKeyDown(Key.D1) || Keyboard.IsKeyDown(Key.NumPad1))
        {
            return 1;
        }

        if (Keyboard.IsKeyDown(Key.D2) || Keyboard.IsKeyDown(Key.NumPad2))
        {
            return 2;
        }

        if (Keyboard.IsKeyDown(Key.D3) || Keyboard.IsKeyDown(Key.NumPad3))
        {
            return 3;
        }

        if (Keyboard.IsKeyDown(Key.D4) || Keyboard.IsKeyDown(Key.NumPad4))
        {
            return 4;
        }

        return null;
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _gamepadWatcher.Dispose();
        _driver.Dispose();
    }
}
