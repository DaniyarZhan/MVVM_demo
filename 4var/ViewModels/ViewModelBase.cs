using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _4var.ViewModels
{
    internal class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T oldValue, T newValue, [CallerMemberName] string? property = null)
        {
            //Без изменений
            if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
                return false;

            //Изменение
            oldValue = newValue;
            OnPropertyChanged(property);
            return true;
        }

        protected void OnPropertyChanged(string? propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
