using System;
using Week5_OOP_Workshop;
using InheritanceVehicle = Week5_OOP_Workshop.week5.Task2;
using AbstractionVehicle = Week5_OOP_Workshop.week5.Task4;

namespace Week5_OOP_Workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TASK 1: ENCAPSULATION ===");
            var account = new BankAccount("ACC-1001", 500);
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            account.Deposit(250);
            account.Withdraw(150);
            Console.WriteLine($"Remaining Balance: {account.Balance:C}\n");

            Console.WriteLine("=== TASK 2: INHERITANCE ===");
            var car = new InheritanceVehicle.Car("Toyota", 180, 5);
            var motorcycle = new InheritanceVehicle.Motorcycle("Yamaha", 140, false);
            car.Start();
            car.DisplayInfo();
            car.Stop();
            motorcycle.Start();
            motorcycle.DisplayInfo();
            motorcycle.Stop();
            Console.WriteLine();

            Console.WriteLine("=== TASK 3A: POLYMORPHISM (OVERLOADING) ===");
            var printer = new Printer();
            printer.Print("Hello Rider!");
            printer.Print(42);
            printer.Print("Repeating line", 3);
            Console.WriteLine();

            Console.WriteLine("=== TASK 3B: POLYMORPHISM (OVERRIDING & SEALED) ===");
            Teacher nepaliTeacher = new NepaliTeacher("Aarav");
            Teacher englishTeacher = new EnglishTeacher("Sarah");
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();
            Console.WriteLine();

            Console.WriteLine("=== TASK 4: ABSTRACTION ===");
            AbstractionVehicle.Vehicle absCar = new AbstractionVehicle.Car();
            AbstractionVehicle.Vehicle absBike = new AbstractionVehicle.Bike();
            absCar.Display();
            absCar.StartEngine();
            absCar.StopEngine();
            absBike.Display();
            absBike.StartEngine();
            absBike.StopEngine();
            Console.WriteLine();

            Console.WriteLine("=== TASK 5: ELECTRONICS STORE ===");
            var store = new ElectronicsStore();
            var laptop = new Laptop("Dell", 1200);
            var phone = new Smartphone("Samsung", 899);
            store.AddDevice(laptop);
            store.AddDevice(phone);
            store.ShowAllDeviceDetails();
        }
    }
}