namespace style
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            ZarejestrujBtn.Clicked += Zarejestruj_Click;
            AnulujBtn.Clicked += Anuluj_Click;
        }

        private async void Zarejestruj_Click(object sender, EventArgs e)
        {
            string imie = ImieEntry.Text;
            string nazwisko = NazwiskoEntry.Text;
            string email = EmailEntry.Text;
            string haslo = HasloEntry.Text;

            await DisplayAlert(
                "Dane użytkownika",
                $"Imię: {imie}\nNazwisko: {nazwisko}\nEmail: {email}\nHasło: {haslo}",
                "OK");
        }

        private void Anuluj_Click(object sender, EventArgs e)
        {
            ImieEntry.Text = "";
            NazwiskoEntry.Text = "";
            EmailEntry.Text = "";
            HasloEntry.Text = "";
        }

    }
}
