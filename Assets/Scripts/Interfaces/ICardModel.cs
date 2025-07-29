/// <summary>
/// Interface for all card models.
/// </summary>
public interface ICardModel
{
    string Name { get; }
    int Cost { get; }
    string Element { get; }
}
