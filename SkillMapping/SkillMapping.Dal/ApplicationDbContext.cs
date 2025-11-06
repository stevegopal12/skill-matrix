using SkillMapping.Dal.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SkillMapping.Dal
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            // Configure your connection string here, e.g., from appsettings.json

            var connectionString = ApplicationDbContext.GetSessionByName("ConnectionStrings", "DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }

    //public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<The_User>(options)
    public partial class ApplicationDbContext : IdentityDbContext<The_User, The_Role, Guid, IdentityUserClaim<Guid>, The_UserRoles, IdentityUserLogin<Guid>, IdentityRoleClaim<Guid>, The_UserTokens>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public virtual DbSet<The_User> Users { get; set; }
        public virtual DbSet<The_Role> Roles { get; set; }
        public virtual DbSet<The_UserRoles> UserRoles { get; set; }
        public virtual DbSet<The_UserTokens> UserTokens { get; set; }

        public virtual DbSet<The_UserSetting> UserSettings { get; set; }
        public virtual DbSet<The_File_Management> FileManagements { get; set; }
        public virtual DbSet<The_BackgroundJob> BackgroundJobs { get; set; }

        public virtual DbSet<Job> Jobs { get; set; }
        public virtual DbSet<MasterData> MasterDatas { get; set; }

        public virtual DbSet<Skill> Skills { get; set; }
        public virtual DbSet<UserProfile> UserProfiles { get; set; }
        public virtual DbSet<UserSkill> UserSkills { get; set; }

        public virtual DbSet<SkillRequired> SkillsRequired { get; set; }
        public virtual DbSet<TrainingType> TrainingTypes { get; set; }
        public virtual DbSet<CertificationType> CertificationTypes { get; set; }
        public virtual DbSet<UserProject> UserProjects { get; set; }

        public virtual DbSet<Quest> Quests { get; set; }

        public virtual DbSet<Badge> Badges { get; set; }
        public virtual DbSet<BadgeQuest> BadgeQuests { get; set; }
        public virtual DbSet<Rank> Ranks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                optionsBuilder.UseNpgsql(config.GetConnectionString("DefaultConnection"));
                //optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                optionsBuilder.LogTo(Console.WriteLine);
                optionsBuilder.EnableSensitiveDataLogging(true);
            }
        }

        private static IConfiguration? _configuration = null;
        public static string GetSessionByName(string sessionName, string key)
        {
            if (_configuration == null)
            {
                var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json");
                _configuration = builder.Build();
            }
            return _configuration.GetSection(sessionName).GetValue<string>(key)??"";
        }
        public static void ResetStaticConfig()
        {
            _configuration = null;
            GetSessionByName("", "");
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var date = DateTimeOffset.Now.UtcDateTime;

            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is ModelBase && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                var entity = entityEntry.Entity;
                if (entityEntry.State == EntityState.Added)
                {
                    ((ModelBase)entityEntry.Entity).CreatedDate = date;
                    //((ModelBase)entityEntry.Entity).CreatedBy = Helper.userId;
                }

                ((ModelBase)entityEntry.Entity).ModifiedDate = date;
                //((ModelBase)entityEntry.Entity).ModifiedBy = Helper.userId;
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasAnnotation("Relational:Collation", "English_United States.1252");

            modelBuilder.Entity<The_User>().Ignore(p => p.LockoutEnd);
            modelBuilder.Entity<The_User>().Ignore(p => p.LockoutEnabled);
            //modelBuilder.Entity<The_User>().Ignore(p => p.TwoFactorEnabled);
            //modelBuilder.Entity<The_User>().Ignore(p => p.EmailConfirmed);

            modelBuilder.Entity<The_User>().Ignore(p => p.PhoneNumberConfirmed);
            modelBuilder.Entity<The_User>().Ignore(p => p.ConcurrencyStamp);

            //modelBuilder.Entity<The_Role>().Ignore(p => p.ConcurrencyStamp);
            //modelBuilder.Entity<The_Role>().Ignore(p => p.NormalizedName);

            modelBuilder.Entity<The_User>()
                    .HasIndex(u => u.PhoneNumber)
                    .IsUnique();

            modelBuilder.Entity<The_User>()
                    .HasIndex(u => u.Email)
                    .IsUnique();

            modelBuilder.Entity<The_User>()
                    .HasIndex(u => u.UserName)
                    .IsUnique();

            modelBuilder.Entity<The_User>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasDefaultValueSql("gen_random_uuid()")
                    .ValueGeneratedOnAdd()
                    .IsRequired();

                entity.ToTable("The_Users");
            });

            modelBuilder.Entity<The_Role>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasDefaultValueSql("gen_random_uuid()")
                    .ValueGeneratedOnAdd()
                    .IsRequired();
                entity.ToTable("The_Roles");
            });

            modelBuilder.Entity<The_UserRoles>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasDefaultValueSql("gen_random_uuid()")
                    .ValueGeneratedOnAdd()
                    .IsRequired();
                entity.ToTable("The_UserRoles");
            });

            modelBuilder.Entity<The_UserTokens>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasDefaultValueSql("gen_random_uuid()")
                    .ValueGeneratedOnAdd()
                    .IsRequired();
                entity.ToTable("The_UserTokens");
                entity.HasKey(ut => new { ut.UserId, ut.LoginProvider, ut.Name });
            });

        }

    }
}