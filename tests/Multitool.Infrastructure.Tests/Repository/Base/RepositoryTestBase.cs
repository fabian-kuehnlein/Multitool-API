using Microsoft.EntityFrameworkCore;
using Moq;
using Multitool.Domain.Interfaces.Context;
using Multitool.Infrastructure.Data;
using Multitool.Tests.Shared;

namespace Multitool.Infrastructure.Tests;

public abstract class RepositoryTestBase : IAsyncLifetime
{
    private readonly PostgresFixture _fixture;
    protected readonly AppDbContext Context;

    protected RepositoryTestBase(PostgresFixture fixture)
    {
        _fixture = fixture;

        var userContextMock = new Mock<IUserContext>();
        userContextMock.SetupGet(c => c.UserId).Returns(AuthTestData.DefaultUser.Id);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(fixture.ConnectionString)
            .Options;

        Context = new AppDbContext(options, userContextMock.Object);
    }

    public async Task InitializeAsync()
    {
        await _fixture.ResetAsync();
        await InitializeTestDataAsync();
    }

    protected virtual Task InitializeTestDataAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await Context.DisposeAsync();
    }
}
