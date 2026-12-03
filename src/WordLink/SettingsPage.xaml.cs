using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Strongthium.WordLink.App;

/// <summary>The Anthropic API key, and where the board is kept. In the sample, nothing here is saved.</summary>
public sealed partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
        // As %LOCALAPPDATA%\..., the same for everyone, rather than with the account's own name in it.
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        FolderText.Text = App.Store.Folder.StartsWith(local, StringComparison.OrdinalIgnoreCase) ? "%LOCALAPPDATA%" + App.Store.Folder[local.Length..] : App.Store.Folder;
        ShowKeyState();
    }

    private void ShowKeyState()
    {
        var has = !Program.Sample && App.AnthropicKey.Length > 0;
        KeyState.Text = Program.Sample ? "This is the sample, so the key isn't saved." : has ? "A key is saved. Type a new one to replace it." : "No key is saved.";
        RemoveButton.IsEnabled = has;
        SaveButton.IsEnabled = !Program.Sample && KeyBox.Password.Trim().Length > 0;
    }

    private void KeyBox_PasswordChanged(object sender, RoutedEventArgs e) => ShowKeyState();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var key = KeyBox.Password.Trim();
        if (!key.StartsWith("sk-ant-", StringComparison.Ordinal)
            && MessageBox.Show(Window.GetWindow(this), "Anthropic API keys start with sk-ant-. Save this one anyway?", "Anthropic API key",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        Change(() => App.AnthropicKey = key);
    }

    private void Remove_Click(object sender, RoutedEventArgs e) => Change(() => App.AnthropicKey = "");

    private void Change(Action change)
    {
        try
        {
            change();
            KeyBox.Clear();
        }
        catch (Exception problem) when (problem is IOException or UnauthorizedAccessException or System.Security.Cryptography.CryptographicException)
        {
            MessageBox.Show(Window.GetWindow(this), $"The key couldn't be saved: {problem.Message}", "Anthropic API key", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        ShowKeyState();
    }

    private void Folder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(App.Store.Folder);
        Process.Start(new ProcessStartInfo(App.Store.Folder) { UseShellExecute = true })?.Dispose();
    }

    private void Link_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true })?.Dispose();
        e.Handled = true;
    }
}
