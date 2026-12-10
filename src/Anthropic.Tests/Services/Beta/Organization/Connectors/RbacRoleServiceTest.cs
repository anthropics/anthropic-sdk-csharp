using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.Connectors;

public class RbacRoleServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Connectors.RbacRoles.List(
                "connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }
}
