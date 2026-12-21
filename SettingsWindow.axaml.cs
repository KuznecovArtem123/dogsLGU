using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace dogs;

public partial class SettingsWindow : Window
{
    public int WidthValue { get; private set; }
    public string ThemeValue { get; private set; }
    public bool IsApplied { get; private set; }

    public SettingsWindow() : this(860, "Default")
    {
    }

    public SettingsWindow(int currentWidth, string currentTheme)
    {
        InitializeComponent();
        WidthValue = currentWidth;
        ThemeValue = currentTheme;
        WidthInput.Text = currentWidth.ToString();

        SystemThemeChoice.IsChecked = currentTheme == "Default";
        LightThemeChoice.IsChecked = currentTheme == "Light";
        DarkThemeChoice.IsChecked = currentTheme == "Dark";
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (!int.TryParse(WidthInput.Text, out int width) || width < 720 || width > 1400)
        {
            ErrorText.Text = "Введите целую ширину окна от 720 до 1400 пикселей.";
            WidthInput.Focus();
            return;
        }

        string? theme = SystemThemeChoice.IsChecked == true ? "Default"
            : LightThemeChoice.IsChecked == true ? "Light"
            : DarkThemeChoice.IsChecked == true ? "Dark"
            : null;

        if (theme is null)
        {
            ErrorText.Text = "Выберите цветовую тему.";
            return;
        }

        WidthValue = width;
        ThemeValue = theme;
        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();
}
