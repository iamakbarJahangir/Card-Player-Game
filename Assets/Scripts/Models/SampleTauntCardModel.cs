/// <summary>
/// Sample taunt card that reduces opponent stamina.
/// </summary>
public class SampleTauntCardModel : ACardModel, ITauntCardModel
{
    public SampleTauntCardModel(string name, int cost, string element)
        : base(name, cost, element) { }

    public void ApplyTaunt(IPlayerModel target)
    {
        target.ReduceStamina(2);
    }
}
