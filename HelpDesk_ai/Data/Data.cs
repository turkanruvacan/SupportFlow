using HelpDesk_ai.Domain;
using HelpDesk_ai.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Reflection.Emit;

namespace HelpDesk_ai.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder o)
        {
            var folder = System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "HelpDesk_ai");
            System.IO.Directory.CreateDirectory(folder);
            o.UseSqlite("Data Source=" + System.IO.Path.Combine(folder, "helpdesk.db"));
        }
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasIndex(u => u.Email).IsUnique();
            b.Entity<Employee>(); b.Entity<SupportAgent>(); b.Entity<Admin>(); b.Entity<Category>();
            var t = b.Entity<Ticket>();
            t.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
            t.HasOne(x => x.AssignedAgent).WithMany().HasForeignKey(x => x.AssignedAgentId).OnDelete(DeleteBehavior.Restrict);
            t.HasMany(x => x.Comments).WithOne().HasForeignKey(x => x.TicketId);
            t.HasMany(x => x.History).WithOne().HasForeignKey(x => x.TicketId);
            t.Navigation(x => x.Category).AutoInclude();
            t.Navigation(x => x.CreatedBy).AutoInclude();
            t.Navigation(x => x.AssignedAgent).AutoInclude();
            t.Navigation(x => x.Comments).AutoInclude();
            t.Navigation(x => x.History).AutoInclude();
        }
    }

    public class Repository<T> : IRepository<T> where T : class
    {
        readonly AppDbContext db;
        public Repository(AppDbContext db) { this.db = db; }
        public IQueryable<T> Query() => db.Set<T>();
        public void Add(T entity) => db.Set<T>().Add(entity);
        public void Remove(T entity) => db.Set<T>().Remove(entity);
        public void Save() => db.SaveChanges();
    }

    public static class Seeder
    {
        public static void Seed(AppDbContext db)
        {
            db.Database.EnsureCreated();
            if (db.Set<User>().Any()) return;
            var hash = Passwords.Hash("1234");
            db.AddRange(
                new Admin { FullName = "Yönetici", Email = "admin@sf.com", PasswordHash = hash },
                new SupportAgent { FullName = "Destek", Email = "destek@sf.com", PasswordHash = hash },
                new Employee { FullName = "Çalışan", Email = "calisan@sf.com", PasswordHash = hash });
            foreach (var n in new[] { "Donanım", "Yazılım", "Ağ", "Erişim", "Diğer" }) db.Add(new Category { Name = n });
            db.SaveChanges();
        }
    }
}