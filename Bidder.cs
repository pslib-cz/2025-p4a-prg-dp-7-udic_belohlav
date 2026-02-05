namespace AuctionSystem;

public class Bidder : IPriceObserver
{
    public string Name { get; }

    public Bidder(string name)
    {
        Name = name;
    }

    public void OnPriceChanged(string itemName, decimal newPrice)
    {
        Console.WriteLine($"[{Name}] Předmět '{itemName}' má novou cenu: {newPrice:C}");
    }
}
