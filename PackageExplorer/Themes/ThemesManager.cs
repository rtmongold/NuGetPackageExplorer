using System;
using System.Windows;
using Microsoft.Win32;
 
namespace NuGetPackageExplorer.Themes
{
    /// <summary>
    /// Manages theme switching between light and dark modes.
    /// Detects system theme preference and allows runtime switching.
    /// </summary>
    public class ThemeManager : IDisposable
    {
        private static ThemeManager _instance;
        private static readonly object _lock = new object();
 
        public enum Theme
        {
            Light,
            Dark,
            System // Automatically follow OS theme
        }
 
        private Theme _currentTheme;
        private RegistryKey _registryKey;
        private bool _disposed;
 
        public event EventHandler<ThemeChangedEventArgs> ThemeChanged;
 
        private ThemeManager()
        {
            _currentTheme = Theme.System;
            
            // Monitor Windows theme changes
            try
            {
                _registryKey = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", 
                    false);
            }
            catch
            {
                // Registry access might fail in some environments
            }
        }
 
        /// <summary>
        /// Gets the singleton instance of ThemeManager
        /// </summary>
        public static ThemeManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ThemeManager();
                        }
                    }
                }
                return _instance;
            }
        }
 
        /// <summary>
        /// Gets or sets the current theme
        /// </summary>
        public Theme CurrentTheme
        {
            get { return _currentTheme; }
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    ApplyTheme();
                }
            }
        }
 
        /// <summary>
        /// Applies the current theme to the application
        /// </summary>
        public void ApplyTheme()
        {
            var app = Application.Current;
            if (app == null) return;
 
            Theme themeToApply = _currentTheme;
 
            // If System theme is selected, detect OS preference
            if (_currentTheme == Theme.System)
            {
                themeToApply = GetSystemTheme();
            }
 
            string themePath = themeToApply == Theme.Dark
                ? "pack://application:,,,/Themes/DarkTheme.xaml"
                : "pack://application:,,,/Themes/LightTheme.xaml";
 
            try
            {
                // Remove existing theme
                var existingTheme = app.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source?.OriginalString.Contains("/Themes/") == true);
                
                if (existingTheme != null)
                {
                    app.Resources.MergedDictionaries.Remove(existingTheme);
                }
 
                // Add new theme
                var themeDict = new ResourceDictionary { Source = new Uri(themePath) };
                app.Resources.MergedDictionaries.Add(themeDict);
 
                OnThemeChanged(themeToApply);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to apply theme: {ex.Message}");
            }
        }
 
        /// <summary>
        /// Detects the current Windows system theme preference
        /// </summary>
        private Theme GetSystemTheme()
        {
            try
            {
                if (_registryKey != null)
                {
                    var value = _registryKey.GetValue("AppsUseLightTheme");
                    if (value is int intValue)
                    {
                        // 0 = Dark mode, 1 = Light mode
                        return intValue == 0 ? Theme.Dark : Theme.Light;
                    }
                }
            }
            catch
            {
                // If registry access fails, default to light
            }
 
            return Theme.Light;
        }
 
        /// <summary>
        /// Gets the effective theme being used (resolves System preference if needed)
        /// </summary>
        public Theme GetEffectiveTheme()
        {
            return _currentTheme == Theme.System ? GetSystemTheme() : _currentTheme;
        }
 
        /// <summary>
        /// Toggles between light and dark themes
        /// </summary>
        public void ToggleTheme()
        {
            var current = GetEffectiveTheme();
            CurrentTheme = current == Theme.Dark ? Theme.Light : Theme.Dark;
        }
 
        protected void OnThemeChanged(Theme theme)
        {
            ThemeChanged?.Invoke(this, new ThemeChangedEventArgs(theme));
        }
 
        public void Dispose()
        {
            if (_disposed) return;
 
            _registryKey?.Dispose();
            _disposed = true;
        }
    }
 
    /// <summary>
    /// Event args for theme change notifications
    /// </summary>
    public class ThemeChangedEventArgs : EventArgs
    {
        public Theme Theme { get; }
 
        public ThemeChangedEventArgs(Theme theme)
        {
            Theme = theme;
        }
    }
 
    // Extension for ThemeManager enum
    public static class ThemeExtensions
    {
        public static string GetFriendlyName(this ThemeManager.Theme theme)
        {
            return theme switch
            {
                ThemeManager.Theme.Light => "Light",
                ThemeManager.Theme.Dark => "Dark",
                ThemeManager.Theme.System => "System",
                _ => "Unknown"
            };
        }
    }
}