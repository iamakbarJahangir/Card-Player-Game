using System.Collections.Generic;

/// <summary>
/// Interface for a Player model.
/// </summary>
public interface IPlayerModel
{
    string DancerName { get; }
    int Stamina { get; }
    List<ICardModel> Hand { get; }

    bool CanPlayCard(ICardModel card);
    void PlayCard(ICardModel card);
    void AddCardToHand(ICardModel card);
    void ReduceStamina(int amount);
    void IncreaseStamina(int amount);
}
