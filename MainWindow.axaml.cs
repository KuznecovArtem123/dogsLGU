using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace dogs;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private readonly string _settingsPath = Path.Combine(AppContext.BaseDirectory, "settings.txt");
    private string _themeValue = "Default";
    private string _resultText = "Введите данные о породе собаки.";
    private string _statusMessage = "Выберите расчёт на панели инструментов или в меню «Расчёт».";
    private bool _isHighActivity;
    private bool _isToolbarVisible = true;

    public string ResultText
    {
        get => _resultText;
        private set
        {
            if (_resultText == value) return;
            _resultText = value;
            OnPropertyChanged(nameof(ResultText));
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value) return;
            _statusMessage = value;
            OnPropertyChanged(nameof(StatusMessage));
        }
    }

    // Изменение флажка само по себе не запускает расчёт. Выбранная операция
    // считывает его значение при следующем нажатии своей кнопки.
    public bool IsHighActivity
    {
        get => _isHighActivity;
        set { if (_isHighActivity != value) { _isHighActivity = value; OnPropertyChanged(nameof(IsHighActivity)); } }
    }

    public bool IsToolbarVisible
    {
        get => _isToolbarVisible;
        set { if (_isToolbarVisible != value) { _isToolbarVisible = value; OnPropertyChanged(nameof(IsToolbarVisible)); } }
    }

    public new event PropertyChangedEventHandler? PropertyChanged;

    public MainWindow()
    {
        InitializeComponent();

        DataContext = this;
        LoadSettings();
    }

    private void SizeCalculation_Click(object? sender, RoutedEventArgs e) => Recalculate(CalculationMode.SizeGroup);
    private void IndexCalculation_Click(object? sender, RoutedEventArgs e) => Recalculate(CalculationMode.MassIndex);
    private void FeedCalculation_Click(object? sender, RoutedEventArgs e) => Recalculate(CalculationMode.DailyFeed);

    private void Recalculate(CalculationMode calculationMode)
    {
        string? breed = BreedInput.Text;
        if (string.IsNullOrWhiteSpace(breed))
        {
            ShowValidationMessage("Введите название породы.");
            return;
        }

        if (!TryReadPositiveInteger(HeightInput.Text, "Высота в холке", 150, out int height, out string error))
        {
            ShowValidationMessage(error);
            return;
        }

        if (!TryReadPositiveInteger(WeightInput.Text, "Вес", 200, out int weight, out error))
        {
            ShowValidationMessage(error);
            return;
        }

        string cleanBreed = breed.Trim();
        switch (calculationMode)
        {
            case CalculationMode.SizeGroup:
                // Учебные границы: мелкая — рост <35 см и вес <10 кг;
                // средняя — рост до 55 см и вес до 25 кг; остальные — крупные.
                string sizeGroup = height < 35 && weight < 10
                    ? "мелкая"
                    : height <= 55 && weight <= 25 ? "средняя" : "крупная";
                ResultText = $"Размерная группа породы «{cleanBreed}»: {sizeGroup}.";
                break;

            case CalculationMode.MassIndex:
                double index = (double)weight / height;
                ResultText = $"Индекс массивности породы «{cleanBreed}»: " +
                             $"{index.ToString("0.000", CultureInfo.CurrentCulture)} кг/см " +
                             "(вес ÷ высота в холке).";
                break;

            case CalculationMode.DailyFeed:
                double dailyFeedGrams = weight * 30.0;
                if (IsHighActivity)
                    dailyFeedGrams *= 1.15;

                ResultText = $"Ориентировочная суточная норма корма для породы «{cleanBreed}»: " +
                             $"{dailyFeedGrams.ToString("0", CultureInfo.CurrentCulture)} г.";
                break;
        }

        StatusMessage = "Расчёт выполнен по нажатию кнопки.";
        StatusBar.Text = "Данные проверены.";
    }

    private static bool TryReadPositiveInteger(
        string? text, string fieldName, int maximum, out int value, out string error)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0;
            error = $"Введите значение в поле «{fieldName}».";
            return false;
        }

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
        {
            value = 0;
            error = $"В поле «{fieldName}» нужно целое число без дробной части.";
            return false;
        }

        if (value <= 0 || value > maximum)
        {
            error = $"Поле «{fieldName}» должно быть больше 0 и не превышать {maximum}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private void ShowValidationMessage(string message)
    {
        ResultText = message;
        StatusMessage = "Исправьте данные и снова нажмите кнопку нужного расчёта.";
        StatusBar.Text = "Проверьте введённые данные.";
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        BreedInput.Clear();
        HeightInput.Clear();
        WeightInput.Clear();
        IsHighActivity = false;
        ResultText = "Введите данные о породе собаки.";
        StatusMessage = "Поля очищены. Введите новые данные.";
        StatusBar.Text = "Поля очищены.";
    }

    private void Exit_Click(object? sender, RoutedEventArgs e) => Close();

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem item)
            Toolbar.IsVisible = item.IsChecked == true;
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow((int)Math.Round(Width), _themeValue);
        await settings.ShowDialog(this);

        if (!settings.IsApplied)
            return;

        Width = settings.WidthValue;
        _themeValue = settings.ThemeValue;
        RequestedThemeVariant = _themeValue switch
        {
            "Light" => ThemeVariant.Light,
            "Dark" => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };

        StatusBar.Text = SaveSettings()
            ? "Параметры окна применены и сохранены."
            : "Параметры применены, но файл настроек сохранить не удалось.";
    }

    private void LoadSettings()
    {
        if (!File.Exists(_settingsPath))
            return;

        try
        {
            string[] lines = File.ReadAllLines(_settingsPath);
            if (lines.Length < 2 ||
                !int.TryParse(lines[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
                width < 720 || width > 1400 ||
                !IsValidTheme(lines[1]))
                return;

            Width = width;
            _themeValue = lines[1];
            RequestedThemeVariant = _themeValue switch
            {
                "Light" => ThemeVariant.Light,
                "Dark" => ThemeVariant.Dark,
                _ => ThemeVariant.Default
            };
        }
        catch (IOException)
        {
            // При недоступном файле остаются настройки по умолчанию.
        }
        catch (UnauthorizedAccessException)
        {
            // При отсутствии доступа остаются настройки по умолчанию.
        }
    }

    private bool SaveSettings()
    {
        try
        {
            using var writer = new StreamWriter(_settingsPath, append: false);
            writer.WriteLine(Width.ToString("0", CultureInfo.InvariantCulture));
            writer.WriteLine(_themeValue);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static bool IsValidTheme(string theme) => theme is "Default" or "Light" or "Dark";

    private async void About_Click(object? sender, RoutedEventArgs e)
    {
        var closeButton = new Button
        {
            Content = "Закрыть",
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
        };

        var aboutWindow = new Window
        {
            Title = "О программе",
            Width = 390,
            Height = 230,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(22),
                Spacing = 12,
                Children =
                {
                    new TextBlock { Text = "Параметры породы собак", FontSize = 20, FontWeight = Avalonia.Media.FontWeight.Bold },
                    new TextBlock { Text = "Учебная практика · ПМ.01 · вариант 8\nРазмерная группа, индекс массивности и ориентировочная норма корма.", TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    closeButton
                }
            }
        };

        closeButton.Click += (_, _) => aboutWindow.Close();
        await aboutWindow.ShowDialog(this);
    }

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private enum CalculationMode
    {
        SizeGroup,
        MassIndex,
        DailyFeed
    }

}
