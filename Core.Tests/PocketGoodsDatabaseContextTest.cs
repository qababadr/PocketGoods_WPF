using Core.Data.Local.Database;
using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Data.Remote.DTO;
using Core.Domain.Model;
using Core.Util.Mock;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Core.Tests;

public class PocketGoodsDatabaseContextTest
{
    private readonly PocketGoodsDatabaseContext _context;

    public PocketGoodsDatabaseContextTest()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<PocketGoodsDatabaseContext>()
            .UseSqlite(connection)
            .Options;

        _context = new PocketGoodsDatabaseContext(options);
        _context.Database.EnsureCreated();
    }

    internal void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public void Assert_Database_Context_Is_Not_Null()
    {
        _context.Should().NotBeNull();
    }

    [Fact]
    public async Task Can_Create_And_Read_UserEntity()
    {
        UserDTO userDTO = MockData.UserDTO;
        UserEntity userEntity = userDTO.ToUserEntity();

        await _context.UserEntities.AddAsync(userEntity);
        await _context.SaveChangesAsync();

        UserEntity? retrievedUser = await _context
            .UserEntities
            .FindAsync(userDTO.Id);

        retrievedUser.Should().NotBeNull();
        userDTO.ToUserEntity().Should().BeEquivalentTo(retrievedUser);
    }

    [Fact]
    public void Should_Create_All_Tables()
    {
        _context.UserEntities.Should().NotBeNull();
        _context.ProductEntities.Should().NotBeNull();
        _context.AppSettingsEntities.Should().NotBeNull();
        _context.ImageEntities.Should().NotBeNull();
        _context.WishlistItemEntities.Should().NotBeNull();
    }

    [Fact]
    public async Task Should_Insert_Data()
    {
        await MockData.SeedUserData(_context);

        UserDTO userDTO = MockData.UserDTO;

        UserEntity? userEntity = await _context
            .UserDataQuery()
            .FirstOrDefaultAsync(u => u.Id == userDTO.Id);

        userEntity.Should().NotBeNull();
        userEntity.Id.Should().Be(userDTO.Id);
        userEntity.Wishlist.Count.Should().Be(userDTO.Wishlist.Length);

        foreach (WishlistItemDTO itemDTO in userDTO.Wishlist)
        {
            WishlistItemEntity? itemEntity = userEntity.Wishlist.FirstOrDefault(wi =>
                wi.Id == itemDTO.Id
            );

            itemEntity.Should().NotBeNull();
            itemEntity.ProductId.Should().Be(itemDTO.ProductId);
            itemEntity.Product.Title.Should().Be(itemDTO.ProductDetail?.Title);

            string[] dtoImages = [
                .. itemDTO.ProductDetail?.Media?.Select(dto => dto.Original) ?? []
            ];

            string[] savedImages = [
                .. itemEntity.Product.Media.Select((image) => image.Original)
            ];

            dtoImages.Should().Equal(savedImages);
        }
    }

    [Fact]
    public async Task StreamUser_ShouldEmitUserThenNullAfterDeletion()
    {
        await MockData.SeedUserData(_context);

        User? latestUser = null;

        var subscrition = _context
            .StreamUser()
            .Subscribe(user => latestUser = user, () => { });

        latestUser.Should().NotBeNull();
        latestUser.Name.Should().Be(MockData.UserDTO.Name);
        latestUser
            .Wishlist[0]
            ?.ProductDetail
            ?.PreviewUrls[0]
            .Should()
            .Be(MockData.UserDTO.Wishlist[0]?.ProductDetail?.Media[0].Preview);


        var userToDelete = await _context
            .UserEntities
            .FirstOrDefaultAsync();

        _context.UserEntities.Remove(userToDelete!);

        await _context.SaveChangesAsync();

        _context.UserDataQuery().Load();

        await Task.Delay(100);

        latestUser.Should().BeNull();

        subscrition.Dispose();
    }
}
