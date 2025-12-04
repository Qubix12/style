namespace zadanie_3
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            AddToCartButton.Clicked += AddToCart_Click;
            SeeMoreButton.Clicked += SeeMore_Click;
            DeleteButton.Clicked += Delete_Click;
        }

        private async void AddToCart_Click(object sender, EventArgs e)
        {
            await DisplayAlert("Koszyk", "Produkt został dodany do koszyka.", "OK");
        }

        private async void SeeMore_Click(object sender, EventArgs e)
        {
            await DisplayAlert("Informacja", "Więcej informacji wkrótce!", "OK");
        }

        private async void Delete_Click(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Usuwanie", "Czy na pewno chcesz usunąć ten produkt?", "Tak", "Nie");

            if (confirm)
            {
                await DisplayAlert("Usunięto", "Produkt został usunięty.", "OK");
            }
        }
    }
}
