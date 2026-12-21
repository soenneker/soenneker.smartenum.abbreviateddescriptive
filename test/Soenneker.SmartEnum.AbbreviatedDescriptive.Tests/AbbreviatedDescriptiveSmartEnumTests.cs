using Soenneker.Tests.HostedUnit;

namespace Soenneker.SmartEnum.AbbreviatedDescriptive.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class AbbreviatedDescriptiveSmartEnumTests : HostedUnitTest
{
    public AbbreviatedDescriptiveSmartEnumTests(Host host) : base(host)
    {
    }

    [Test]
    public async System.Threading.Tasks.Task RegisteredOptionsRespectNameOrder()
    {
        var alpha = new TestOption("Alpha", 1, true);
        var zulu = new TestOption("Zulu", 2, false);
        TestOption.RegisterDescriptionOptions([alpha, zulu]);
        zulu.Description = "Updated";
        var descriptions = TestOption.GetAllDescriptions();
        await Assert.That(descriptions[0]).IsEqualTo("Alpha");
        await Assert.That(descriptions[1]).IsEqualTo("Updated");
    }
}
