using CoreGraphics;
using Foundation;
using UIKit;
using WebKit;

UIApplication.Main(args, null, typeof(AppDelegate));

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    public override UIWindow? Window { get; set; }

    public override bool FinishedLaunching(UIApplication application, NSDictionary? options)
    {
        Window = new UIWindow(UIScreen.MainScreen.Bounds)
        {
            RootViewController = new StoreController()
        };
        Window.MakeKeyAndVisible();
        return true;
    }
}

sealed class StoreController : UIViewController
{
    readonly UITextField address = new() { Placeholder = "https://store.example.com", BorderStyle = UITextBorderStyle.RoundedRect, KeyboardType = UIKeyboardType.Url, AutocapitalizationType = UITextAutocapitalizationType.None };
    readonly WKWebView browser = new(CGRect.Empty, new WKWebViewConfiguration());
    readonly StoreNavigation navigation = new();

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();
        View!.BackgroundColor = UIColor.SystemBackground;
        var open = UIButton.FromType(UIButtonType.System);
        open.SetTitle("فتح المتجر", UIControlState.Normal);
        open.TouchUpInside += (_, _) => OpenStore();
        browser.NavigationDelegate = navigation;
        var layout = new UIStackView(new UIView[] { address, open, browser })
        {
            Axis = UILayoutConstraintAxis.Vertical,
            Spacing = 6,
            TranslatesAutoresizingMaskIntoConstraints = false
        };
        View.AddSubview(layout);
        var safe = View.SafeAreaLayoutGuide;
        NSLayoutConstraint.ActivateConstraints(new[]
        {
            layout.TopAnchor.ConstraintEqualTo(safe.TopAnchor),
            layout.BottomAnchor.ConstraintEqualTo(safe.BottomAnchor),
            layout.LeadingAnchor.ConstraintEqualTo(safe.LeadingAnchor),
            layout.TrailingAnchor.ConstraintEqualTo(safe.TrailingAnchor),
            address.HeightAnchor.ConstraintEqualTo(44),
            open.HeightAnchor.ConstraintEqualTo(44)
        });
        address.Text = NSUserDefaults.StandardUserDefaults.StringForKey("storeUrl") ?? "https://e-shop-amr.onrender.com";
    }

    public override void ViewDidAppear(bool animated)
    {
        base.ViewDidAppear(animated);
        if (browser.Url is null && !string.IsNullOrEmpty(address.Text)) OpenStore();
    }

    void OpenStore()
    {
        if (!Uri.TryCreate(address.Text?.Trim(), UriKind.Absolute, out var url)
            || url.Scheme != "https" || url.UserInfo.Length > 0)
        {
            var message = UIAlertController.Create("رابط المتجر", "أدخل رابط خادم المتجر HTTPS.", UIAlertControllerStyle.Alert);
            message.AddAction(UIAlertAction.Create("حسنًا", UIAlertActionStyle.Default, null));
            PresentViewController(message, true, null);
            return;
        }
        address.ResignFirstResponder();
        navigation.Origin = url.GetLeftPart(UriPartial.Authority);
        NSUserDefaults.StandardUserDefaults.SetString(url.AbsoluteUri, "storeUrl");
        browser.LoadRequest(new NSUrlRequest(new NSUrl(url.AbsoluteUri)));
    }

    sealed class StoreNavigation : WKNavigationDelegate
    {
        public string? Origin { get; set; }

        public override void DecidePolicy(WKWebView webView, WKNavigationAction action, Action<WKNavigationActionPolicy> completion)
        {
            var allowed = Uri.TryCreate(action.Request.Url?.AbsoluteString, UriKind.Absolute, out var url)
                && url.GetLeftPart(UriPartial.Authority) == Origin;
            completion(allowed ? WKNavigationActionPolicy.Allow : WKNavigationActionPolicy.Cancel);
        }
    }
}
