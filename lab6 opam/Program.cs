using System;
using System.Collections.Generic;

namespace Task1_Vehicles
{
    public interface IRefuelable
    {
        void Refill();
    }

    public abstract class Vehicle
    {
        public string Brand { get; set; }
        public double Speed { get; set; }

        public Vehicle(string brand, double speed)
        {
            Brand = brand;
            Speed = speed;
        }

        public abstract void Move();
    }

    public class Car : Vehicle, IRefuelable
    {
        public Car(string brand, double speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"[Car] {Brand} їде по трасі. Швидкість: {Speed} км/год.");
        }

        public void Refill()
        {
            Console.WriteLine($"   -> {Brand}: Потрібно заправити бензином/дизелем.");
        }
    }

    public class Bicycle : Vehicle
    {
        public Bicycle(string brand, double speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"[Bicycle] {Brand} їде по велодоріжці. Швидкість: {Speed} км/год.");
        }
    }

    public class Airplane : Vehicle, IRefuelable
    {
        public Airplane(string brand, double speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"[Airplane] {Brand} летить у хмарах. Швидкість: {Speed} км/год.");
        }

        public void Refill()
        {
            Console.WriteLine($"   -> {Brand}: Заправка авіаційним гасом.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ЗАВДАННЯ 1: Поліморфізм транспорту ===\n");

            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("BMW X5", 130),
                new Bicycle("Ardis", 20),
                new Airplane("Mriya", 850),
                new Car("Audi A6", 140)
            };

            foreach (var v in vehicles)
            {
                v.Move();

                if (v is IRefuelable refuelable)
                {
                    refuelable.Refill();
                }
                Console.WriteLine("- - - - - - - - - -");
            }

            Console.ReadKey();
        }
    }
}