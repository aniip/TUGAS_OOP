using System;
using System.Collections.Generic;

namespace OOPMotor
{
    // Composition
    public class Showroom
    {
        private List<Motor> daftarMotor = new List<Motor>();

        public void AddMotor(Motor m)
        {
            daftarMotor.Add(m);
        }

        public void ShowAll()
        {
            Console.WriteLine("\nDaftar Motor:");
            foreach (var m in daftarMotor)
                Console.WriteLine("- " + m.ToString()); // Polymorphism (Overriding)
        }
    }
}
