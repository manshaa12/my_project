using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Vehicle is Starting....");
        }
    }
    class Car : Vehicle
    {
        public void PlayMusic()
        {
            Console.WriteLine("Car is playing music");
        }
    }
    class Bike : Vehicle
    {
        public void KickStart()
        {
            Console.WriteLine("Bike is kick starting");
        }
    }
}
