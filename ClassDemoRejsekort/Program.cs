// See https://aka.ms/new-console-template for more information
using ClassDemoRejsekort;

Console.WriteLine("Hello, World!");


// opretter et objekt af rejsekortet
TravelCard card = new TravelCard("Peter", 0);

Console.WriteLine("Rejskort for " + card.Name + " der står " + card.Balance + " kr på kortet");


card.InsertMoney(100);
card.StartTravel();
card.EndTravel(98);

Console.WriteLine("Rejskort for " + card.Name + " der står " + card.Balance + " kr på kortet");

