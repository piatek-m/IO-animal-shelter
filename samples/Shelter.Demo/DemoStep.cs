using Shelter.Domain.Animals;

namespace Shelter.Demo;

public record DemoStep(string Action, string Author, TransitionResult? Result, string StatusAfter);
