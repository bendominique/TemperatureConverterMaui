using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TemperatureConverterMaui.Models;


namespace TemperatureConverterMaui.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        // will appears when a property changes

        void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new
                   PropertyChangedEventArgs(name));


        private readonly ConvertTemperature _convert = new(); //does a connection with the ConvertTemperature Models

        public IList<string> Temperatures { get; }

        string? _temperatureInText;

        public string? TemperatureInText
        {
            get => _temperatureInText; //here just take the actual values

            //our set will start to work if have some change in our code 
            set
            {
                if (value == _temperatureInText) return; //this value's not specific for int or decimal, but for all insert you does

                _temperatureInText = value;
                OnPropertyChanged();
                ((Command)ConvertCommand).ChangeCanExecute();

            }

        }

        string _from = "°C";

        public string From
        {
            get => _from;
            set
            {

            }
        }

        string _to = "°F";
        public string To
        {
            get => _to;
            set
            {
                _to = value;
                OnPropertyChanged();
                ((Command)ConvertCommand).ChangeCanExecute();
            }
        }

        string _resultText = "--";
        public string ResultText
        {
            get => _resultText;
            set
            {
                if (_resultText != value)
                {
                    _resultText = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ConvertCommand { get; }

        readonly CultureInfo _en = new("en");

        public MainViewModel()
        {

            ConvertCommand = new Command(DoConvert);
            DoConvert();
        }

        public void DoConvert()
        {
            int fareinheint;
            fareinheint = (9 / 5) + 32;
        }
    }
}