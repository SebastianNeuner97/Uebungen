namespace Uebung
{
    public class Tier
    {
        private string _name;
        private string _art;
        private int _alter;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public Tier(string name, string art, int alter)
        {
            this._name = name;
            this._art = art;
            this._alter = alter;
        }

        public virtual void Print()
        {
            Console.WriteLine($"Name: {Name}, Art: {GetType().Name}, Alter: {_alter}");
        }

        public string GetName() => _name;

        public virtual void Geräusch()
        {
            Console.WriteLine("Das Tier macht ein Geräusch");
        }
    }
}
