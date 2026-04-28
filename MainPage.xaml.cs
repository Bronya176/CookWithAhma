using Microsoft.Maui.Controls;
using System;
using System.IO;
using ahma;

namespace ahma
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseHelper _databaseHelper;

        public MainPage()
        {
            InitializeComponent();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "cookwithahma.db3");
            _databaseHelper = new DatabaseHelper(dbPath);
        }
             private async void OnLoginClicked(object sender, EventArgs e)
        {
            var user = await _databaseHelper.LoginUser(EmailEntry.Text, PasswordEntry.Text);
            if (user != null)
            {
                await DisplayAlert("Success", $"Welcome {user.Username}!", "OK");
                await Navigation.PushAsync(new HomePage());
            }
            else
            {
                await DisplayAlert("Error", "Invalid email or password", "Try Again");
            }
        }

       private async void OnSignUpClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }

        private async void OnRecipePageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("RecipePage");
        }

        private async void OnRecipeSelected(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("RecipeDetailPage");
        }


    }
}
