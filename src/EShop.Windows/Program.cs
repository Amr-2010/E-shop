using Microsoft.Web.WebView2.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new StoreWindow());
    }
}

sealed class StoreWindow : Form
{
    readonly string settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EShop");
    readonly TextBox address = new() { Dock = DockStyle.Fill, PlaceholderText = "https://store.example.com" };
    readonly Button open = new() { Text = "فتح المتجر", Dock = DockStyle.Right, AutoSize = true };
    readonly WebView2 browser = new() { Dock = DockStyle.Fill };
    Uri? store;

    public StoreWindow()
    {
        Text = "E-shop";
        Width = 1200;
        Height = 820;
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 28 };
        toolbar.Controls.Add(address);
        toolbar.Controls.Add(open);
        Controls.Add(browser);
        Controls.Add(toolbar);
        browser.CreationProperties = new() { UserDataFolder = Path.Combine(settings, "Browser") };
        var saved = Path.Combine(settings, "url.txt");
        address.Text = File.Exists(saved) ? File.ReadAllText(saved) : "https://e-shop-amr.onrender.com";
        open.Click += async (_, _) => await OpenStore();
        AcceptButton = open;
        Shown += async (_, _) => { if (address.Text.Length > 0) await OpenStore(); };
    }

    async Task OpenStore()
    {
        if (!Uri.TryCreate(address.Text.Trim(), UriKind.Absolute, out var url)
            || (url.Scheme != "https" && !(url.Scheme == "http" && url.IsLoopback))
            || url.UserInfo.Length > 0)
        {
            MessageBox.Show("أدخل رابط خادم المتجر HTTPS.");
            return;
        }

        open.Enabled = false;
        try
        {
            if (browser.CoreWebView2 is null)
            {
                await browser.EnsureCoreWebView2Async();
                var view = browser.CoreWebView2 ?? throw new InvalidOperationException("WebView2 initialization failed.");
                view.NavigationStarting += (_, e) =>
                {
                    e.Cancel = !Uri.TryCreate(e.Uri, UriKind.Absolute, out var next)
                        || store?.GetLeftPart(UriPartial.Authority) != next.GetLeftPart(UriPartial.Authority);
                };
                view.NewWindowRequested += (_, e) => e.Handled = true;
            }
            store = url;
            browser.Source = url;
            Directory.CreateDirectory(settings);
            File.WriteAllText(Path.Combine(settings, "url.txt"), url.AbsoluteUri);
        }
        catch (Exception error)
        {
            MessageBox.Show("تعذر فتح المتجر. تأكد من تثبيت Microsoft Edge WebView2 Runtime.\n" + error.Message);
        }
        finally { open.Enabled = true; }
    }
}
