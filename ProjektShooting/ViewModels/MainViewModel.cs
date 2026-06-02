using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ProjektShooting.Models;
using ProjektShooting.Data;

namespace ProjektShooting.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _databaseService;

        public ObservableCollection<Trening> Treningi { get; set; } = new ObservableCollection<Trening>();

        private int _czasTrwania = 60;
        public int CzasTrwania { get => _czasTrwania; set { _czasTrwania = value; OnPropertyChanged(); } }

        private int _oddaneRzuty;
        public int OddaneRzuty { get => _oddaneRzuty; set { _oddaneRzuty = value; OnPropertyChanged(); } }

        private int _trafioneRzuty;
        public int TrafioneRzuty { get => _trafioneRzuty; set { _trafioneRzuty = value; OnPropertyChanged(); } }

        public List<string> DostępneTypy { get; set; } = new List<string> { "Mieszany", "Rzuty wolne", "Za 3 punkty", "Półdystans", "Mecz" };

        private string _wybranyTyp = "Mieszany";
        public string WybranyTyp { get => _wybranyTyp; set { _wybranyTyp = value; OnPropertyChanged(); } }

        private double _globalnaSkutecznosc;
        public double GlobalnaSkutecznosc { get => _globalnaSkutecznosc; set { _globalnaSkutecznosc = value; OnPropertyChanged(); } }

        public ICommand DodajTreningCommand { get; set; }
        public ICommand WyczyscHistorieCommand { get; set; }
        public ICommand UsunTreningCommand { get; set; } 

        public MainViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            DodajTreningCommand = new Command(async () => await ZapiszTreningZFormularza());
            UsunTreningCommand = new Command<Trening>(async (trening) => await UsunZBazy(trening));

            Task.Run(async () => await WczytajTreningi());
            WyczyscHistorieCommand = new Command(async () => await WyczyscWszystko());
        }

        private async Task ZapiszTreningZFormularza()
        {
            if (TrafioneRzuty > OddaneRzuty || OddaneRzuty == 0) return;

            var nowyTrening = new Trening
            {
                Data = DateTime.Now,
                CzasTrwania = this.CzasTrwania,
                OddaneRzuty = this.OddaneRzuty,
                TrafioneRzuty = this.TrafioneRzuty,
                TypTreningu = this.WybranyTyp 
            };

            await _databaseService.ZapiszTreningAsync(nowyTrening);
            await WczytajTreningi();

            OddaneRzuty = 0; TrafioneRzuty = 0;
        }

        private async Task UsunZBazy(Trening treningDoUsuniecia)
        {
            await _databaseService.UsunTreningAsync(treningDoUsuniecia);
            await WczytajTreningi(); 
        }
        private async Task WyczyscWszystko()
        {
            bool odpowiedz = await Application.Current.MainPage.DisplayAlert(
                "Ostrzeżenie",
                "Czy na pewno chcesz usunąć całą historię treningów? Tej operacji nie można cofnąć.",
                "Tak, usuń",
                "Anuluj");

            if (odpowiedz)
            {
                await _databaseService.WyczyscBazeAsync(); 
                await WczytajTreningi(); 
            }
        }
        private async Task WczytajTreningi()
        {
            var lista = await _databaseService.PobierzTreningiAsync();
            lista = lista.OrderByDescending(t => t.Data).ToList();

            int sumaOddanych = lista.Sum(t => t.OddaneRzuty);
            int sumaTrafionych = lista.Sum(t => t.TrafioneRzuty);

            if (sumaOddanych > 0)
                GlobalnaSkutecznosc = Math.Round((double)sumaTrafionych / sumaOddanych * 100, 1);
            else
                GlobalnaSkutecznosc = 0;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Treningi.Clear();
                foreach (var trening in lista)
                    Treningi.Add(trening);
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}