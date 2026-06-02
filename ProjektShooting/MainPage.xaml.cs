using ProjektShooting.ViewModels;

namespace ProjektShooting
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel; 
        }
    }
}