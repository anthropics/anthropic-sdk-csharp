using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.Academy;

public class EnrollmentServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Academy.Enrollments.List(
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }
}
