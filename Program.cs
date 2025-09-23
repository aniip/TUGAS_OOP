using System;
using System.Collections.Generic;

namespace OOPMotor
{
    class Program
    {
        // Polymorphism (Overloading)
        static void Tampilkan(string pesan)
        {
            Console.WriteLine(pesan);
        }

        static void Tampilkan(List<Motor> motors)
        {
            Console.WriteLine("\nMotor dalam List:");
            foreach (var m in motors)
                Console.WriteLine("- " + m.GetInfo());
        }

        static void Main(string[] args)
        {
            // Object dari turunan Motor
            Sport m1 = new Sport("Yamaha R15");
            Matic m2 = new Matic("Honda Vario");

            // Composition (Showroom punya daftar motor)
            Showroom showroom = new Showroom();
            showroom.AddMotor(m1);
            showroom.AddMotor(m2);

            // Tampilkan semua motor
            showroom.ShowAll();

            // Polymorphism (Overloading)
            Tampilkan("Halo Baginda Hanif, ini motor pilihanmu:");
            Tampilkan(new List<Motor> { m1, m2 });
        }
    }
}
