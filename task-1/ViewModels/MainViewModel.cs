using System;
using System.Windows.Input;
using task_1.Models;

namespace task_1.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        // Первое рациональное число
        private string _numerator1 = "1";
        public string Numerator1
        {
            get => _numerator1;
            set => SetField(ref _numerator1, value);
        }

        private string _denominator1 = "2";
        public string Denominator1
        {
            get => _denominator1;
            set => SetField(ref _denominator1, value);
        }

        // Второе рациональное число
        private string _numerator2 = "1";
        public string Numerator2
        {
            get => _numerator2;
            set => SetField(ref _numerator2, value);
        }

        private string _denominator2 = "3";
        public string Denominator2
        {
            get => _denominator2;
            set => SetField(ref _denominator2, value);
        }

        // Результат операции
        private string _result = "";
        public string Result
        {
            get => _result;
            set => SetField(ref _result, value);
        }

        // Десятичная дробь для конвертации
        private string _decimalValue = "0.75";
        public string DecimalValue
        {
            get => _decimalValue;
            set => SetField(ref _decimalValue, value);
        }

        // Точность
        private string _precision = "2";
        public string Precision
        {
            get => _precision;
            set => SetField(ref _precision, value);
        }

        // Результат конвертации
        private string _conversionResult = "";
        public string ConversionResult
        {
            get => _conversionResult;
            set => SetField(ref _conversionResult, value);
        }

        // Команды арифметических операций
        public ICommand AddCommand { get; }
        public ICommand SubtractCommand { get; }
        public ICommand MultiplyCommand { get; }
        public ICommand DivideCommand { get; }
        public ICommand CompareCommand { get; }
        public ICommand NormalizeCommand { get; }
        public ICommand ToDoubleCommand { get; }
        public ICommand FromDoubleCommand { get; }

        public MainViewModel()
        {
            AddCommand = new RelayCommand(() => ExecuteOperation((a, b) => a + b, "+"));
            SubtractCommand = new RelayCommand(() => ExecuteOperation((a, b) => a - b, "−"));
            MultiplyCommand = new RelayCommand(() => ExecuteOperation((a, b) => a * b, "×"));
            DivideCommand = new RelayCommand(() => ExecuteOperation((a, b) => a / b, "÷"));
            CompareCommand = new RelayCommand(ExecuteCompare);
            NormalizeCommand = new RelayCommand(ExecuteNormalize);
            ToDoubleCommand = new RelayCommand(ExecuteToDouble);
            FromDoubleCommand = new RelayCommand(ExecuteFromDouble);
        }

        private bool TryParseNumbers(out RationalNumber a, out RationalNumber b)
        {
            a = new RationalNumber();
            b = new RationalNumber();

            if (!int.TryParse(Numerator1, out int n1) || !int.TryParse(Denominator1, out int d1))
            {
                Result = "Ошибка: некорректный ввод первого числа";
                return false;
            }

            if (!int.TryParse(Numerator2, out int n2) || !int.TryParse(Denominator2, out int d2))
            {
                Result = "Ошибка: некорректный ввод второго числа";
                return false;
            }

            a = new RationalNumber(n1, d1);
            b = new RationalNumber(n2, d2);
            return true;
        }

        private void ExecuteOperation(Func<RationalNumber, RationalNumber, RationalNumber> operation, string sign)
        {
            if (!TryParseNumbers(out var a, out var b))
                return;

            try
            {
                var result = operation(a, b);
                Result = $"{a} {sign} {b} = {result}";
            }
            catch (Exception ex)
            {
                Result = $"Ошибка: {ex.Message}";
            }
        }

        private void ExecuteCompare()
        {
            if (!TryParseNumbers(out var a, out var b))
                return;

            string sign;
            if (a > b) sign = ">";
            else if (a < b) sign = "<";
            else sign = "=";

            Result = $"{a} {sign} {b}";
        }

        private void ExecuteNormalize()
        {
            if (!int.TryParse(Numerator1, out int n) || !int.TryParse(Denominator1, out int d))
            {
                Result = "Ошибка: некорректный ввод первого числа";
                return;
            }

            var number = new RationalNumber(n, d);
            var normalized = number.Normalize();
            Result = $"Нормализация {number} = {normalized}";
        }

        private void ExecuteToDouble()
        {
            if (!int.TryParse(Numerator1, out int n) || !int.TryParse(Denominator1, out int d))
            {
                ConversionResult = "Ошибка: некорректный ввод числа";
                return;
            }

            var number = new RationalNumber(n, d);
            double result = number.ToDouble();
            ConversionResult = $"{number} = {result}";
        }

        private void ExecuteFromDouble()
        {
            if (!double.TryParse(DecimalValue, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double value))
            {
                ConversionResult = "Ошибка: некорректное десятичное число";
                return;
            }

            if (!int.TryParse(Precision, out int precision) || precision < 0 || precision > 9)
            {
                ConversionResult = "Ошибка: точность должна быть от 0 до 9";
                return;
            }

            var result = RationalNumber.FromDouble(value, precision);
            ConversionResult = $"{value} ≈ {result}  (точность: {precision} знаков)";
        }
    }
}
