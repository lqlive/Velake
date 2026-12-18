using Velake.Stores;
using Microsoft.EntityFrameworkCore;

namespace Velake.EntityFrameworkCore;

public class VelakeDbContext<TKey>(DbContextOptions<VelakeDbContext<TKey>> options) : DbContext(options)
    where TKey : IEquatable<TKey>
{
    public DbSet<Workspace<TKey>> Workspaces => Set<Workspace<TKey>>();
    public DbSet<Catalog<TKey>> Catalogs => Set<Catalog<TKey>>();
    public DbSet<Schema<TKey>> Schemas => Set<Schema<TKey>>();
    public DbSet<Table<TKey>> Tables => Set<Table<TKey>>();
    public DbSet<Column<TKey>> Columns => Set<Column<TKey>>();
    public DbSet<Volume<TKey>> Volumes => Set<Volume<TKey>>();
    public DbSet<Function<TKey>> Functions => Set<Function<TKey>>();
    public DbSet<RegisteredModel<TKey>> RegisteredModels => Set<RegisteredModel<TKey>>();
    public DbSet<Permission<TKey>> Permissions => Set<Permission<TKey>>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Workspace<TKey>>().HasIndex(w => w.Name).IsUnique();

        var catalog = modelBuilder.Entity<Catalog<TKey>>();
        catalog.Property(c => c.WorkspaceId).IsConcurrencyToken();
        catalog.HasOne<Workspace<TKey>>().WithMany()
            .HasForeignKey(c => c.WorkspaceId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        catalog.HasIndex(c => new { c.WorkspaceId, c.Name }).IsUnique();

        var schema = modelBuilder.Entity<Schema<TKey>>();
        schema.HasOne<Catalog<TKey>>().WithMany()
            .HasForeignKey(s => s.CatalogId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        schema.HasIndex(s => new { s.CatalogId, s.Name }).IsUnique();

        var table = modelBuilder.Entity<Table<TKey>>();
        table.HasOne<Schema<TKey>>().WithMany()
            .HasForeignKey(t => t.SchemaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        table.HasIndex(t => new { t.SchemaId, t.Name }).IsUnique();
        table.HasMany(t => t.Columns).WithOne()
            .HasForeignKey(c => c.TableId).IsRequired().OnDelete(DeleteBehavior.Cascade);

        var column = modelBuilder.Entity<Column<TKey>>();
        column.HasIndex(c => new { c.TableId, c.Name }).IsUnique();
        column.HasIndex(c => new { c.TableId, c.OrdinalPosition }).IsUnique();

        var volume = modelBuilder.Entity<Volume<TKey>>();
        volume.HasOne<Schema<TKey>>().WithMany()
            .HasForeignKey(v => v.SchemaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        volume.HasIndex(v => new { v.SchemaId, v.Name }).IsUnique();

        var function = modelBuilder.Entity<Function<TKey>>();
        function.HasOne<Schema<TKey>>().WithMany()
            .HasForeignKey(f => f.SchemaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        function.HasIndex(f => new { f.SchemaId, f.Name }).IsUnique();

        var model = modelBuilder.Entity<RegisteredModel<TKey>>();
        model.HasOne<Schema<TKey>>().WithMany()
            .HasForeignKey(m => m.SchemaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        model.HasIndex(m => new { m.SchemaId, m.Name }).IsUnique();

        modelBuilder.Entity<Permission<TKey>>()
            .HasIndex(p => new { p.WorkspaceId, p.ResourceType, p.ResourceId, p.Principal, p.Privilege })
            .IsUnique();
    }
}
