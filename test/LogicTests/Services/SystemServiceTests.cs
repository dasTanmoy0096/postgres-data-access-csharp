namespace LogicTests.Services;

using System.Threading.Tasks;

using Assert = Xunit.Assert;
using Fact = Xunit.FactAttribute;
using SystemService = Logic.Services.SystemService;

public sealed class SystemServiceTests {
    public SystemServiceTests() {
    }

    [Fact]
    public async Task VerifyDatabaseConnectivityAsync_ShouldSucceed_WhenCalledMultipleTimes() {
        SystemService systemService = new();

        Task<bool> firstTask = systemService.VerifyDatabaseConnectivityAsync();
        Task<bool> secondTask = systemService.VerifyDatabaseConnectivityAsync();
        Task<bool> thirdTask = systemService.VerifyDatabaseConnectivityAsync();

        bool firstResult = await firstTask;
        bool secondResult = await secondTask;
        bool thirdResult = await thirdTask;

        Assert.True(firstResult);
        Assert.True(secondResult);
        Assert.True(thirdResult);
    }
}
