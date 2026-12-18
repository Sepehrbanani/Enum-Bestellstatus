namespace Bestellungen
{
    public class BestellungAlsKlasse
    {
        public BestellungAlsKlasse(int nummer, string kunde, decimal betrag, Bestellstatus status)
        {
            Nummer = nummer;
            Kunde = kunde;
            Betrag = betrag;
            Status = status;
        }

        public int Nummer { get; init; }
        public string Kunde { get; init; }
        public decimal Betrag { get; init; }
        public Bestellstatus Status { get; init; }
    }
}