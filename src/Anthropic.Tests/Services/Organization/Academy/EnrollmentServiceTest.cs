using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Organization.Academy;

public class EnrollmentServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.Academy.Enrollments.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
