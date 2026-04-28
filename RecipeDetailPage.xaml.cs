using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.Media;
using System;
using System.Threading.Tasks;
using ahma;

namespace ahma
{
    public partial class RecipeDetailPage : ContentPage
    {
        private Recipe _recipe;

        public RecipeDetailPage(Recipe recipe)
        {
            InitializeComponent();
            _recipe = recipe;
            BindingContext = _recipe;
        }

        private async void OnCookNowClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Cooking Mode", "Step-by-step cooking mode coming soon!", "OK");
        }

        // add text to speech feature
        private async void OnReadStepsClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_recipe.Steps))
            {
                await TextToSpeech.SpeakAsync(_recipe.Steps);
            }
        }
    }
}
