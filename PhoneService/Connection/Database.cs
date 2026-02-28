using PhoneService.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PhoneService.Connection
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<Database>
    {
        public Database CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<Database>();
            optionsBuilder.UseNpgsql("Host=localhost;Database=PhoneService;Username=postgres;Password=123");

            return new Database(optionsBuilder.Options);
        }
    }

    public class Database : DbContext
    {
        public Database() { }
        public Database(DbContextOptions<Database> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseNpgsql("Host=localhost;Database=PhoneService;Username=postgres;Password=123");

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<DeviceType> DeviceTypes { get; set; }
        public DbSet<Device> Devices { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }

        public DbSet<Work> Works { get; set; }
        public DbSet<ListOfWorkByOrder> ListOfWorkByOrders { get; set; }

        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<OrderSparePart> OrderSpareParts { get; set; }

        public DbSet<WareHouse> WareHouses { get; set; }
        public DbSet<WareHouseCome> WareHouseComes { get; set; }
        public DbSet<WareHouseComeElement> WareHouseComeElements { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Все DateTime -> timestamp without time zone
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                        property.SetColumnType("timestamp without time zone");
                }
            }

            base.OnModelCreating(modelBuilder);
        }

        private static DateTime ToUnspecified(DateTime dt)
        {
            return dt.Kind == DateTimeKind.Unspecified
                ? dt
                : DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
        }

        private void NormalizeAllDateTimesToUnspecified()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                foreach (var prop in entry.Properties)
                {
                    var t = prop.Metadata.ClrType;

                    if (t == typeof(DateTime))
                    {
                        if (prop.CurrentValue is DateTime cur) prop.CurrentValue = ToUnspecified(cur);
                        if (prop.OriginalValue is DateTime orig) prop.OriginalValue = ToUnspecified(orig);
                    }
                    else if (t == typeof(DateTime?))
                    {
                        if (prop.CurrentValue is DateTime cur) prop.CurrentValue = ToUnspecified(cur);
                        if (prop.OriginalValue is DateTime orig) prop.OriginalValue = ToUnspecified(orig);
                    }
                }
            }
        }

        public override int SaveChanges()
        {
            NormalizeAllDateTimesToUnspecified();
            var res = base.SaveChanges();
            ChangeTracker.Clear();
            return res;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            NormalizeAllDateTimesToUnspecified();
            var res = await base.SaveChangesAsync(cancellationToken);
            ChangeTracker.Clear();
            return res;
        }
    }
}