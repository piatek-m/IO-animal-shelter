namespace Shelter.Domain.Animals;

/// <summary>
/// Result of an attempt to change the status of an animal.
/// </summary>
public class TransitionResult
{
    /// <summary>
    /// Whether the status was changed.
    /// </summary>
    public bool IsSuccessful { get; }
    /// <summary>
    /// Message describing the outcome.
    /// </summary>
    public string Message { get; }

    private TransitionResult(bool isSuccessful, string message)
    {
        IsSuccessful = isSuccessful;
        Message = message;
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <param name="message">Message describing the outcome.</param>
    /// <returns>Successful result.</returns>
    public static TransitionResult Success(string message) => new(true, message);

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="message">Reason why the operation was rejected.</param>
    /// <returns>Failed result.</returns>
    public static TransitionResult Failure(string message) => new(false, message);
}
