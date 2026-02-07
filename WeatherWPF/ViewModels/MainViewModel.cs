using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WeatherWPF.Commands;
using WeatherWPF.Models;
using WeatherWPF.Services;

namespace WeatherWPF.ViewModels
{
    public class MainViewModel:INotifyPropertyChanged
    {

        private readonly CurrencyService _currencyService = new CurrencyService();

        public ObservableCollection<string> Currencies { get; set; } = new ObservableCollection<string>();



        public RelayCommand ConvertCommand { get; set; }

        private string _fromCurrency;
        public string FromCurrency
        {
            get => _fromCurrency;
            set
            {
                _fromCurrency = value;
                OnPropertyChanged();
                ConvertCommand.RaiseCanExecuteChanged();
            }
        }



        private string _toCurrency;
        public string ToCurrency
        {
            get => _toCurrency;
            set
            {
                _toCurrency = value;
                OnPropertyChanged();
                ConvertCommand.RaiseCanExecuteChanged();
            }
        }

        private decimal _fromAmount;
        public decimal FromAmount
        { get => _fromAmount; set { _fromAmount = value; OnPropertyChanged(); } }


        private string _fromAmountText;
        public string FromAmountText
        {
            get => _fromAmountText;
            set
            {
                _fromAmountText = value;
                OnPropertyChanged();
                ConvertCommand.RaiseCanExecuteChanged();
            }
        }

        private string _resultText;
        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        private Dictionary<string, decimal> _rates = new Dictionary<string, decimal>();

        public MainViewModel() 
        {

            ConvertCommand= new RelayCommand(p=> ConvertCommandExecute());


            _ = LoadCurrenciesAsync();

           
        }


        private async Task LoadCurrenciesAsync()
        {
            _rates = await _currencyService.GetRatesAsync();

            App.Current.Dispatcher.Invoke(() =>
            {
                Currencies.Clear();
                foreach (var code in _rates.Keys)
                    Currencies.Add(code);
            });

            if (Currencies.Count >= 2)
            {
                FromCurrency = "USD";
                ToCurrency = "EUR";
            }

            MessageBox.Show($"Валют загружено: {_rates.Count}");
        }


        private void ConvertCommandExecute()
        {

            if (!decimal.TryParse(FromAmountText, out decimal amount))
            {
                ResultText = "Ошибка суммы";
                return;
            }

            if (!_rates.ContainsKey(FromCurrency) || !_rates.ContainsKey(ToCurrency))
            {
                ResultText = "Нет курса валют";
                return;
            }

            decimal rateFrom = _rates[FromCurrency];
            decimal rateTo = _rates[ToCurrency];

            decimal result = amount / rateFrom * rateTo;
            ResultText = result.ToString("0.##");
        }

   
        //private bool CanConvert()
        //{
        //    return _rates.Count > 0 &&
        //           decimal.TryParse(FromAmountText, out decimal amount) &&
        //           amount > 0 &&
        //           !string.IsNullOrEmpty(FromCurrency) &&
        //           !string.IsNullOrEmpty(ToCurrency);
        //}







        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    }
}
