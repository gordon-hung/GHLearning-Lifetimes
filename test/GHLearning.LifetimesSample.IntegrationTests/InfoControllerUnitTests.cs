namespace GHLearning.LifetimesSample.IntegrationTests;

public class InfoControllerUnitTests
{
	[Fact]
	public async Task Info_Does_Not_Expose_Connection_Strings()
	{
		using var web = new ApiServiceApplicationTests();
		using var client = web.CreateDefaultClient();

		var info = await client.GetStringAsync("/api/info");

		Assert.DoesNotContain("connectionStrings", info, StringComparison.OrdinalIgnoreCase);
	}
}
