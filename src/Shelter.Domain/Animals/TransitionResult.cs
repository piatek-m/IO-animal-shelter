namespace Shelter.Domain.Animals;

public class TransitionResult
{
    public bool IsSuccessful { get; }
    public string Message { get; }

    private TransitionResult(bool isSuccessful, string message)
    {
        IsSuccessful = isSuccessful;
        Message = message;
    }

    public static TransitionResult Success(string message) => new(true, message);

    public static TransitionResult Failure(string message) => new(false, message);
}
