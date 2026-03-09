namespace Uebung
{
    public class Katze : Tier
    {
        private Fellfarbe _fellfarbe;

        public Katze(string name, string art, int alter, Fellfarbe fellfarbe) : base(name, art, alter)
        {
            this._fellfarbe = fellfarbe;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Fellfarbe: {_fellfarbe}");
        }

        public override void Geräusch()
        {
            Console.WriteLine("Die Katze macht Miau");
        }
    }

    public enum Fellfarbe
    {
        Schwarz,
        Weiß,
        Grau,
        Braun,
        Orange
    }
}
