using System.IO;
using System.Reactive.Linq;
using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Miscellaneous;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Core.Data.Local.Database;

//dotnet ef migrations add InitialCreate --project Core --startup-project Core
public class PocketGoodsDatabaseContext : DbContext
{

    private LocalObservable<UserEntity>? _userObservable;
    public LocalObservable<UserEntity> UserObservable
    {
        get
        {
            _userObservable ??=
                new LocalObservable<UserEntity>(UserEntities.Local);
            return _userObservable;
        }
    }

    private LocalObservable<AppSettingsEntity>? _appSettingsObservable;
    public LocalObservable<AppSettingsEntity> AppSettingsObservable
    {
        get
        {
            _appSettingsObservable ??=
                new LocalObservable<AppSettingsEntity>(AppSettingsEntities.Local);
            return _appSettingsObservable;
        }
    }


    public PocketGoodsDatabaseContext() { }

    public PocketGoodsDatabaseContext(
        DbContextOptions<PocketGoodsDatabaseContext> options
        )
        : base(options) { }

    public DbSet<UserEntity> UserEntities { get; set; }
    public DbSet<ProductEntity> ProductEntities { get; set; }
    public DbSet<AppSettingsEntity> AppSettingsEntities { get; set; }
    public DbSet<ImageEntity> ImageEntities { get; set; }
    public DbSet<WishlistItemEntity> WishlistItemEntities { get; set; }

    public IIncludableQueryable<UserEntity, ICollection<ImageEntity>> UserDataQuery()
    {
        return UserEntities
            .Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media);
    }

    public void EmitUserUpdate()
    {
        UserObservable.EmitSnapshot();
    }

    public void EmitAppSettingsUpdate()
    {
        AppSettingsObservable.EmitSnapshot();
    }

    public async Task CreateOrUpdate<TEntity>(
        DbSet<TEntity> dbSet,
        TEntity newEntity,
        Func<TEntity, Task<TEntity?>> findExistingEntityAsync
    )
        where TEntity : class
    {
        var existingEntity = await findExistingEntityAsync(newEntity);

        if (existingEntity != null)
        {
            Entry(existingEntity).CurrentValues.SetValues(newEntity);
        }
        else
        {
            dbSet.Add(newEntity);
        }
    }


    public IObservable<User?> StreamUser()
    {
        UserDataQuery().Load();

        var localUsers = UserEntities.Local;

        return UserObservable
            .AsObservable()
            .Select(list => list.Select(u => u.ToUser()).FirstOrDefault());
    }

    public IObservable<Resource<User?>> StreamUserResource()
    {
        UserDataQuery().Load();

        return UserObservable
            .AsObservable()
            .Select(users =>
            {
                var currentUser = users.FirstOrDefault()?.ToUser();
                return new Resource<User?>.Success(currentUser);
            });
    }


    public IObservable<AppSettings> StreamAppSettings()
    {
        AppSettingsEntities.Load();
        return AppSettingsObservable
            .AsObservable()
            .Select(settings =>
            {
                var newSettings = settings.FirstOrDefault()?.ToAppSettings() ??
                AppSettings.Default;
                return newSettings;
            });
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string dbPath = PathHelper.CacheFolder;

            PathHelper.EnsureAppFolder(dbPath);

            string source = Path.Combine(
                dbPath,
                Constant.DATABASE_NAME
            );

            optionsBuilder
                .UseLazyLoadingProxies()
                .UseSqlite($"Data Source={source}");
        }
    }
}
