using System;

namespace MyModernApp.Models
{
    /// <summary>
    /// CalculatorModel contains the core business logic for calculator operations
    /// </summary>
    public class CalculatorModel
    {
        private decimal _previousValue = 0;
        private decimal _currentValue = 0;
        private string? _currentOperation = null;
        private bool _isNewNumber = true;

        public decimal CurrentValue
        {
            get => _currentValue;
            set => _currentValue = value;
        }

        public decimal PreviousValue
        {
            get => _previousValue;
            set => _previousValue = value;
        }

        public string? CurrentOperation
        {
            get => _currentOperation;
            set => _currentOperation = value;
        }

        public bool IsNewNumber
        {
            get => _isNewNumber;
            set => _isNewNumber = value;
        }

        /// <summary>
        /// Appends a digit to the current number
        /// </summary>
        public void AppendDigit(string digit)
        {
            if (_isNewNumber)
            {
                _currentValue = decimal.Parse(digit);
                _isNewNumber = false;
            }
            else
            {
                _currentValue = _currentValue * 10 + decimal.Parse(digit);
            }
        }

        /// <summary>
        /// Appends a decimal point to the current number
        /// </summary>
        public void AppendDecimal()
        {
            if (_isNewNumber)
            {
                _currentValue = 0;
                _isNewNumber = false;
            }
            // Decimal point is handled in the display logic
        }

        /// <summary>
        /// Sets the operation and stores the current value
        /// </summary>
        public void SetOperation(string operation)
        {
            if (!_isNewNumber)
            {
                _previousValue = _currentValue;
                _currentValue = 0;
                _isNewNumber = true;
            }
            _currentOperation = operation;
        }

        /// <summary>
        /// Performs the calculation based on the stored operation
        /// </summary>
        public void Calculate()
        {
            if (string.IsNullOrEmpty(_currentOperation))
                return;

            try
            {
                decimal result = _currentOperation switch
                {
                    "+" => _previousValue + _currentValue,
                    "-" => _previousValue - _currentValue,
                    "*" => _previousValue * _currentValue,
                    "/" => _currentValue != 0 ? _previousValue / _currentValue : throw new InvalidOperationException("Cannot divide by zero"),
                    _ => _currentValue
                };

                _currentValue = result;
                _previousValue = 0;
                _currentOperation = null;
                _isNewNumber = true;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
        }

        /// <summary>
        /// Clears all values and resets the calculator
        /// </summary>
        public void Clear()
        {
            _previousValue = 0;
            _currentValue = 0;
            _currentOperation = null;
            _isNewNumber = true;
        }

        /// <summary>
        /// Performs backspace operation (removes last digit)
        /// </summary>
        public void Backspace()
        {
            if (_currentValue != 0)
            {
                _currentValue = (decimal)Math.Floor((double)_currentValue / 10);
            }
        }

        /// <summary>
        /// Toggles the sign of the current number
        /// </summary>
        public void ToggleSign()
        {
            _currentValue = -_currentValue;
        }

        /// <summary>
        /// Calculates the percentage of the current number
        /// </summary>
        public void Percentage()
        {
            if (_previousValue > 0)
            {
                _currentValue = (_previousValue * _currentValue) / 100;
            }
        }
    }
}
