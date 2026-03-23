using EquipmentRental.Models;
using EquipmentRental.Service;
using EquipmentRental.Database;
using System;

var globalDb = StoreContext.GetInstance();
var storeService = new RentalStore();

var laptop1 = new Laptop("Lenovo ThinkPad", "Business laptop", 32, 14.0);
var proj1 = new Projector("Sony VPL", "Home Cinema", "1920x1080", 2500);
var cam1 = new Camera("Sony Alpha", "Mirrorless", 33, false);

storeService.InsertEquipment(laptop1);
storeService.InsertEquipment(proj1);
storeService.InsertEquipment(cam1);

var studentUser = new Student("Alice", "Johnson");
var staffUser = new Employee("Bob", "Williams");

storeService.InsertUser(studentUser);
storeService.InsertUser(staffUser);

Console.WriteLine("\n--- Testing valid rental flow ---");
storeService.ProcessRental(studentUser.Id, laptop1.Id, 10);
Console.WriteLine($"Device {laptop1.Title} rented out to {studentUser.FirstName}");

Console.WriteLine("\n--- Testing unavailable device ---");
try
{
    storeService.DisableDevice(proj1.Id);
    storeService.ProcessRental(staffUser.Id, proj1.Id, 3);
}
catch (Exception ex)
{
    Console.WriteLine("Caught exception: " + ex.Message);
}

Console.WriteLine("\n--- Testing limit exceeded ---");
try
{
    var laptop2 = new Laptop("MacBook Air", "Lightweight", 8, 13.3);
    var cam2 = new Camera("Nikon Z50", "Entry level", 20, true);
    storeService.InsertEquipment(laptop2);
    storeService.InsertEquipment(cam2);

    storeService.ProcessRental(studentUser.Id, laptop2.Id, 5);
    storeService.ProcessRental(studentUser.Id, cam2.Id, 5);
}
catch (Exception error)
{
    Console.WriteLine($"Caught exception: {error.Message}");
}

Console.WriteLine("\n--- Testing late return and fees ---");
foreach (Rental r in globalDb.AllRentals)
{
    if (r.RenterUser.Id == studentUser.Id && r.TimeReturned == null)
    {
        r.DueDate = DateTime.Now.AddDays(-5);
        break;
    }
}

double feePaid = storeService.ProcessReturn(laptop1.Id);
Console.WriteLine("Lenovo ThinkPad returned. Fee charged: " + feePaid.ToString("C"));

Console.WriteLine("\n--- Final Checks ---");
storeService.PrintLateRentals();
storeService.PrintStatistics();




