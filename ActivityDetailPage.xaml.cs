namespace ahma;

public partial class ActivityDetailPage : ContentPage
{
    private readonly Func<Task> _startActivityCallback;

    public ActivityDetailPage(string title, string description, Func<Task> startActivityCallback)
    {
        InitializeComponent();

        TitleLabel.Text = title;
        DescriptionLabel.Text = description;
        _startActivityCallback = startActivityCallback;
    }

    private async void OnStartActivityClicked(object sender, EventArgs e)
    {
        if (_startActivityCallback != null)
        {
            await _startActivityCallback.Invoke();
        }
    }
}
