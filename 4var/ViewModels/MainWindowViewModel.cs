using _4var.Models;

namespace _4var.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly PetrolCalculator _calculator = new();
        private decimal _distance;
        private decimal _consumption;
        private decimal _price;
        private string _error = "";
        //private decimal _amountPetrols = 0m;
        //private decimal _totalPrice = 0m;

        public MainWindowViewModel()
        {
            ValidateValues();
        }

        public decimal PetrolAmount => _calculator.CalculatePetrol(_distance, _consumption);

        public decimal TotalPrice => _calculator.FinalPrice(_price, _distance, _consumption);

        public decimal Distance
        {
            get => _distance;
            set
            {
                if (SetProperty(ref _distance, value))
                    NotifyAmountChange();
            }
        }

        public decimal Consumption
        {
            get => _consumption;
            set
            {
                if (SetProperty(ref _consumption, value))
                    NotifyAmountChange();
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (SetProperty(ref _price, value))
                    NotifyAmountChange();
            }
        }

        public string Error
        {
            get => _error;
            private set
            {
                SetProperty(ref _error, value);
            }
        }

        private void NotifyAmountChange()
        {
            if (ValidateValues())
            {
                OnPropertyChanged(nameof(TotalPrice));
                OnPropertyChanged(nameof(PetrolAmount));
            }
        }

        private bool ValidateValues()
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
            else if (_price < 0)
            {
                error = "Цена >= 0";
            }

            if (string.IsNullOrWhiteSpace(error))
            {
                Error = error;
                return false;
            }
            return true;
        }
    }
}
