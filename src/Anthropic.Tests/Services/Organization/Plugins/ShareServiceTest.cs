using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Organization.Plugins;

public class ShareServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.Plugins.Shares.List(
            "plugin_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
