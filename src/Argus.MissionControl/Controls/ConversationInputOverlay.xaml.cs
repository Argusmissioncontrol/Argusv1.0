using System.Windows;
using System.Windows.Input;

namespace Argus.MissionControl.Controls;

public partial class ConversationInputOverlay : Window
{
    public event EventHandler<string>? MessageSubmitted;

    public event EventHandler? PushToTalkStarted;

    public event EventHandler? PushToTalkReleased;

    private bool _pushToTalkMouseActive;

    public ConversationInputOverlay()
    {
        InitializeComponent();
    }

    public void ShowInput()
    {
        if (!IsVisible)
        {
            Show();
        }

        Activate();

        Dispatcher.BeginInvoke(
            () =>
            {
                ConversationInput.Focus();
                Keyboard.Focus(ConversationInput);
            });
    }

    public void HideInput()
    {
        ConversationInput.Clear();
        Hide();
    }

    private void ConversationInput_KeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;

        SubmitMessage();
    }

    private void ConversationSendButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        SubmitMessage();
    }

    private void PushToTalkButton_PreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (_pushToTalkMouseActive)
        {
            return;
        }

        _pushToTalkMouseActive =
            true;

        PushToTalkButton.CaptureMouse();

        PushToTalkStarted?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void PushToTalkButton_PreviewMouseLeftButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        ReleasePushToTalk();
    }

    private void PushToTalkButton_LostMouseCapture(
        object sender,
        MouseEventArgs e)
    {
        if (!_pushToTalkMouseActive)
        {
            return;
        }

        _pushToTalkMouseActive =
            false;

        PushToTalkReleased?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void ReleasePushToTalk()
    {
        if (!_pushToTalkMouseActive)
        {
            return;
        }

        _pushToTalkMouseActive =
            false;

        PushToTalkButton.ReleaseMouseCapture();

        PushToTalkReleased?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void SubmitMessage()
    {
        string text =
            ConversationInput.Text.Trim();

        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        MessageSubmitted?.Invoke(
            this,
            text);

        ConversationInput.Clear();
        ConversationInput.Focus();
    }
}
