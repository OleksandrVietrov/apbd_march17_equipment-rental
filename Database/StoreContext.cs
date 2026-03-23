using EquipmentRental.Models;
using System.Collections.Generic;

namespace EquipmentRental.Database
{
    public class StoreContext
    {
        private static StoreContext _globalDb;
        public static StoreContext GetInstance()
        {
            if (_globalDb == null)
            {
                _globalDb = new StoreContext();
            }
            return _globalDb;
        }

        public List<Equipment> Devices { get; } = new List<Equipment>();
        public List<User> AllUsers { get; } = new List<User>();
        public List<Rental> AllRentals { get; } = new List<Rental>();

        private StoreContext() { }
    }
}
