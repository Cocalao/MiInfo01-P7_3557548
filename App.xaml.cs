using Microsoft.Extensions.DependencyInjection;

namespace Ej01_3557548
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}