using MauiaApp1.Models;
using MauiApp1.Service;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
 
        public MainPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadData();
        }

        private async Task LoadData()
        {
            var response = await ApiService<Asset>.GetList("Assets/ativos");

            collection.ItemsSource = response;
        }
    }
}
