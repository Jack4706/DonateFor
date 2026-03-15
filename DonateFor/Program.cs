using DonateFor;

Aziende azienda = new Aziende("Aiuto Sociale");

Progetti p1 = new Progetti(
    "Restauro di un dipinto storico",
    "Museo cittadino",
    1000,
    DateTime.Parse("2026-12-31"),
    "Biglietto inaugurazione"
);

Progetti p2 = new Progetti(
    "Costruire un pozzo in Africa",
    "Villaggio locale",
    500,
    DateTime.Parse("2026-10-01"),
    "Foto del progetto"
);

azienda.Progetti.Add(p1);
azienda.Progetti.Add(p2);

Donatori d1 = new Donatori("Mario");
Donatori d2 = new Donatori("Luca");
Donatori d3 = new Donatori("Anna");

Donazioni don1 = new Donazioni(d1, p1, 300);
Donazioni don2 = new Donazioni(d2, p1, 400);
Donazioni don3 = new Donazioni(d3, p1, 350);

Donazioni don4 = new Donazioni(d1, p2, 100);
Donazioni don5 = new Donazioni(d2, p2, 200);
Donazioni don6 = new Donazioni(d2, p2, 300);


p1.AggiungiDonazione(don1);
p1.AggiungiDonazione(don2);
p1.AggiungiDonazione(don3);

p2.AggiungiDonazione(don4);
p2.AggiungiDonazione(don5);
p2.AggiungiDonazione(don6);


Console.WriteLine("Totale donazioni progetto 1: " + p1.TotaleDonazioni());

Console.WriteLine("Donazione media progetto 1: " + p1.DonazioneMedia());

Console.WriteLine("\nProgetti finanziati:");

List<Progetti> finanziati = azienda.ProgettiFinanziati();

foreach (Progetti p in finanziati)
{
    Console.WriteLine(p.Finalità);
}

Console.WriteLine("\nTotale finanziamenti Azienda: " + azienda.TotaleFinanziamenti());

Progetti max = azienda.ProgettoConPiuDonazioni();

Console.WriteLine("\nProgetto con più donazioni: " + max.Finalità);