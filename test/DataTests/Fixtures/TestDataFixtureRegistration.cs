using AssemblyFixture = Xunit.AssemblyFixtureAttribute;
using TestDataFixture = DataTests.Fixtures.TestDataFixture;

[assembly: AssemblyFixture(typeof(TestDataFixture))]

namespace DataTests.Fixtures;
