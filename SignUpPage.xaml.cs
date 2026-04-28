using ahma;
using Microsoft.Maui.Controls;
using System;
using System.IO;

namespace ahma
{
    public partial class SignUpPage : ContentPage
    {
        private readonly DatabaseHelper _databaseHelper;

        public SignUpPage()
        {
            InitializeComponent();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "cookwithahma.db3");
            _databaseHelper = new DatabaseHelper(dbPath);
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            var newUser = new User
            {
                Username = UsernameEntry.Text,
                Email = EmailEntry.Text,
                Password = PasswordEntry.Text
            };

            await _databaseHelper.RegisterUser(newUser);
            await DisplayAlert("Success", "Account created! Please log in.", "OK");
            await Navigation.PopAsync();
        }
    }
}
