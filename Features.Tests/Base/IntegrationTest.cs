using Core.Data.Local.Database;
using Core.Util.Api;
using Core.Util.Crypto;
using Core.Util.Miscellaneous;
using Core.Util.Mock;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace Features.Tests.Base;

public class IntegrationTest
{
    public readonly ApiService apiService;
    public readonly ICryptoService cryptoService;
    public readonly PocketGoodsDatabaseContext context;
    private readonly ITestOutputHelper output;
    private readonly SqliteConnection? _connection;

    public IntegrationTest(ITestOutputHelper output)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PocketGoodsDatabaseContext>()
            .UseSqlite(_connection)
            .Options;

        context = new PocketGoodsDatabaseContext(options);
        context.Database.EnsureCreated();

        apiService = new ApiServiceBuilder()
            .BaseUrl(Constant.API_BASE_URL)
            .SetClient(ApiMockClientFactory.Create(Log))
            .WithLogger()
            .Build();

        cryptoService = new MockCryptoService();

        this.output = output;
    }

    internal void Dispose()
    {
        context.Database.EnsureDeleted();
        context.Dispose();
        _connection?.Dispose();
    }

    public void Log(string message)
        => output.WriteLine(message);
}
