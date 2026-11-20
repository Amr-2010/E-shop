# E-shop

نسخة أولية لمتجر إلكتروني عربي. واجهة المنتجات والسلة والطلبات تعمل على ASP.NET Core 10. تطبيقات Windows وAndroid وiOS تعرض الواجهة داخل WebView وتتصل بنفس خادم المتجر. المنتجات والأسعار تجريبية والطلبات تُحفظ على الخادم بصيغة JSON. الدفع الإلكتروني ولوحة الإدارة خارج هذه النسخة.

متجر التجربة منشور على https://e-shop-amr.onrender.com وتفتحه التطبيقات تلقائيًا. خدمة الاستضافة المجانية تستخدم مساحة مؤقتة، وقد تُفقد الطلبات عند إعادة تشغيل الخدمة أو إعادة النشر. استخدم بيانات وهمية أثناء التجربة.

## تشغيل الويب

من مجلد `builds/Web` بعد تثبيت ASP.NET Core Runtime 10:

```sh
dotnet EShop.Web.dll --urls http://localhost:8080
```

افتح `http://localhost:8080`. لتشغيل السورس استخدم `dotnet run --project src/EShop.Web -- --urls http://localhost:8080`. افتراضيًا يحفظ الخادم الطلبات في `App_Data/orders` داخل مجلد التشغيل. يمكن ضبط `OrderDirectory` على مسار دائم ومخصص للطلبات. للإتاحة من الموبايل استخدم استضافة ASP.NET Core تدعم HTTPS وتخزينًا دائمًا. يتضمن المشروع Dockerfile للويب على المنفذ 8080، ومجلد الطلبات في الحاوية هو `/data/orders`.

## Windows

فك الحزمة أولًا وشغّل `builds/Windows/E-shop.exe` من مجلده مع الملفات المصاحبة. يتطلب Windows x64 و.NET Desktop Runtime 10 وMicrosoft Edge WebView2 Runtime. أدخل رابط خادم E-shop. لتجربة النسخة المحلية على نفس الكمبيوتر، ابدأ خادم الويب واستخدم `http://localhost:8080`.

```sh
dotnet publish src/EShop.Windows -c Release -r win-x64 --self-contained false
```

## Android

يفتح التطبيق المتجر المستضاف تلقائيًا ويمكن تغيير رابط HTTPS من التطبيق. ملف APK التجريبي مخصص للتثبيت المباشر وتوقيعه تجريبي. لإعادة البناء يلزم Android SDK بمنصة API 36 وBuild Tools 36.0.0 وJDK 21.

```sh
dotnet workload install android
dotnet publish src/EShop.Android -c Release -p:AndroidSdkDirectory=/path/to/android-sdk -p:JavaSdkDirectory=/path/to/jdk
```

## iOS

السورس في `src/EShop.iOS`. بناء نسخة الأجهزة يتطلب macOS وXcode و.NET iOS workload. يتطلب توزيع IPA هوية توقيع وملف provisioning يناسبان معرّف التطبيق في Info.plist. استخدم معرّف Bundle مسجّلًا بحساب التوزيع عند التوقيع.

```sh
dotnet workload install ios
dotnet publish src/EShop.iOS -c Release -r ios-arm64 -p:ArchiveOnBuild=true -p:CodesignKey="YOUR_CERTIFICATE" -p:CodesignProvision="YOUR_PROFILE"
```
