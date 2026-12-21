using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace dogs;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Меню, панель инструментов и кнопка на форме используют этот общий обработчик.
    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text = string.Empty;
        StatusText.Text = string.Empty;

        string? breed = BreedInput.Text;
        if (string.IsNullOrWhiteSpace(breed))
        {
            ShowInputError("Введите название породы.");
            BreedInput.Focus();
            return;
        }

        if (!TryReadPositiveInteger(HeightInput.Text, "Высота в холке", 150, out int height))
        {
            HeightInput.Focus();
            return;
        }

        if (!TryReadPositiveInteger(WeightInput.Text, "Вес", 200, out int weight))
        {
            WeightInput.Focus();
            return;
        }

        if (SizeChoice.IsChecked != true && IndexChoice.IsChecked != true && FeedChoice.IsChecked != true)
        {
            ShowInputError("Выберите операцию для расчёта.");
            return;
        }

        string cleanBreed = breed.Trim();
        if (SizeChoice.IsChecked == true)
        {
            // Учебные границы группы: малая собака — рост <35 см и вес <10 кг;
            // средняя — рост до 55 см и вес до 25 кг; остальные — крупные.
            string sizeGroup = height < 35 && weight < 10
                ? "мелкая"
                : height <= 55 && weight <= 25 ? "средняя" : "крупная";
            ResultText.Text = $"Размерная группа породы «{cleanBreed}»: {sizeGroup}.";
        }
        else if (IndexChoice.IsChecked == true)
        {
            double index = (double)weight / height;
            ResultText.Text = $"Индекс массивности породы «{cleanBreed}»: " +
                              $"{index.ToString("0.000", CultureInfo.CurrentCulture)} кг/см " +
                              "(вес ÷ высота в холке).";
        }
        else
        {
            double dailyFeedGrams = weight * 30.0;
            if (ActiveCheck.IsChecked == true)
                dailyFeedGrams *= 1.15;

            ResultText.Text = $"Ориентировочная суточная норма корма для породы «{cleanBreed}»: " +
                              $"{dailyFeedGrams.ToString("0", CultureInfo.CurrentCulture)} г.";
        }

        StatusText.Text = "Расчёт выполнен.";
        StatusBar.Text = "Расчёт выполнен успешно.";
    }

    private bool TryReadPositiveInteger(string? text, string fieldName, int maximum, out int value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0;
            ShowInputError($"Заполните поле «{fieldName}».");
            return false;
        }

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
        {
            value = 0;
            ShowInputError($"В поле «{fieldName}» введите целое число без дробной части.");
            return false;
        }

        if (value <= 0 || value > maximum)
        {
            ShowInputError($"Поле «{fieldName}» должно быть больше 0 и не превышать {maximum}.");
            return false;
        }

        return true;
    }

    private void ShowInputError(string message)
    {
        ResultText.Text = string.Empty;
        StatusText.Text = $"Ошибка ввода: {message} Исправьте значение и повторите расчёт.";
        StatusBar.Text = "Ошибка ввода.";
    }

    // Меню и панель инструментов используют один обработчик очистки.
    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        BreedInput.Clear();
        HeightInput.Clear();
        WeightInput.Clear();
        SizeChoice.IsChecked = true;
        ActiveCheck.IsChecked = false;
        ResultText.Text = "Здесь появится результат расчёта.";
        StatusText.Text = string.Empty;
        StatusBar.Text = "Поля очищены.";
    }

    private void Exit_Click(object? sender, RoutedEventArgs e) => Close();

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem menuItem)
            Toolbar.IsVisible = menuItem.IsChecked == true;
    }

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
                Margin = new Avalonia.Thickness(22),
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
}
