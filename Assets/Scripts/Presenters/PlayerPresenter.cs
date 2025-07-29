/// <summary>
/// Presenter handling player logic execution.
/// </summary>
public class PlayerPresenter
{
    private IPlayerModel _model;

    public PlayerPresenter(IPlayerModel model)
    {
        _model = model;
    }

    public void PlayCard(ICardModel card)
    {
        if (_model.CanPlayCard(card))
        {
            _model.PlayCard(card);

            if (card is IBuffCardModel buff)
                buff.ApplyBuff(_model);

            if (card is ITauntCardModel taunt)
                UnityEngine.Debug.Log("Use ApplyTaunt with a target player here.");
        }
        else
        {
            UnityEngine.Debug.Log("Not enough stamina.");
        }
    }

    public void AddCard(ICardModel card)
    {
        _model.AddCardToHand(card);
    }

    public void PrintStatus()
    {
        UnityEngine.Debug.Log($"Player: {_model.DancerName} | Stamina: {_model.Stamina}");

        foreach (ICardModel card in _model.Hand)
        {
            UnityEngine.Debug.Log($"- Card: {card.Name} (Cost: {card.Cost})");
        }
    }
}
