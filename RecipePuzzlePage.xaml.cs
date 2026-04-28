using System.Collections.ObjectModel;

namespace ahma

{
    public partial class RecipePuzzlePage : ContentPage
    {
        public ObservableCollection<RecipeStep> RecipeSteps { get; set; }

        public RecipePuzzlePage()
        {
            InitializeComponent();

            RecipeSteps = new ObservableCollection<RecipeStep>
        {
            new RecipeStep { StepText = "Preheat the oven to 350°F." },
            new RecipeStep { StepText = "Mix the flour and sugar together." },
            new RecipeStep { StepText = "Add eggs and stir." },
            new RecipeStep { StepText = "Bake for 25 minutes." }
        };

            BindingContext = this;
        }

        private void MoveStepUp(object sender, EventArgs e)
        {
            var step = (sender as Button)?.CommandParameter as RecipeStep;
            var index = RecipeSteps.IndexOf(step);
            if (index > 0)
            {
                RecipeSteps.Move(index, index - 1);
            }
        }

        private void MoveStepDown(object sender, EventArgs e)
        {
            var step = (sender as Button)?.CommandParameter as RecipeStep;
            var index = RecipeSteps.IndexOf(step);
            if (index < RecipeSteps.Count - 1)
            {
                RecipeSteps.Move(index, index + 1);
            }
        }
    }

    public class RecipeStep
    {
        public string StepText { get; set; }
    }
}
