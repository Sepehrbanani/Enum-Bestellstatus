using Bestellungen;

Bestellstatus status = Bestellstatus.Offen;
Console.WriteLine($"Neue Bestellung: {status}");

status = Bestellstatus.Bezahlt;
Console.WriteLine($"Nach der Zahlung: {status}");

string text = status switch
{
    Bestellstatus.Offen => "Wir warten auf deine Zahlung.",
    Bestellstatus.Bezahlt => "Wir packen dein Paket.",
    Bestellstatus.Versendet => "Dein Paket ist unterwegs.",
    Bestellstatus.Storniert => "Die Bestellung wurde storniert.",
    _ => "Unbekannter Status."
};
Console.WriteLine(text);
int zahl = (int)Bestellstatus.Versendet;
Console.WriteLine($"Versendet steht intern für die Zahl {zahl}.");

Bestellstatus ausDerDatenbank = (Bestellstatus)7;
Console.WriteLine($"Aus der Datenbank kam: {ausDerDatenbank}");
Console.WriteLine($"Gültiger Status? {Enum.IsDefined(ausDerDatenbank)}");
string[] eingaben = { "versendet", "Geliefert", "7" };

foreach (string eingabe in eingaben)
{
    if (Enum.TryParse(eingabe, true, out Bestellstatus neu) && Enum.IsDefined(neu))
    {
        Console.WriteLine($"'{eingabe}' wird zu {neu}.");
    }
    else
    {
        Console.WriteLine($"'{eingabe}' ist kein gültiger Status.");
    }
}