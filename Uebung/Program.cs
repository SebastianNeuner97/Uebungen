namespace Uebung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tier tier1 = new Tier("Bello", "Hund", 5);
            Katze katze = new Katze("Kitty", "Perser", 2, Fellfarbe.Grau);

            tier1.Print();
            tier1.Geräusch();

            katze.Print();
            katze.Geräusch();

            Console.ReadKey();
        }
    }
}
