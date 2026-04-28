namespace ahma;

public partial class CuisineListPage : ContentPage
{
    public string PageTitle { get; set; }
    public List<string> Cuisines { get; set; }

    public CuisineListPage(string country)
    {
        InitializeComponent();

        PageTitle = $"{country} Cuisine";

        // 4 examples of dishes for each country 
        Cuisines = country switch
        {
            "Japanese" => new List<string> { "Sushi", "Ramen", "Tempura", "Okonomiyaki" },
            "Mexican" => new List<string> { "Tacos", "Guacamole", "Enchiladas", "Churros" },
            "Korean" => new List<string> { "Kimchi", "Bibimbap", "Tteokbokki", "Bulgogi" },
            "Italian" => new List<string> { "Pizza", "Spaghetti", "Lasagna", "Tiramisu" },
            _ => new List<string>()
        };

        BindingContext = this;
    }
}
