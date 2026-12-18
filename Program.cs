using Bestellungen;

Bestellung erste = new Bestellung(1001, "Anna Berger", 49.90m, Bestellstatus.Versendet,
    "HERBST10", new DateTime(2026, 10, 24));

Bestellung zweite = new Bestellung(1002, "Ben Kaya", 19.90m, Bestellstatus.Offen, null, null);

Console.WriteLine(zweite);

Console.WriteLine($"Gutschein von {erste.Kunde}: {erste.Gutscheincode ?? "keiner"}");
Console.WriteLine($"Gutschein von {zweite.Kunde}: {zweite.Gutscheincode ?? "keiner"}");

if (erste.Lieferdatum.HasValue)
{
    Console.WriteLine($"Lieferung an {erste.Kunde} am {erste.Lieferdatum.Value.ToShortDateString()}");
}

string lieferung = zweite.Lieferdatum?.ToShortDateString() ?? "noch offen";
Console.WriteLine($"Lieferung an {zweite.Kunde}: {lieferung}");

Console.Write("Name des nächsten Kunden: ");
string? eingabe = Console.ReadLine();

if (eingabe is null)
{
    Console.WriteLine();
    Console.WriteLine("Die Eingabe wurde ohne Namen beendet.");
}

string kunde = eingabe ?? "Unbekannt";

Bestellung dritte = new Bestellung(1003, kunde, 9.90m, Bestellstatus.Offen, null, null);

Console.WriteLine($"Neue Bestellung {dritte.Nummer} für {dritte.Kunde}, der Name hat {dritte.Kunde.Length} Zeichen.");