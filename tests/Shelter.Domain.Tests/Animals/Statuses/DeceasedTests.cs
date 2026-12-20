using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals.Statuses;

public class DeceasedTests : TerminalStatusesTestsBase
{
    protected override Animal CreateAnimal()
        => AnimalBuilder.Deceased();


    [Theory]
    [MemberData(nameof(AllOperations))]
    public void AnyOperation_FromDeceased_IsRejected(string operationName, Func<Animal, TransitionResult> operation)
        => AssertOperationIsRejected(operationName, operation);
}
