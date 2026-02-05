namespace AuctionSystem;

public class AuctionItem
{
    private readonly List<IPriceObserver> _observers = new();
    private decimal _price;

    public string Name { get; }

    public decimal Price
    {
        get => _price;
        set
        {
            _price = value;
            NotifyObservers();
        }
    }

    public AuctionItem(string name, decimal initialPrice)
    {
        Name = name;
        _price = initialPrice;
    }

    public void Subscribe(IPriceObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IPriceObserver observer)
    {
        _observers.Remove(observer);
    }

    private void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.OnPriceChanged(Name, _price);
        }
    }
}
