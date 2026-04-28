namespace ahma;

public partial class CulinaryAdventurePage : ContentPage
{
    public CulinaryAdventurePage()
    {
        InitializeComponent();
    }
    private async void OnCuisineClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && !string.IsNullOrEmpty(btn.Text))
        {
            string country = btn.Text; 
            await Navigation.PushAsync(new CuisineListPage(country));
        }
    }
    
}
