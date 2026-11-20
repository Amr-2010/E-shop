using Android.App;
using Android.OS;
using Android.Text;
using Android.Webkit;
using Android.Widget;

[assembly: UsesPermission(Android.Manifest.Permission.Internet)]

namespace EShop.Android;

[Activity(Label = "E-shop", MainLauncher = true, Exported = true)]
public sealed class MainActivity : Activity
{
    protected override void OnCreate(Bundle? state)
    {
        base.OnCreate(state);
        var preferences = GetSharedPreferences("store", 0)!;
        var layout = new LinearLayout(this) { Orientation = Orientation.Vertical };
        var address = new EditText(this) { Hint = "https://store.example.com", InputType = InputTypes.TextVariationUri | InputTypes.ClassText };
        var open = new Button(this) { Text = "فتح المتجر" };
        var browser = new WebView(this);
        browser.Settings.JavaScriptEnabled = true;
        browser.Settings.DomStorageEnabled = true;
        browser.Settings.AllowFileAccess = false;
        browser.Settings.AllowContentAccess = false;
        browser.Settings.MixedContentMode = MixedContentHandling.NeverAllow;
        var navigation = new StoreNavigation();
        browser.SetWebViewClient(navigation);

        void OpenStore()
        {
            if (!Uri.TryCreate(address.Text?.Trim(), UriKind.Absolute, out var uri)
                || uri.Scheme != "https" || uri.UserInfo.Length > 0)
            {
                address.Error = "أدخل رابط خادم المتجر HTTPS.";
                return;
            }
            navigation.Origin = uri.GetLeftPart(UriPartial.Authority);
            preferences.Edit()!.PutString("url", uri.AbsoluteUri)!.Apply();
            browser.LoadUrl(uri.AbsoluteUri);
        }

        layout.AddView(address);
        layout.AddView(open);
        layout.AddView(browser, new LinearLayout.LayoutParams(-1, 0, 1));
        SetContentView(layout);
        open.Click += (_, _) => OpenStore();
        address.Text = preferences.GetString("url", "https://e-shop-amr.onrender.com");
        if (!string.IsNullOrEmpty(address.Text)) OpenStore();
    }

    sealed class StoreNavigation : WebViewClient
    {
        public string? Origin { get; set; }
        public override bool ShouldOverrideUrlLoading(WebView? view, IWebResourceRequest? request)
            => !Uri.TryCreate(request?.Url?.ToString(), UriKind.Absolute, out var uri)
                || uri.GetLeftPart(UriPartial.Authority) != Origin;
    }
}
