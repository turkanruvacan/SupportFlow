using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using HelpDesk_ai.Domain;

namespace HelpDesk_ai.Services
{
    public static class Passwords
    {
        static byte[] Derive(string p, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(p, salt, 100_000, HashAlgorithmName.SHA256, 32);
        public static string Hash(string p)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(Derive(p, salt));
        }
        public static bool Verify(string p, string hash)
        {
            var x = hash.Split(':');
            return CryptographicOperations.FixedTimeEquals(Derive(p, Convert.FromBase64String(x[0])), Convert.FromBase64String(x[1]));
        }
    }

    public class TicketHistoryService : ITicketHistoryService
    {
        public void Log(Ticket t, User u, string action)
        {
            t.UpdatedAt = DateTime.Now;
            t.History.Add(new TicketHistory { Action = $"{t.UpdatedAt:dd.MM HH:mm} {u.FullName}: {action}" });
        }
    }

    public class TicketService : ITicketService
    {
        readonly IRepository<Ticket> tickets;
        readonly IRepository<User> users;
        readonly IRepository<Category> categories;
        readonly ITicketHistoryService history;
        public TicketService(IRepository<Ticket> tickets, IRepository<User> users,
            IRepository<Category> categories, ITicketHistoryService history)
        {
            this.tickets = tickets; this.users = users; this.categories = categories; this.history = history;
        }
        public List<Ticket> Search(User user, TicketFilter? filter = null)
        {
            var f = filter ?? new TicketFilter();
            var list = tickets.Query().ToList()
                .Where(t => (user.Role != UserRole.Employee && !f.Mine) || t.CreatedById == user.Id)
                .Where(t => f.Status == null || t.Status == f.Status)
                .Where(t => f.Priority == null || t.Priority == f.Priority)
                .Where(t => f.CategoryId == null || t.CategoryId == f.CategoryId)
                .Where(t => t.Title.Contains(f.Text, StringComparison.CurrentCultureIgnoreCase) || t.Id.ToString() == f.Text);
            return (f.OldestFirst ? list.OrderBy(t => t.CreatedAt) : list.OrderByDescending(t => t.CreatedAt)).ToList();
        }
        public void Create(User user, string title, string description, int categoryId, TicketPriority priority)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ValidationException("Başlık boş olamaz.");
            if (string.IsNullOrWhiteSpace(description)) throw new ValidationException("Açıklama boş olamaz.");
            if (!categories.Query().Any(c => c.Id == categoryId)) throw new ValidationException("Kategori seçin.");
            var t = new Ticket { Title = title.Trim(), Description = description.Trim(), CategoryId = categoryId, CreatedById = user.Id, Priority = priority };
            history.Log(t, user, "Talep oluşturuldu");
            tickets.Add(t);
            tickets.Save();
        }
        public void Assign(User user, int ticketId, int agentId)
        {
            var t = Editable(user, ticketId);
            var agent = users.Query().FirstOrDefault(u => u.Id == agentId) ?? throw new UserNotFoundException();
            if (agent.Role != UserRole.SupportAgent) throw new InvalidUserRoleException();
            if (t.Status == TicketStatus.Resolved) throw new InvalidTicketStatusException("Çözülen talep atanamaz.");
            t.AssignedAgentId = agent.Id;
            t.AssignedAgent = agent;
            if (t.Status == TicketStatus.Open) t.Status = TicketStatus.Assigned;
            history.Log(t, user, $"{agent.FullName} atandı");
            tickets.Save();
        }
        public void Advance(User user, int ticketId)
        {
            var t = Editable(user, ticketId);
            if (t.Status == TicketStatus.Open) throw new InvalidTicketStatusException("Önce personel atanmalı.");
            if (t.Status >= TicketStatus.Closed) throw new InvalidTicketStatusException("Talep zaten kapalı.");
            var old = t.Status;
            t.Status = old + 1;
            if (t.Status == TicketStatus.Resolved) t.ResolvedAt = DateTime.Now;
            history.Log(t, user, $"Durum: {old} -> {t.Status}");
            tickets.Save();
        }
        public void ChangePriority(User user, int ticketId, TicketPriority priority)
        {
            var t = Editable(user, ticketId);
            history.Log(t, user, $"Öncelik: {t.Priority} -> {priority}");
            t.Priority = priority;
            tickets.Save();
        }
        Ticket Editable(User user, int id)
        {
            if (user.Role == UserRole.Employee) throw new UnauthorizedOperationException();
            var t = tickets.Query().FirstOrDefault(x => x.Id == id) ?? throw new TicketNotFoundException();
            if (t.Status == TicketStatus.Closed) throw new InvalidTicketStatusException("Kapalı talep değiştirilemez.");
            return t;
        }
    }

    public class CommentService : ICommentService
    {
        readonly IRepository<Ticket> tickets;
        public CommentService(IRepository<Ticket> tickets) { this.tickets = tickets; }
        public void Add(User user, int ticketId, string content)
        {
            var t = tickets.Query().FirstOrDefault(x => x.Id == ticketId) ?? throw new TicketNotFoundException();
            if (user.Role == UserRole.Employee && t.CreatedById != user.Id) throw new UnauthorizedOperationException();
            if (string.IsNullOrWhiteSpace(content)) throw new ValidationException("Yorum boş olamaz.");
            t.Comments.Add(new TicketComment { Content = $"{user.FullName}: {content.Trim()}" });
            tickets.Save();
        }
    }

    public class UserService : IUserService
    {
        readonly IRepository<User> users;
        public UserService(IRepository<User> users) { this.users = users; }
        public User Login(string email, string password)
        {
            var mail = email.Trim().ToLowerInvariant();
            var u = users.Query().FirstOrDefault(x => x.Email == mail);
            if (u == null || !Passwords.Verify(password, u.PasswordHash)) throw new ValidationException("E-posta veya parola hatalı.");
            return u;
        }
        public List<User> Agents() => users.Query().ToList().Where(u => u.Role == UserRole.SupportAgent).ToList();
    }

    public class CategoryService : ICategoryService
    {
        readonly IRepository<Category> categories;
        readonly IRepository<Ticket> tickets;
        public CategoryService(IRepository<Category> categories, IRepository<Ticket> tickets)
        {
            this.categories = categories; this.tickets = tickets;
        }
        public List<Category> GetAll() => categories.Query().OrderBy(c => c.Name).ToList();
        public void Save(User user, Category? category, string name)
        {
            Check(user);
            name = name.Trim();
            if (name == "") throw new ValidationException("Kategori adı boş olamaz.");
            if (GetAll().Any(c => c.Id != category?.Id && c.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase)))
                throw new ValidationException("Bu kategori zaten var.");
            if (category == null) categories.Add(new Category { Name = name });
            else category.Name = name;
            categories.Save();
        }
        public void Delete(User user, Category category)
        {
            Check(user);
            if (tickets.Query().Any(t => t.CategoryId == category.Id)) throw new ValidationException("Talebi olan kategori silinemez.");
            categories.Remove(category);
            categories.Save();
        }
        static void Check(User u) { if (u.Role != UserRole.Admin) throw new UnauthorizedOperationException(); }
    }

    public class ReportService : IReportService
    {
        readonly ITicketService tickets;
        public ReportService(ITicketService tickets) { this.tickets = tickets; }
        static bool Done(Ticket t) => t.Status >= TicketStatus.Resolved;
        static string Lines(IEnumerable<string> x) => string.Join("\n", x);
        public List<Ticket> GetTickets(User user, DateTime? from, DateTime? to)
        {
            if (user.Role != UserRole.Admin) throw new UnauthorizedOperationException();
            return tickets.Search(user).Where(t => (from == null || t.CreatedAt.Date >= from) && (to == null || t.CreatedAt.Date <= to)).ToList();
        }
        public string Summary(List<Ticket> list)
        {
            var hours = list.Where(t => t.ResolvedAt != null).Select(t => (t.ResolvedAt!.Value - t.CreatedAt).TotalHours).DefaultIfEmpty(0).Average();
            var rate = list.Count == 0 ? 0 : 100 * list.Count(Done) / list.Count;
            return $"Toplam: {list.Count}\nAçık: {list.Count(t => t.Status == TicketStatus.Open)}\nİşlemde: {list.Count(t => t.Status == TicketStatus.InProgress)}\n" +
                   $"Çözülen/kapalı: {list.Count(Done)}\nÇözüm oranı: %{rate}\nOrtalama çözüm: {hours:F1} saat";
        }
        public string Details(List<Ticket> list) =>
            "Haftalık talepler\n" + Lines(list.GroupBy(t => $"{ISOWeek.GetYear(t.CreatedAt)} / {ISOWeek.GetWeekOfYear(t.CreatedAt):00}. hafta")
                .OrderBy(g => g.Key).Select(g => $"{g.Key}: {g.Count()}")) +
            "\n\nPersonel performansı\n" + Lines(list.Where(t => Done(t) && t.AssignedAgent != null)
                .GroupBy(t => t.AssignedAgent!.FullName).Select(g => $"{g.Key}: {g.Count()}")) +
            "\n\nKategoriler\n" + Lines(list.GroupBy(t => t.Category!.Name).Select(g => $"{g.Key}: {g.Count()}"));
        static string Cell(string s) =>
            "\"" + (s.Length > 0 && "=+-@".Contains(s[0]) ? "'" : "") + s.Replace("\"", "\"\"") + "\"";
        public string Csv(List<Ticket> list) => "Id;Baslik;Oncelik;Durum;Tarih\n" +
            Lines(list.Select(t => $"{t.Id};{Cell(t.Title)};{t.Priority};{t.Status};{t.CreatedAt:yyyy-MM-dd}"));
    }

    public static class SmartRouting
    {
        static readonly Dictionary<string, string[]> Words = new()
        {
            ["Ağ"] = new[] { "vpn", "internet", "wifi", "ağ ", "bağlantı" },
            ["Donanım"] = new[] { "yazıcı", "monitör", "klavye", "fare", "bilgisayar" },
            ["Yazılım"] = new[] { "program", "uygulama", "office", "kurulum" },
            ["Erişim"] = new[] { "şifre", "parola", "giriş", "yetki", "hesap" }
        };
        public static string Suggest(string text)
        {
            var s = text.ToLower(new CultureInfo("tr-TR"));
            var best = Words.Select(w => (w.Key, Score: w.Value.Count(s.Contains))).OrderByDescending(x => x.Score).First();
            var high = new[] { "erişemiyorum", "çalışmıyor", "açılmıyor", "acil" }.Any(s.Contains);
            return $"Öneri: {(best.Score == 0 ? "Diğer" : best.Key)} / {(high ? "High" : "Medium")}";
        }
    }
}