using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using HelpDesk_ai.Data;
using HelpDesk_ai.Domain;
using HelpDesk_ai.Services;
using HelpDesk_ai.ViewModels;

namespace HelpDesk_ai
{
    public partial class App : System.Windows.Application
    {
        static void LogCrash(string source, Exception? ex)
        {
            var msg = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {source}\n{ex}\n\n";
            try
            {
                var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HelpDesk_ai");
                Directory.CreateDirectory(folder);
                File.AppendAllText(Path.Combine(folder, "crash.log"), msg);
            }
            catch { }
            MessageBox.Show(ex?.ToString() ?? "Bilinmeyen hata", $"Hata ({source})");
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DispatcherUnhandledException += (sender, args) =>
            {
                LogCrash("UI", args.Exception);
                args.Handled = true;
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                LogCrash("AppDomain", args.ExceptionObject as Exception);
            };
            TaskScheduler.UnobservedTaskException += (sender, args) =>
            {
                LogCrash("Task", args.Exception);
                args.SetObserved();
            };

            var s = new ServiceCollection();
            s.AddSingleton<AppDbContext>();
            s.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
            s.AddSingleton<ITicketService, TicketService>();
            s.AddSingleton<ITicketHistoryService, TicketHistoryService>();
            s.AddSingleton<ICommentService, CommentService>();
            s.AddSingleton<IUserService, UserService>();
            s.AddSingleton<ICategoryService, CategoryService>();
            s.AddSingleton<IReportService, ReportService>();
            s.AddSingleton<Session>();
            s.AddSingleton<MainViewModel>();
            s.AddTransient<LoginViewModel>();
            s.AddTransient<DashboardViewModel>();
            s.AddTransient<TicketsViewModel>();
            s.AddTransient<NewTicketViewModel>();
            s.AddTransient<CategoriesViewModel>();
            s.AddTransient<ReportsViewModel>();
            var p = s.BuildServiceProvider();
            Seeder.Seed(p.GetRequiredService<AppDbContext>());
            new MainWindow { DataContext = p.GetRequiredService<MainViewModel>() }.Show();
        }
    }
}