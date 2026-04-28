namespace ahma
{
    public partial class ActivitiesPage : ContentPage
    {
        public ActivitiesPage()
        {
            InitializeComponent();
        }

        private async void OnIngredientHuntClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ActivityDetailPage(
                "Ingredient Hunt",
                "Find ingredients in your kitchen for a surprise recipe!",
                async () => await Navigation.PushAsync(new IngredientHuntPage())
            ));
        }

        private async void OnRecipePuzzleClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ActivityDetailPage(
                "Recipe Puzzle",
                "Rearrange scrambled recipe steps correctly!",
                async () => await Navigation.PushAsync(new RecipePuzzlePage())
            ));
        }

        private async void OnFlavorMatchClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ActivityDetailPage(
                "Flavor Match",
                "Match ingredients with their perfect flavor pairs!",
                async () => await Navigation.PushAsync(new FlavorMatchPage())
            ));
        }
        private async void OnCulinaryAdventureClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ActivityDetailPage(
                "Culinary Adventure",
                "Discover other cuisines from around the world!",
                async () => await Navigation.PushAsync(new CulinaryAdventurePage())
                ));
        }

    }
}
