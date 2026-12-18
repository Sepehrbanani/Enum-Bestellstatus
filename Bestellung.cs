namespace Bestellungen;

public record Bestellung(
    int Nummer,
    string Kunde,
    decimal Betrag,
    Bestellstatus Status,
    string? Gutscheincode,
    DateTime? Lieferdatum);