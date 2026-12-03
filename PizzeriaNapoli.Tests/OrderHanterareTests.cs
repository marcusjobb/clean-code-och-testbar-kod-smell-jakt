using PizzeriaNapoli;

namespace PizzeriaNapoli.Tests;

public class OrderHanterareTests
{
    private const string GiltigtKort = "1234567812345678";

    [Fact]
    public void SkapaOrder_EnMargheritaMedium_KostarGrundpriset()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 2, false, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(89m, pris);
    }

    [Fact]
    public void SkapaOrder_TvaPizzor_SummerarPriserna()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", "Hawaii", null, 2, false, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(188m, pris);
    }

    [Fact]
    public void SkapaOrder_LitenPizza_Ger20ProcentRabatt()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 1, false, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(71m, pris);
    }

    [Fact]
    public void SkapaOrder_StorPizza_Ger40ProcentPaslag()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 3, false, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(125m, pris);
    }

    [Fact]
    public void SkapaOrder_ExtraOst_LaggerTillTjugoKronor()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 2, true, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(104m, pris);
    }

    [Fact]
    public void SkapaOrder_RabattkodNapoli10_Ger10ProcentRabatt()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 2, false, false, false, false, "NAPOLI10", "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(80m, pris);
    }

    [Fact]
    public void SkapaOrder_HemleveransIGoteborg_LaggerTillLeveransavgift()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P", postnr = "41101" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 2, false, false, false, true, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(118m, pris);
    }

    [Fact]
    public void SkapaOrder_BetalningMedSwish_GerOrder()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        var pris = hanterare.SkapaOrder(kund, "Margherita", null, null, 2, false, false, false, false, null, "swish", "0701234567", false, false);

        // Assert
        Assert.Equal(89m, pris);
    }

    [Fact]
    public void SkapaOrder_LyckadOrder_GerKundenPoang()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P", poang = 0 };

        // Act
        hanterare.SkapaOrder(kund, "Margherita", null, null, 2, false, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Equal(8, kund.poang);
    }

    [Fact]
    public void SkapaOrder_LyckadOrder_LaggsIOrderlistan()
    {
        // Arrange
        var hanterare = new OrderHanterare();
        var kund = new Kund { namn = "Anna", typ = "P" };

        // Act
        hanterare.SkapaOrder(kund, "Margherita", null, null, 2, false, false, false, false, null, "kort", GiltigtKort, false, false);

        // Assert
        Assert.Single(hanterare.order);
    }
}
