using EquipmentRental.Database;
using EquipmentRental.Interfaces;
using EquipmentRental.Models;
using System;
using System.Collections.Generic;

namespace EquipmentRental.Service
{
    public class RentalStore : IRentalManager
    {
        private StoreContext storage = StoreContext.GetInstance();
        private double FeePerDay = 15.0;

        public void InsertUser(User user)
        {
            storage.AllUsers.Add(user);
        }

        public void InsertEquipment(Equipment eq)
        {
            storage.Devices.Add(eq);
        }

        public List<Equipment> RetrieveAllEquipment()
        {
            return storage.Devices;
        }

        public List<Equipment> RetrieveAvailableEquipment()
        {
            List<Equipment> freeItems = new List<Equipment>();
            foreach (Equipment device in storage.Devices)
            {
                if (device.Available == true)
                {
                    freeItems.Add(device);
                }
            }
            return freeItems;
        }

        public void ProcessRental(int uId, int eqId, int rentDays)
        {
            User targetUser = null;
            foreach (User u in storage.AllUsers)
            {
                if (u.Id == uId)
                {
                    targetUser = u;
                    break;
                }
            }

            Equipment targetDevice = null;
            foreach (Equipment d in storage.Devices)
            {
                if (d.Id == eqId)
                {
                    targetDevice = d;
                    break;
                }
            }

            if (targetUser == null)
            {
                throw new Exception("Error: User does not exist.");
            }
            if (targetDevice == null)
            {
                throw new Exception("Error: Device does not exist.");
            }

            if (targetDevice.Available == false)
            {
                throw new Exception("Error: Device is not available right now.");
            }

            int currentRentals = 0;
            foreach (Rental rent in storage.AllRentals)
            {
                if (rent.RenterUser.Id == uId && rent.TimeReturned == null)
                {
                    currentRentals++;
                }
            }

            if (currentRentals >= targetUser.RentalLimit)
            {
                throw new Exception("Error: This user has reached their rental limit.");
            }

            targetDevice.Available = false;
            Rental createdRental = new Rental(targetDevice, targetUser, rentDays);
            storage.AllRentals.Add(createdRental);
        }

        public double ProcessReturn(int eqId)
        {
            Rental activeRent = null;
            foreach (Rental rent in storage.AllRentals)
            {
                if (rent.Device.Id == eqId && rent.TimeReturned == null)
                {
                    activeRent = rent;
                    break;
                }
            }

            if (activeRent == null)
            {
                throw new Exception("Error: No active rental found for this device.");
            }

            double totalFee = 0;
            if (DateTime.Now > activeRent.DueDate)
            {
                TimeSpan diff = DateTime.Now - activeRent.DueDate;
                int daysLate = (int)Math.Ceiling(diff.TotalDays);
                if (daysLate > 0)
                {
                    totalFee = daysLate * FeePerDay;
                }
            }

            activeRent.RegisterReturn(totalFee);
            activeRent.Device.Available = true;
            return totalFee;
        }

        public void PrintStatistics()
        {
            Console.WriteLine("--- System Statistics ---");
            Console.WriteLine($"Registered Devices: {storage.Devices.Count}");
            Console.WriteLine($"Registered Users: {storage.AllUsers.Count}");
            
            int activeCounter = 0;
            foreach (Rental r in storage.AllRentals)
            {
                if (r.TimeReturned == null) 
                {
                    activeCounter++;
                }
            }
            Console.WriteLine($"Active Rentals: {activeCounter}");
        }

        public void PrintLateRentals()
        {
            Console.WriteLine("--- Late Rentals ---");
            bool isFound = false;
            foreach (Rental rent in storage.AllRentals)
            {
                if (rent.TimeReturned == null && DateTime.Now > rent.DueDate)
                {
                    Console.WriteLine($"Warning: {rent.Device.Title} rented by {rent.RenterUser.FirstName} {rent.RenterUser.LastName} is late!");
                    isFound = true;
                }
            }
            if (isFound == false)
            {
                Console.WriteLine("All rentals are on time.");
            }
        }

        public void DisableDevice(int eqId)
        {
            foreach (Equipment d in storage.Devices)
            {
                if (d.Id == eqId)
                {
                    d.Available = false;
                    break;
                }
            }
        }
    }
}
