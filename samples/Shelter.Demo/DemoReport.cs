using Shelter.Domain.Animals;

namespace Shelter.Demo;

public record DemoReport(
       IReadOnlyList<DemoStep> Steps,
       IReadOnlyList<StatusHistoryEntry> History);
