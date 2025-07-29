/// <summary>
/// Interface for Taunt Cards.
/// </summary>
public interface ITauntCardModel : ICardModel
{
    /// <summary>
    /// Applies a taunt to the target player.
    /// </summary>
    void ApplyTaunt(IPlayerModel target);
}
