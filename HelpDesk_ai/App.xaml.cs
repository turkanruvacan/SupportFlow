using System.Windows;
using HelpDesk_ai.Data;

namespace HelpDesk_ai
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static AppServices? _services;

        public static AppServices Services =>
            _services ?? throw new InvalidOperationException(
                "Application services have not been initialized.");

        protected override void OnStartup(StartupEventArgs e)
        {
            if (_services is null)
            {
                var services = new AppServices();

                SeedData.Initialize(
                    services.UserService,
                    services.CategoryService);

                _services = services;
            }

            base.OnStartup(e);
        }
    }
}
