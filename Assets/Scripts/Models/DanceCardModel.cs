/// <summary>
/// Dance card that generates hype points.
/// </summary>
public class DanceCardModel : ACardModel, IDanceCardModel
{
    private string _decade;
    private int _hypePoints;

    public string Decade => _decade;
    public int HypePoints => _hypePoints;

    public DanceCardModel(string name, int cost, string element, string decade, int hypePoints)
        : base(name, cost, element)
    {
        _decade = decade;
        _hypePoints = hypePoints;
    }

    public int CalculateHype(bool isChain, int multiplier)
    {
        return isChain ? _hypePoints * multiplier : _hypePoints;
    }
}
