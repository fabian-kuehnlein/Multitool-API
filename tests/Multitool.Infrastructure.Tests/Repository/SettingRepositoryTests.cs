using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Shared;
using Multitool.Infrastructure.Repositories.Shared;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Infrastructure.Tests;

[Collection("PostgreSQL integration tests")]
public class SettingRepositoryTests : RepositoryTestBase
{
    private readonly SettingRepository _settingRepository;
    private int _userId;

    public SettingRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
        _settingRepository = new SettingRepository(Context);
    }

    protected override async Task InitializeTestDataAsync()
    {
        var user = AuthTestData.DefaultUser;
        Context.Users.Add(user);
        await Context.SaveChangesAsync();
        _userId = user.Id;
    }

    private Setting CreateSetting(string key, string value, int? userId = null) => new()
    {
        UserId = userId ?? _userId,
        Key = key,
        Value = value,
        UpdatedAt = DateTime.Now
    };

    // GetSettingsAsync

    [Fact]
    public async Task GetSettingsAsync_WhenUserHasSettings_ReturnsOnlyUsersSettings()
    {
        // Arrange
        var otherUser = new User { Id = 2, Username = "otheruser", PasswordHash = "other-hash" };
        Context.Users.Add(otherUser);
        await Context.SaveChangesAsync();

        Context.Settings.AddRange(
            CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "500"),
            CreateSetting(SettingTestData.HomeOfficeLimitMonthlyFullKey, "10"),
            CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "600", otherUser.Id));
        await Context.SaveChangesAsync();

        // Act
        var result = await _settingRepository.GetSettingsAsync();

        // Assert
        AssertEx.AreEqual(2, result.Count);
        Assert.Contains(result, s => s.UserId == _userId && s.Key == SettingTestData.DailyTargetMinutesFullKey && s.Value == "500");
        Assert.Contains(result, s => s.UserId == _userId && s.Key == SettingTestData.HomeOfficeLimitMonthlyFullKey && s.Value == "10");
    }

    [Fact]
    public async Task GetSettingsAsync_WhenUserHasNoSettings_ReturnsEmptyList()
    {
        // Arrange
        var otherUser = new User { Id = 2, Username = "otheruser", PasswordHash = "other-hash" };
        Context.Users.Add(otherUser);
        await Context.SaveChangesAsync();

        Context.Settings.Add(CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "500", otherUser.Id));
        await Context.SaveChangesAsync();

        // Act
        var result = await _settingRepository.GetSettingsAsync();

        // Assert
        Assert.Empty(result);
    }

    // GetSettingByKeyAsync

    [Fact]
    public async Task GetSettingByKeyAsync_WhenSettingExists_ReturnsSetting()
    {
        // Arrange
        var setting = CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "500");
        Context.Settings.Add(setting);
        await Context.SaveChangesAsync();

        // Act
        var result = await _settingRepository.GetSettingByKeyAsync(SettingTestData.DailyTargetMinutesFullKey);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(_userId, result!.UserId);
        AssertEx.AreEqual(SettingTestData.DailyTargetMinutesFullKey, result.Key);
        AssertEx.AreEqual("500", result.Value);
    }

    [Fact]
    public async Task GetSettingByKeyAsync_WhenKeyDoesNotExist_ReturnsNull()
    {
        // Arrange
        Context.Settings.Add(CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "500"));
        await Context.SaveChangesAsync();

        // Act
        var result = await _settingRepository.GetSettingByKeyAsync("does_not_exist");

        // Assert
        Assert.Null(result);
    }

    // CreateSettingAsync

    [Fact]
    public async Task CreateSettingAsync_WhenSettingIsValid_AddsSettingToDatabase()
    {
        // Arrange
        var setting = CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "600");

        // Act
        await _settingRepository.CreateSettingAsync(setting);

        // Assert
        var dbSetting = await Context.Settings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == SettingTestData.DailyTargetMinutesFullKey);
        Assert.NotNull(dbSetting);
        AssertEx.AreEqual(_userId, dbSetting!.UserId);
        AssertEx.AreEqual("600", dbSetting.Value);
        AssertEx.CloseTo(dbSetting.UpdatedAt, setting.UpdatedAt, TimeSpan.FromTicks(10));
    }

    // UpdateSettingAsync

    [Fact]
    public async Task UpdateSettingAsync_WhenSettingExists_UpdatesValueAndUpdatedAt()
    {
        // Arrange
        var setting = CreateSetting(SettingTestData.DailyTargetMinutesFullKey, "500");
        Context.Settings.Add(setting);
        await Context.SaveChangesAsync();

        var newUpdatedAt = new DateTime(2026, 6, 15, 10, 30, 0);
        setting.Value = "600";
        setting.UpdatedAt = newUpdatedAt;

        // Act
        await _settingRepository.UpdateSettingAsync(setting);

        // Assert
        var dbSetting = await Context.Settings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == SettingTestData.DailyTargetMinutesFullKey);
        Assert.NotNull(dbSetting);
        AssertEx.AreEqual("600", dbSetting!.Value);
        AssertEx.AreEqual(newUpdatedAt, dbSetting.UpdatedAt);
    }
}
