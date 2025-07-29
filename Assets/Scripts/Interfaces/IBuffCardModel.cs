/// <summary>
/// Interface for Buff Cards.
/// </summary>
public interface IBuffCardModel : ICardModel
{
    /// <summary>
    /// Applies a buff to self.
    /// </summary>
    void ApplyBuff(IPlayerModel self);
}
