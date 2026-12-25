using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using HelpDesk_ai.Domain;
using HelpDesk_ai.Services;

namespace HelpDesk_ai.ViewModels
{
    public class Session { public User? User { get; set; } }

    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void Changed(string name = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        readonly Action<object?> run;
        public RelayCommand(Action<object?> run) { this.run = run; }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? p) => true;
        public void Execute(object? p)
        {
            try { run(p); }
            catch (Exception e) { MessageBox.Show(e.Message, "Uyarı"); }
        }
    }

    public class MainViewModel : ViewModelBase
    {
        readonly IServiceProvider provider;
        readonly Session session;
        public MainViewModel(IServiceProvider provider, Session session)
        {
            this.provider = provider; this.session = session;
            Page = Get<LoginViewModel>();
        }
        public ViewModelBase Page { get; private set; }
        public Visibility MenuVisibility => Show(session.User != null);
        public Visibility StaffVisibility => Show(session.User?.Role != UserRole.Employee);
        public Visibility AdminVisibility => Show(session.User?.Role == UserRole.Admin);
        static Visibility Show(bool b) => b ? Visibility.Visible : Visibility.Collapsed;
        T Get<T>() where T : class => (T)provider.GetService(typeof(T))!;
        public ICommand GoCommand => new RelayCommand(p => Go((string)p!));
        public void Go(string key)
        {
            if (key == "Logout") session.User = null;
            Page = key switch
            {
                "Dashboard" => Get<DashboardViewModel>(),
                "All" => Get<TicketsViewModel>(),
                "Mine" => Get<TicketsViewModel>().OnlyMine(),
                "New" => Get<NewTicketViewModel>(),
                "Categories" => Get<CategoriesViewModel>(),
                "Reports" => Get<ReportsViewModel>(),
                _ => Get<LoginViewModel>()
            };
            Changed();
        }
    }

    public class LoginViewModel : ViewModelBase
    {
        readonly IUserService users;
        readonly Session session;
        readonly IServiceProvider provider;
        public LoginViewModel(IUserService users, Session session, IServiceProvider provider)
        {
            this.users = users; this.session = session; this.provider = provider;
        }
        public string Email { get; set; } = "";
        public ICommand LoginCommand => new RelayCommand(p =>
        {
            var box = (PasswordBox)p!;
            session.User = users.Login(Email, box.Password);
            ((MainViewModel)provider.GetService(typeof(MainViewModel))!).Go("Dashboard");
        });
    }

    public class DashboardViewModel : ViewModelBase
    {
        public string Summary { get; }
        public DashboardViewModel(ITicketService tickets, IReportService reports, Session session)
        {
            Summary = reports.Summary(tickets.Search(session.User!));
        }
    }

    public class TicketsViewModel : ViewModelBase
    {
        readonly ITicketService tickets;
        readonly ICommentService comments;
        readonly Session session;
        bool mine, oldest;
        string text = "", status = "Tüm durumlar", priority = "Tüm öncelikler";
        Category? category;
        Ticket? selected;
        public TicketsViewModel(ITicketService tickets, ICommentService comments, IUserService users, ICategoryService categories, Session session)
        {
            this.tickets = tickets; this.comments = comments; this.session = session;
            Agents = users.Agents();
            CategoryFilters = categories.GetAll();
            CategoryFilters.Insert(0, new Category { Name = "Tüm kategoriler" });
        }
        public TicketsViewModel OnlyMine() { mine = true; return this; }
        public string Text { get => text; set { text = value; Changed(nameof(Tickets)); } }
        public string Status { get => status; set { status = value; Changed(nameof(Tickets)); } }
        public string Priority { get => priority; set { priority = value; Changed(nameof(Tickets)); } }
        public bool OldestFirst { get => oldest; set { oldest = value; Changed(nameof(Tickets)); } }
        public Category? Category { get => category; set { category = value; Changed(nameof(Tickets)); } }
        public List<string> Statuses { get; } = new List<string>(Enum.GetNames<TicketStatus>().Prepend("Tüm durumlar"));
        public List<string> PriorityFilters { get; } = new List<string>(Enum.GetNames<TicketPriority>().Prepend("Tüm öncelikler"));
        public List<Category> CategoryFilters { get; }
        public List<User> Agents { get; }
        public List<Ticket> Tickets => tickets.Search(session.User!, new TicketFilter(text,
            Enum.TryParse<TicketStatus>(status, out var s) ? s : null,
            Enum.TryParse<TicketPriority>(priority, out var p) ? p : null,
            category is { Id: > 0 } ? category.Id : null, mine, oldest));

        public Ticket? Selected
        {
            get => selected;
            set
            {
                if (ReferenceEquals(selected, value)) return;
                selected = value;
                if (selected != null)
                {
                    Agent = Agents.FirstOrDefault(a => a.Id == selected.AssignedAgentId);
                    NewPriority = selected.Priority;
                    Changed(nameof(Agent));
                    Changed(nameof(NewPriority));
                }
                Changed(nameof(Selected));
            }
        }

        public Visibility StaffVisibility => session.User!.Role == UserRole.Employee ? Visibility.Collapsed : Visibility.Visible;
        public User? Agent { get; set; }
        public TicketPriority[] Priorities { get; } = Enum.GetValues<TicketPriority>();
        public TicketPriority NewPriority { get; set; }
        public string CommentText { get; set; } = "";

        public ICommand AssignCommand => Act(id => tickets.Assign(session.User!, id, Agent?.Id ?? 0));
        public ICommand AdvanceCommand => Act(id => tickets.Advance(session.User!, id));
        public ICommand PriorityCommand => Act(id => tickets.ChangePriority(session.User!, id, NewPriority));
        public ICommand CommentCommand => Act(id =>
        {
            comments.Add(session.User!, id, CommentText);
            CommentText = "";
            Changed(nameof(CommentText));
        });

        ICommand Act(Action<int> action) => new RelayCommand(_ =>
        {
            var currentId = selected?.Id ?? throw new ValidationException("Önce bir talep seçin.");
            action(currentId);
            Changed(nameof(Tickets));
            selected = null;
            Selected = Tickets.FirstOrDefault(x => x.Id == currentId);
        });
    }

    public class NewTicketViewModel : ViewModelBase
    {
        readonly ITicketService tickets;
        readonly Session session;
        string description = "";
        public NewTicketViewModel(ITicketService tickets, ICategoryService categories, Session session)
        {
            this.tickets = tickets; this.session = session;
            Categories = categories.GetAll();
        }
        public string Title { get; set; } = "";
        public string Description { get => description; set { description = value; Changed(nameof(Suggestion)); } }
        public string Suggestion => SmartRouting.Suggest(description);
        public List<Category> Categories { get; }
        public Category? Category { get; set; }
        public TicketPriority[] Priorities { get; } = Enum.GetValues<TicketPriority>();
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public ICommand CreateCommand => new RelayCommand(_ =>
        {
            tickets.Create(session.User!, Title, Description, Category?.Id ?? 0, Priority);
            Title = description = "";
            Changed();
            MessageBox.Show("Talep oluşturuldu.");
        });
    }

    public class CategoriesViewModel : ViewModelBase
    {
        readonly ICategoryService service;
        readonly Session session;
        Category? selected;
        public CategoriesViewModel(ICategoryService service, Session session) { this.service = service; this.session = session; }
        public List<Category> Categories => service.GetAll();
        public Category? Selected
        {
            get => selected;
            set { selected = value; Name = value?.Name ?? ""; Changed(nameof(Selected)); Changed(nameof(Name)); }
        }
        public string Name { get; set; } = "";
        public ICommand AddCommand => Do(() => service.Save(session.User!, null, Name));
        public ICommand UpdateCommand => Do(() => service.Save(session.User!, Need(), Name));
        public ICommand DeleteCommand => Do(() => service.Delete(session.User!, Need()));
        Category Need() => selected ?? throw new ValidationException("Önce kategori seçin.");
        ICommand Do(Action a) => new RelayCommand(_ => { a(); selected = null; Name = ""; Changed(); });
    }

    public class ReportsViewModel : ViewModelBase
    {
        readonly IReportService reports;
        readonly Session session;
        DateTime? from, to;
        public ReportsViewModel(IReportService reports, Session session) { this.reports = reports; this.session = session; }
        public DateTime? From { get => from; set { from = value; Changed(); } }
        public DateTime? To { get => to; set { to = value; Changed(); } }
        List<Ticket> Items => reports.GetTickets(session.User!, from, to);
        public string Summary => reports.Summary(Items);
        public string Details => reports.Details(Items);
        public ICommand ExportCommand => new RelayCommand(_ =>
        {
            var d = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "rapor.csv" };
            if (d.ShowDialog() == true) File.WriteAllText(d.FileName, reports.Csv(Items), Encoding.UTF8);
        });
    }
}