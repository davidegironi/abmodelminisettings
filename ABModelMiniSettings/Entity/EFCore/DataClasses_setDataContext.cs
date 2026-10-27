using AB.ModelMini.Settings.Properties;
using Microsoft.EntityFrameworkCore;

namespace AB.ModelMini.Settings.Entity
{
    public partial class DataClasses_setDataContext : DbContext
    {
        private readonly string _connectionString;

        public DataClasses_setDataContext()
        {
        }

        public DataClasses_setDataContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataClasses_setDataContext(DbContextOptions<DataClasses_setDataContext> options)
            : base(options)
        {
        }

        public virtual DbSet<set_application> set_applications { get; set; }
        public virtual DbSet<set_settingsvalue> set_settingsvalues { get; set; }
        public virtual DbSet<set_module> set_modules { get; set; }
        public virtual DbSet<set_setting> set_settings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString ?? global::AB.ModelMini.Settings.Properties.Settings.Default.abs_setConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<set_application>(entity =>
            {
                entity.ToTable("set_applications", "dbo");
                entity.HasKey(e => e.applications_id);
                entity.Property(e => e.applications_id).ValueGeneratedOnAdd();
                entity.Property(e => e.applications_name)
                    .HasMaxLength(128)
                    .IsUnicode(false)
                    .IsRequired();
                entity.HasMany(e => e.set_modules)
                    .WithOne(e => e.set_application)
                    .HasForeignKey(e => e.applications_id)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<set_settingsvalue>(entity =>
            {
                entity.ToTable("set_settingsvalues", "dbo");
                entity.HasKey(e => e.settingsvalues_id);
                entity.Property(e => e.settingsvalues_id).ValueGeneratedOnAdd();
                entity.Property(e => e.settingsvalues_value).HasColumnType("text");
                entity.Property(e => e.settingsvalues_notes).HasColumnType("text");
                entity.Property(e => e.settingsvalues_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);
                entity.HasOne(e => e.set_setting)
                    .WithMany(e => e.set_settingsvalues)
                    .HasForeignKey(e => e.settings_id)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<set_module>(entity =>
            {
                entity.ToTable("set_modules", "dbo");
                entity.HasKey(e => e.modules_id);
                entity.Property(e => e.modules_id).ValueGeneratedOnAdd();
                entity.Property(e => e.modules_name)
                    .HasMaxLength(128)
                    .IsUnicode(false)
                    .IsRequired();
                entity.HasMany(e => e.set_settings)
                    .WithOne(e => e.set_module)
                    .HasForeignKey(e => e.modules_id)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<set_setting>(entity =>
            {
                entity.ToTable("set_settings", "dbo");
                entity.HasKey(e => e.settings_id);
                entity.Property(e => e.settings_id).ValueGeneratedOnAdd();
                entity.Property(e => e.settings_name)
                    .HasMaxLength(128)
                    .IsUnicode(false)
                    .IsRequired();
                entity.Property(e => e.settings_description).HasColumnType("text");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
