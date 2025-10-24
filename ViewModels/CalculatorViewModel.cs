using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyModernApp.Models;

namespace MyModernApp.ViewModels
{
    /// <summary>
    /// CalculatorViewModel manages the calculator state and user interactions
    /// Uses MVVM Toolkit for MVVM implementation with properties and commands
    /// </summary>
    public partial class CalculatorViewModel : ObservableObject
    {
        private readonly CalculatorModel _model = new();
        private string _displayValue = "0";
        private string? _currentOperation = null;
        private bool _shouldClearDisplay = true;

        public string DisplayValue
        {
            get => _displayValue;
            set => SetProperty(ref _displayValue, value);
        }

        public string? CurrentOperation
        {
            get => _currentOperation;
            set => SetProperty(ref _currentOperation, value);
        }

        public CalculatorViewModel()
        {
        }

        // Digit Commands
        [RelayCommand]
        private void Digit0() => OnDigitPressed("0");

        [RelayCommand]
        private void Digit1() => OnDigitPressed("1");

        [RelayCommand]
        private void Digit2() => OnDigitPressed("2");

        [RelayCommand]
        private void Digit3() => OnDigitPressed("3");

        [RelayCommand]
        private void Digit4() => OnDigitPressed("4");

        [RelayCommand]
        private void Digit5() => OnDigitPressed("5");

        [RelayCommand]
        private void Digit6() => OnDigitPressed("6");

        [RelayCommand]
        private void Digit7() => OnDigitPressed("7");

        [RelayCommand]
        private void Digit8() => OnDigitPressed("8");

        [RelayCommand]
        private void Digit9() => OnDigitPressed("9");

        // Operation Commands
        [RelayCommand]
        private void Decimal() => OnDecimalPressed();

        [RelayCommand]
        private void Plus() => OnOperationPressed("+");

        [RelayCommand]
        private void Minus() => OnOperationPressed("-");

        [RelayCommand]
        private void Multiply() => OnOperationPressed("*");

        [RelayCommand]
        private void Divide() => OnOperationPressed("/");

        [RelayCommand]
        private void Equals() => OnEqualsPressed();

        [RelayCommand]
        private void Clear() => OnClearPressed();

        [RelayCommand]
        private void Backspace() => OnBackspacePressed();

        [RelayCommand]
        private void ToggleSign() => OnToggleSignPressed();

        [RelayCommand]
        private void Percentage() => OnPercentagePressed();

        /// <summary>
        /// Handles digit input (0-9)
        /// </summary>
        private void OnDigitPressed(string digit)
        {
            try
            {
                if (_shouldClearDisplay)
                {
                    DisplayValue = digit;
                    _shouldClearDisplay = false;
                }
                else
                {
                    if (DisplayValue == "0")
                        DisplayValue = digit;
                    else
                        DisplayValue += digit;
                }
                _model.CurrentValue = decimal.Parse(DisplayValue);
            }
            catch
            {
                DisplayValue = "Error";
            }
        }

        /// <summary>
        /// Handles decimal point input
        /// </summary>
        private void OnDecimalPressed()
        {
            if (!DisplayValue.Contains("."))
            {
                DisplayValue += ".";
                _shouldClearDisplay = false;
            }
        }

        /// <summary>
        /// Handles operation buttons (+, -, *, /)
        /// </summary>
        private void OnOperationPressed(string operation)
        {
            try
            {
                if (!_shouldClearDisplay)
                {
                    // User just entered a number, now they're pressing an operation
                    decimal currentNum = decimal.Parse(DisplayValue);
                    
                    // If there was a previous operation waiting, calculate it first
                    if (!string.IsNullOrEmpty(_model.CurrentOperation))
                    {
                        _model.CurrentValue = currentNum;
                        _model.Calculate();
                        DisplayValue = _model.CurrentValue.ToString("G29");
                        _model.PreviousValue = _model.CurrentValue;
                    }
                    else
                    {
                        // First time setting an operation
                        _model.PreviousValue = currentNum;
                    }
                }

                // Set the new operation
                _model.CurrentOperation = operation;
                CurrentOperation = operation;
                _shouldClearDisplay = true;
            }
            catch (InvalidOperationException ex)
            {
                DisplayValue = "Error: " + ex.Message;
            }
        }

        /// <summary>
        /// Calculates the result
        /// </summary>
        private void OnEqualsPressed()
        {
            try
            {
                // Only calculate if there's an operation to perform
                if (!string.IsNullOrEmpty(_model.CurrentOperation))
                {
                    // Get the current number from display
                    decimal currentNum = decimal.Parse(DisplayValue);
                    
                    // Get the previous number from model
                    decimal previousNum = _model.PreviousValue;
                    
                    // Perform the operation
                    decimal result = _model.CurrentOperation switch
                    {
                        "+" => previousNum + currentNum,
                        "-" => previousNum - currentNum,
                        "*" => previousNum * currentNum,
                        "/" => currentNum != 0 ? previousNum / currentNum : throw new InvalidOperationException("Cannot divide by zero"),
                        _ => currentNum
                    };

                    // Update display with result
                    DisplayValue = FormatNumber(result);
                    
                    // Reset calculator state
                    _model.PreviousValue = result;
                    _model.CurrentValue = result;
                    _model.CurrentOperation = null;
                    CurrentOperation = null;
                    _shouldClearDisplay = true;
                }
            }
            catch (InvalidOperationException ex)
            {
                DisplayValue = "Error: " + ex.Message;
                _shouldClearDisplay = true;
                _model.Clear();
            }
            catch
            {
                DisplayValue = "Error";
                _shouldClearDisplay = true;
                _model.Clear();
            }
        }

        /// <summary>
        /// Clears all values
        /// </summary>
        private void OnClearPressed()
        {
            _model.Clear();
            DisplayValue = "0";
            CurrentOperation = null;
            _shouldClearDisplay = true;
        }

        /// <summary>
        /// Performs backspace (deletes last digit)
        /// </summary>
        private void OnBackspacePressed()
        {
            try
            {
                if (DisplayValue != "0" && DisplayValue.Length > 1)
                {
                    DisplayValue = DisplayValue.Substring(0, DisplayValue.Length - 1);
                }
                else
                {
                    DisplayValue = "0";
                }
            }
            catch
            {
                DisplayValue = "0";
            }
        }

        /// <summary>
        /// Toggles the sign of the current number
        /// </summary>
        private void OnToggleSignPressed()
        {
            try
            {
                decimal value = decimal.Parse(DisplayValue);
                value = -value;
                DisplayValue = FormatNumber(value);
            }
            catch
            {
                DisplayValue = "Error";
            }
        }

        /// <summary>
        /// Calculates the percentage
        /// </summary>
        private void OnPercentagePressed()
        {
            try
            {
                decimal value = decimal.Parse(DisplayValue);
                if (_model.PreviousValue > 0)
                {
                    value = (_model.PreviousValue * value) / 100;
                }
                else
                {
                    value = value / 100;
                }
                DisplayValue = FormatNumber(value);
            }
            catch
            {
                DisplayValue = "Error";
            }
        }

        /// <summary>
        /// Formats a number for display
        /// </summary>
        private string FormatNumber(decimal value)
        {
            // Remove trailing zeros after decimal point
            string formatted = value.ToString("G29");
            return formatted;
        }
    }
}
