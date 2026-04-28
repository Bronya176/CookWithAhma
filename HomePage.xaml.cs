using Microsoft.Maui.Controls;
using System;

namespace ahma
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void OnViewRecipesClicked(object sender, EventArgs e)
        {
            var recipePage = App.Services.GetService<RecipePage>();
            await Navigation.PushAsync(recipePage);
        }
        private async void OnFunActivitiesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ActivitiesPage());
        }
    }
}
