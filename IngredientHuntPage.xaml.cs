using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;

namespace ahma
{
    public partial class IngredientHuntPage : ContentPage
    {
        private string _correctRecipe = "Egg Fried Rice";
        private ObservableCollection<Ingredient> _ingredients;

        public IngredientHuntPage()
        {
            InitializeComponent();
            RecipeNameLabel.Text = $"Find ingredients for: {_correctRecipe}";

            _ingredients = new ObservableCollection<Ingredient>
            {
                new Ingredient { Name = "Rice", IsCorrect = true },
                new Ingredient { Name = "Eggs", IsCorrect = true },
                new Ingredient { Name = "Garlic", IsCorrect = true },
                new Ingredient { Name = "Onion", IsCorrect = true },
                new Ingredient { Name = "Flour", IsCorrect = false }, // Wrong ingredient
                new Ingredient { Name = "Tomato", IsCorrect = false } // Wrong ingredient
            };

            IngredientListView.ItemsSource = _ingredients;
        }

        private async void OnCheckAnswerClicked(object sender, EventArgs e)
        {
            bool allCorrect = true;

            foreach (var ingredient in _ingredients)
            {
                if (!ingredient.IsCorrect)
                {
                    allCorrect = false;
                    break;
                }
            }

            if (allCorrect)
            {
                await DisplayAlert("Success", "You found all the correct ingredients!", "OK");
            }
            else
            {
                await DisplayAlert("Try Again", "Some ingredients are incorrect.", "OK");
            }
        }
    }

    public class Ingredient
    {
        public string Name { get; set; }
        public bool IsCorrect { get; set; }
    }
}
