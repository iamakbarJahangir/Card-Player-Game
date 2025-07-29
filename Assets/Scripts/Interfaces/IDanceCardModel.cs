/// <summary>
/// Interface for Dance Card.
/// </summary>
public interface IDanceCardModel : ICardModel
{
    string Decade { get; }
    int HypePoints { get; }

    /// <summary>
    /// Calculates hype based on decade chaining.
    /// </summary>
    int CalculateHype(bool isChain, int multiplier);
}
