using _4var.Commands;
using _4var.Models;
using System.Windows;

namespace _4var.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly PetrolCalculator _calculator = new();
        private decimal _distance = 0m;
        private decimal _consumption = 0m;
        private decimal _price = 0m;
        private string _error = "";
        private decimal _petrolAmount = 0m;
        private decimal _totalPrice = 0m;

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainWindowViewModel()
        {
            ValidatePrice();
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0);
        }

        public decimal PetrolAmount
        {
            get => _petrolAmount;
            set
            {
                SetProperty(ref _petrolAmount, value);
                CopyCommand.RaiseCanExecuteChanged();
            }
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            set
            {
                SetProperty(ref _totalPrice, value);
                CopyCommand.RaiseCanExecuteChanged();
            }            
        }

        public decimal Distance
        {
            get => _distance;
            set => SetProperty(ref _distance, value);
        }

        public decimal Consumption
        {
            get => _consumption;
            set => SetProperty(ref _consumption, value);
        }

        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value);
        }

        private bool ValidatePetrol()
        {
            string error = "";

            if (_distance <= 0)
            {
                error = "Расстояние > 0";
            }
            else if (_consumption <= 0)
            {
                error = "Расход > 0";
            }

            Error = error;

            return string.IsNullOrWhiteSpace(error);
        }

        private bool ValidatePrice()
        {
            string error = "";

            if (ValidatePetrol())
            {
                if (_price < 0)
                {
                    error = "Цена >= 0";
                }
            }

            Error = error;

            return string.IsNullOrWhiteSpace(error);
        }

        private void Calculate()
        {
            if (ValidatePetrol())
            {
                PetrolAmount = _calculator.CalculatePetrol(_distance, _consumption);
                TotalPrice = ValidatePrice() ? _calculator.FinalPrice(_price, _distance, _consumption) : 0m;
            }
            else
            {
                TotalPrice = 0m;
                PetrolAmount = 0m;
            }
        }
        private void Reset()
        {
            Price = 0m;
            Distance = 0m;
            Consumption = 0m;
            TotalPrice = 0m;
            PetrolAmount = 0m;
        }
        private void Copy()
        {
            Clipboard.SetText(TotalPrice.ToString());
        }
    }
}
