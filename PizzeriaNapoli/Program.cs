using PizzeriaNapoli;

var kund = new Kund { namn = "Anna", email = "anna@example.se", postnr = "41101", typ = "P", poang = 120 };
var oh = new OrderHanterare();

oh.SkapaOrder(kund, "Margherita", "Hawaii", null, 2, true, false, false, true, "NAPOLI10", "kort", "1234567812345678", false, false);

new Rapport().DagsRapport(oh.order);
