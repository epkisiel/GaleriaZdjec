namespace GaleriaZdjec
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnImageClicked(object sender, TappedEventArgs e)
        {
            DisplayAlert("Kliknięto obraz","","Zamknj");
        }
    }
}
