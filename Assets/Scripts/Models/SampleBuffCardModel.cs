/// <summary>
/// Sample buff card that restores stamina.
/// </summary>
public class SampleBuffCardModel : ACardModel, IBuffCardModel
{
    public SampleBuffCardModel(string name, int cost, string element)
        : base(name, cost, element) { }

    public void ApplyBuff(IPlayerModel self)
    {
        self.IncreaseStamina(2);
    }
}
