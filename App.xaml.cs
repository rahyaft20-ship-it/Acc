using System.Windows;
using AccountingApp.Helpers;

namespace AccountingApp
{
    /// <summary>
    /// نقطه ورود اصلی برنامه
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // تنظیم جهت راست به چپ برای تمام پنجره‌ها
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(
                    System.Windows.Markup.XmlLanguage.GetLanguage("fa-IR")));
            
            // بارگذاری تم ذخیره شده
            ThemeManager.LoadSavedTheme();
        }
    }
}
