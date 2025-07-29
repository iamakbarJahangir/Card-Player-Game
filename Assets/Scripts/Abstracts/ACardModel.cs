/// <summary>
/// Abstract class for base card properties.
/// </summary>
public abstract class ACardModel : ICardModel
{
    protected string _name;
    protected int _cost;
    protected string _element;

    public string Name => _name;
    public int Cost => _cost;
    public string Element => _element;

    public ACardModel(string name, int cost, string element)
    {
        _name = name;
        _cost = cost;
        _element = element;
    }
}
