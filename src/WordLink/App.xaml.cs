using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Strongthium.WordLink.App;

public sealed partial class App : Application
{
    public static ImageSource Icon { get; } = BitmapFrame.Create(new Uri("pack://application:,,,/word-link;component/Assets/word-link.png"));

    /// <summary>Where the board and settings are kept (--data moves it); in the sample, a store that's never written.</summary>
    public static Store Store { get; } = new(Program.DataFolder ?? Store.DefaultFolder);

    private static readonly byte[] KeyEntropy = "Strongthium word-link"u8.ToArray();

    /// <summary>The user's Anthropic API key, kept encrypted for their Windows account (DPAPI); "" when there's none.</summary>
    public static string AnthropicKey
    {
        get
        {
            try
            {
                return Store.LoadSettings().ProtectedKey is { Length: > 0 } stored
                    ? Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(stored), KeyEntropy, DataProtectionScope.CurrentUser))
                    : "";
            }
            catch (Exception e) when (e is CryptographicException or FormatException)
            {
                return "";
            }
        }
        set => Store.SaveSettings(Store.LoadSettings() with
        {
            ProtectedKey = value.Trim().Length == 0 ? ""
                : Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(value.Trim()), KeyEntropy, DataProtectionScope.CurrentUser)),
        });
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }
}
