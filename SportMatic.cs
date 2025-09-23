namespace OOPMotor
{
    // Inheritance + Overriding
    public class Sport : Motor
    {
        public Sport(string merk) : base("Sport", merk) { }

        public override string ToString()
        {
            return "Motor Sport: " + GetInfo();
        }
    }

    public class Matic : Motor
    {
        public Matic(string merk) : base("Matic", merk) { }

        public override string ToString()
        {
            return "Motor Matic: " + GetInfo();
        }
    }
}
