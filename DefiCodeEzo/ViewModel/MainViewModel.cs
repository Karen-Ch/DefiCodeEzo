
using DefiCodeEzo.Model;
using DefiCodeEzo.Util.Command;
using System.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Globalization;


namespace DefiCodeEzo.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _calcul;
        private string _resultat;
        public ICommand CalculerCommand { get; set; }
        public ICommand EffacerCommand { get; }

        public string Calcul
        {
            get => _calcul;
            set
            {
                _calcul = value;
                OnPropertyChanged();
            }
        }
        public string Resultat
        {
            get => _resultat;
            set
            {

                if (double.TryParse(value, out double nombre))
                {
                    if (nombre % 1 == 0)
                    {
                        _resultat = nombre.ToString("0", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        _resultat = nombre.ToString("0.0##", CultureInfo.InvariantCulture);
                    }
                }
                else
                {
                    _resultat = value;
                }
                OnPropertyChanged(nameof(Resultat));
            }
        }
        public MainViewModel()
        {
            CalculerCommand = new RelayCommand(ExecuterCalcul);

            EffacerCommand = new RelayCommand(() =>
            {
                Calcul = string.Empty;
                Resultat = string.Empty;
            });
        }

        private void ExecuterCalcul()
        {
            var calculatrice = new Calculatrice(Calcul);
            Resultat = calculatrice.Traiter();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string nom = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nom));
        }
    }
}
