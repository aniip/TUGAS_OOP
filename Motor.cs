namespace titipmotor
{
    // 1. Class & Object + 2. Constructor + 3. Encapsulation
    public class Motor
    {
        private string platNomor;   // Data Hiding
        private string merk;
        public bool IsRented { get; private set; }

        public Motor(string platNomor, string merk)
        {
            this.platNomor = platNomor;
            this.merk = merk;
            this.IsRented = false;
        }

        public string GetInfo()
        {
            return $"{platNomor} - {merk} " + (IsRented ? "(Dipinjam)" : "(Tersedia)");
        }

        public void Rent() => IsRented = true;
        public void Return() => IsRented = false;
    }
}
