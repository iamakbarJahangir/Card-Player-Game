using NUnit.Framework;

public class PlayerCardTests
{
    private PlayerModel _player;

    [SetUp]
    public void Setup()
    {
        _player = new PlayerModel("TestDancer", 5);
    }

    [Test]
    public void CanPlayCard_WhenEnoughStamina_ReturnsTrue()
    {
        ICardModel card = new DanceCardModel("TestDance", 2, "Fire", "80s", 3);
        Assert.IsTrue(_player.CanPlayCard(card));
    }

    [Test]
    public void CannotPlayCard_WhenNotEnoughStamina_ReturnsFalse()
    {
        ICardModel card = new DanceCardModel("ExpensiveDance", 10, "Earth", "90s", 6);
        Assert.IsFalse(_player.CanPlayCard(card));
    }

    [Test]
    public void PlayCard_ReducesStamina()
    {
        ICardModel card = new DanceCardModel("QuickStep", 2, "Fire", "80s", 4);
        _player.AddCardToHand(card);
        _player.PlayCard(card);
        Assert.AreEqual(3, _player.Stamina);
    }

    [Test]
    public void PlayCard_RemovesCardFromHand()
    {
        ICardModel card = new DanceCardModel("QuickStep", 2, "Fire", "80s", 4);
        _player.AddCardToHand(card);
        _player.PlayCard(card);
        Assert.IsFalse(_player.Hand.Contains(card));
    }

    [Test]
    public void ApplyBuffCard_IncreasesStamina()
    {
        IBuffCardModel buff = new SampleBuffCardModel("Motivate", 1, "Light");
        buff.ApplyBuff(_player);
        Assert.AreEqual(7, _player.Stamina); // 5 + 2
    }

    [Test]
    public void ApplyTauntCard_DecreasesOpponentStamina()
    {
        IPlayerModel enemy = new PlayerModel("EnemyDancer", 5);
        ITauntCardModel taunt = new SampleTauntCardModel("Insult", 1, "Dark");
        taunt.ApplyTaunt(enemy);
        Assert.AreEqual(3, enemy.Stamina);
    }
}
