using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals.Statuses;

public class AdoptedTests : TerminalStatusesTestsBase
{
    protected override Animal CreateAnimal()
        => AnimalBuilder.Adopted();


    [Theory]
    [MemberData(nameof(AllOperations))]
    public void AnyOperation_FromAdopted_IsRejected(string operationName, Func<Animal, TransitionResult> operation)
        => AssertOperationIsRejected(operationName, operation);
}
