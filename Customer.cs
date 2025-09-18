namespace titipmotor
{
    // 4. Inheritance
    public class Customer : Orang
    {
        public Customer(string name) : base(name) { }

        // Overriding
        public override void ShowRole()
        {
            System.Console.WriteLine($"{Name} adalah Customer.");
        }
    }
}
