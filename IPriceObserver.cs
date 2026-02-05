namespace AuctionSystem;

public interface IPriceObserver
{
    void OnPriceChanged(string itemName, decimal newPrice);
}
