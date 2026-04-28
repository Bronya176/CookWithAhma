using Microsoft.Extensions.DependencyInjection;

namespace ahma
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }

        [Obsolete]
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            Services = serviceProvider; 

            // MainPage will be the 1st screen
            MainPage = new NavigationPage(new MainPage());
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
          //  return new Window(new AppShell());
        //}
    }
}