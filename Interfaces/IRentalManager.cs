using EquipmentRental.Models;
using System.Collections.Generic;

namespace EquipmentRental.Interfaces
{
    public interface IRentalManager
    {
        void InsertUser(User user);
        void InsertEquipment(Equipment eq);
        List<Equipment> RetrieveAllEquipment();
        List<Equipment> RetrieveAvailableEquipment();

        void ProcessRental(int uId, int eqId, int rentDays);
        double ProcessReturn(int eqId);
    }
}
