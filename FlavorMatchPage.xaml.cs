using System.Collections.ObjectModel;

namespace ahma;

public partial class FlavorMatchPage : ContentPage
{
    private Dish selectedDish;

    public ObservableCollection<Dish> Dishes { get; set; }
    public ObservableCollection<Seasoning> Seasonings { get; set; }

    public FlavorMatchPage()
    {
        InitializeComponent();

        Dishes = new ObservableCollection<Dish>
        {
            new Dish { DishName = "Spaghetti" },
            new Dish { DishName = "Grilled Chicken" },
            new Dish { DishName = "Salad" }
        };

        Seasonings = new ObservableCollection<Seasoning>
        {
            new Seasoning { SeasoningName = "Basil", DishMatch = "Spaghetti" },
            new Seasoning { SeasoningName = "Thyme", DishMatch = "Grilled Chicken" },
            new Seasoning { SeasoningName = "Lemon Zest", DishMatch = "Salad" }
        };

        BindingContext = this;
    }

    private void OnDishSelected(object sender, SelectionChangedEventArgs e)
    {
        selectedDish = e.CurrentSelection.FirstOrDefault() as Dish;
    }

    private void OnSeasoningSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedSeasoning = e.CurrentSelection.FirstOrDefault() as Seasoning;

        if (selectedDish != null && selectedSeasoning != null)
        {
            bool isMatch = selectedSeasoning.DishMatch == selectedDish.DishName;
            string message = isMatch ? "Correct Match!" : "Try Again!";

            DisplayAlert("Flavor Match", message, "OK");

            // Reset selection
            DishesCollectionView.SelectedItem = null;
            SeasoningsCollectionView.SelectedItem = null;
            selectedDish = null;
        }
    }
}

public class Dish
{
    public string DishName { get; set; }
}

public class Seasoning
{
    public string SeasoningName { get; set; }
    public string DishMatch { get; set; }
}
