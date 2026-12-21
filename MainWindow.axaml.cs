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

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        // Удаляем прошлый ответ сразу, чтобы он не выглядел результатом нового расчёта.
        ResultText.Text = string.Empty;
        StatusText.Text = string.Empty;

        string? breed = BreedInput.Text;
        if (string.IsNullOrWhiteSpace(breed))
        {
            ShowInputError("Введите название породы.");
            BreedInput.Focus();
            return;
        }

        if (!TryReadPositiveNumber(HeightInput.Text, "Высота в холке", 150, out double height))
        {
            HeightInput.Focus();
            return;
        }

        if (!TryReadPositiveNumber(WeightInput.Text, "Вес", 200, out double weight))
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
            string sizeGroup = height < 35 && weight < 10 ? "мелкая" : height <= 55 && weight <= 25 ? "средняя" : "крупная";
            ResultText.Text = $"Размерная группа породы «{cleanBreed}»: {sizeGroup}";
        }
        else if (IndexChoice.IsChecked == true)
        {
            double index = weight / height;
            ResultText.Text = $"Индекс массивности породы «{cleanBreed}»: " +
                              $"{index.ToString("0.000", CultureInfo.CurrentCulture)} кг/см " +
                              "(вес ÷ высота в холке).";
        }
        else
        {
            double dailyFeedGrams = weight * 30;
            if (ActiveCheck.IsChecked == true)
                dailyFeedGrams *= 1.15;

            ResultText.Text = $"Ориентировочная суточная норма корма для породы «{cleanBreed}»: " +
                              $"{dailyFeedGrams.ToString("0", CultureInfo.CurrentCulture)} г.";
        }

        StatusText.Text = "Расчёт выполнен";
    }

    private bool TryReadPositiveNumber(string? text, string fieldName, double maximum, out double value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0;
            ShowInputError($"Заполните поле «{fieldName}».");
            return false;
        }

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
            !double.IsFinite(value))
        {
            value = 0;
            string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            ShowInputError($"В поле «{fieldName}» введите число. Десятичный разделитель: «{separator}».");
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
        StatusText.Text = $"Ошибка ввода: {message} Исправьте значение и нажмите «Рассчитать» ещё раз.";
    }
}
