namespace OOPMotor
{
    // Class & Object + Constructor + Encapsulation & Data Hiding
    public class Motor
    {
        private string jenis;   // data hiding
        private string merk;

        public Motor(string jenis, string merk) // Constructor
        {
            this.jenis = jenis;
            this.merk = merk;
        }

        public string GetInfo() // Encapsulation (akses data lewat method)
        {
            return $"{jenis} - {merk}";
        }
    }
}
