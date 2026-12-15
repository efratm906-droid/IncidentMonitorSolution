
using Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DAL
{
    // מחלקה שמנהלת את החיבור בין התוכנה למסד הנתונים
    public class MonitorContext : DbContext
    {
        public MonitorContext() { }

        public MonitorContext(DbContextOptions<MonitorContext> options)
            : base(options) { }

        // כל DbSet מייצג טבלה במסד הנתונים
        public DbSet<Service> Services { get; set; }
        public DbSet<Endpoint> Endpoints { get; set; }
        public DbSet<HealthCheck> HealthChecks { get; set; }
        public DbSet<Engineer> Engineers { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<IncidentUpdate> IncidentUpdates { get; set; }
        public DbSet<NotificationChannel> NotificationChannels { get; set; }

        // הגדרת החיבור למסד הנתונים ושמירת מיקום המיגרציות
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string conStr = "Data Source=.;Initial Catalog=IncidentMonitorDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

                optionsBuilder.UseSqlServer(
                    conStr,
                    options => options.MigrationsAssembly("IncidentMonitor"));
            }
        }

        // הגדרת קשרים, אילוצים ואינדקסים
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // קשר בין שירות לנקודות הקצה שלו
            modelBuilder.Entity<Endpoint>()
                .HasOne(e => e.Service)
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            // קשר בין נקודת קצה לבדיקות התקינות שלה
            modelBuilder.Entity<HealthCheck>()
                .HasOne(h => h.Endpoint)
                .WithMany()
                .HasForeignKey(h => h.EndpointId)
                .OnDelete(DeleteBehavior.Cascade);

            // קשר בין שירות לתקלות שלו
            modelBuilder.Entity<Incident>()
                .HasOne(i => i.Service)
                .WithMany()
                .HasForeignKey(i => i.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // קשר בין תקלה לעדכונים שלה
            modelBuilder.Entity<IncidentUpdate>()
                .HasOne(u => u.Incident)
                .WithMany()
                .HasForeignKey(u => u.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);

            // קשר בין תקלה למהנדס האחראי עליה
            modelBuilder.Entity<Incident>()
                .HasOne(i => i.AssignedEngineer)
                .WithMany()
                .HasForeignKey(i => i.AssignedEngineerId)
                .OnDelete(DeleteBehavior.Restrict);

            // קשר בין עדכון למהנדס שכתב אותו
            modelBuilder.Entity<IncidentUpdate>()
                .HasOne(u => u.Engineer)
                .WithMany()
                .HasForeignKey(u => u.EngineerId)
                .OnDelete(DeleteBehavior.Restrict);

            // קשר בין מהנדס לערוץ ההתראות המועדף
            modelBuilder.Entity<Engineer>()
                .HasOne(e => e.PreferredChannel)
                .WithMany(c => c.Engineers)
                .HasForeignKey(e => e.PreferredChannelId)
                .OnDelete(DeleteBehavior.SetNull);

            // כתובת המייל חייבת להיות ייחודית
            modelBuilder.Entity<Engineer>()
                .HasIndex(e => e.Email)
                .IsUnique();

            // סטטוס ברירת מחדל לתקלה חדשה
            modelBuilder.Entity<Incident>()
                .Property(i => i.Status)
                .HasDefaultValue("Open");

            // חומרת התקלה חייבת להיות בין 1 ל-3
            modelBuilder.Entity<Incident>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Incidents_Severity",
                    "[Severity] IN (1, 2, 3)"));

            // נתוני Seed ראשוניים לערוצי ההתראות
            modelBuilder.Entity<NotificationChannel>().HasData(
                new NotificationChannel { Id = 1, Name = "Email", IsEnabled = true },
                new NotificationChannel { Id = 2, Name = "Slack", IsEnabled = true },
                new NotificationChannel { Id = 3, Name = "SMS", IsEnabled = false }
            );
        }
    }
}
