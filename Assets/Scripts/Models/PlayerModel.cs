using System.Collections.Generic;

/// <summary>
/// Player model holding dancer info, stamina, and hand.
/// </summary>
public class PlayerModel : IPlayerModel
{
    private string _dancerName;
    private int _stamina;
    private List<ICardModel> _hand;

    public string DancerName => _dancerName;
    public int Stamina => _stamina;
    public List<ICardModel> Hand => _hand;

    public PlayerModel(string dancerName, int startingStamina)
    {
        _dancerName = dancerName;
        _stamina = startingStamina;
        _hand = new List<ICardModel>();
    }

    public bool CanPlayCard(ICardModel card) => _stamina >= card.Cost;

    public void PlayCard(ICardModel card)
    {
        if (!CanPlayCard(card)) return;

        _stamina -= card.Cost;
        _hand.Remove(card);
    }

    public void AddCardToHand(ICardModel card)
    {
        _hand.Add(card);
    }

    public void ReduceStamina(int amount)
    {
        _stamina = System.Math.Max(0, _stamina - amount);
    }

    public void IncreaseStamina(int amount)
    {
        _stamina += amount;
    }
}
