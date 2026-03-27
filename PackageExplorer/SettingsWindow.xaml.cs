using System.Windows;
using NuGetPackageExplorer.Themes;
 
namespace NuGetPackageExplorer
{
    public partial class SettingsWindow : Window
    {
        private ThemeManager _themeManager;
 
        public SettingsWindow()
        {
            InitializeComponent();
            _themeManager = ThemeManager.Instance;
            LoadCurrentTheme();
        }
 
        private void LoadCurrentTheme()
        {
            var currentTheme = _themeManager.CurrentTheme;
 
            switch (currentTheme)
            {
                case ThemeManager.Theme.Light:
                    LightThemeOption.IsChecked = true;
                    ThemeDescription.Text = "Application uses the light theme.";
                    break;
                case ThemeManager.Theme.Dark:
                    DarkThemeOption.IsChecked = true;
                    ThemeDescription.Text = "Application uses the dark theme.";
                    break;
                case ThemeManager.Theme.System:
                default:
                    SystemThemeOption.IsChecked = true;
                    var systemTheme = _themeManager.GetEffectiveTheme();
                    ThemeDescription.Text = systemTheme == ThemeManager.Theme.Dark
                        ? "Automatically following Windows system theme (currently dark)."
                        : "Automatically following Windows system theme (currently light).";
                    break;
            }
        }
 
        private void LightThemeOption_Checked(object sender, RoutedEventArgs e)
        {
            _themeManager.CurrentTheme = ThemeManager.Theme.Light;
            ThemeDescription.Text = "Application uses the light theme.";
        }
 
        private void DarkThemeOption_Checked(object sender, RoutedEventArgs e)
        {
            _themeManager.CurrentTheme = ThemeManager.Theme.Dark;
            ThemeDescription.Text = "Application uses the dark theme.";
        }
 
        private void SystemThemeOption_Checked(object sender, RoutedEventArgs e)
        {
            _themeManager.CurrentTheme = ThemeManager.Theme.System;
            var systemTheme = _themeManager.GetEffectiveTheme();
            ThemeDescription.Text = systemTheme == ThemeManager.Theme.Dark
                ? "Automatically following Windows system theme (currently dark)."
                : "Automatically following Windows system theme (currently light).";
        }
 
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}