using AuctionSystem;

Console.WriteLine("=== Aukční systém - Observer Pattern Demo ===\n");

var item = new AuctionItem("Starožitné hodiny", 1000m);

var bidder1 = new Bidder("Jan Novák");
var bidder2 = new Bidder("Petr Svoboda");

item.Subscribe(bidder1);
item.Subscribe(bidder2);

Console.WriteLine("Oba sledující jsou přihlášeni. Měním cenu na 1500 Kč:");
item.Price = 1500m;

Console.WriteLine("\nOdhlašuji sledujícího: " + bidder1.Name);
item.Unsubscribe(bidder1);

Console.WriteLine("\nMěním cenu na 2000 Kč (reaguje už pouze " + bidder2.Name + "):");
item.Price = 2000m;

Console.WriteLine("\n=== Konec demo ===");
