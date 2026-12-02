using System;
using System.Collections.Generic;

namespace Week5_OOP_Workshop
{
    public abstract class ElectronicDevice
    {
        private string brand;
        private double price;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                    price = value;
                else
                    Console.WriteLine("Price cannot be negative.");
            }
        }

        protected ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        public abstract void ShowInfo();
    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price) { }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery is turned on and ready.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop -> Brand: {Brand}, Price: {Price:C}");
        }
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price) { }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera is now enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone -> Brand: {Brand}, Price: {Price:C}");
        }
    }

    public class ElectronicsStore
    {
        private readonly List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Added {device.Brand} to the store.");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed {device.Brand} from the store.");
            }
            else
            {
                Console.WriteLine($"Device {device.Brand} not found in the store.");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("\n--- Store Inventory ---");
            foreach (var device in devices)
            {
                device.ShowInfo();

                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone smartphone)
                {
                    smartphone.EnableCamera();
                }
            }
        }
    }
}