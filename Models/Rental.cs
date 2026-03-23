using System;

namespace EquipmentRental.Models
{
    public class Rental
    {
        public Equipment Device { get; set; }
        public User RenterUser { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? TimeReturned { get; set; }
        public double PaidPenalty { get; set; }

        public Rental(Equipment device, User user, int durationDays)
        {
            Device = device;
            RenterUser = user;
            RentDate = DateTime.Now;
            DueDate = DateTime.Now.AddDays(durationDays);
            TimeReturned = null;
            PaidPenalty = 0;
        }

        public void RegisterReturn(double penaltyValue) 
        {
            TimeReturned = DateTime.Now;
            PaidPenalty = penaltyValue;
        }

        public bool CheckOverdue { get { return !TimeReturned.HasValue && DateTime.Now > DueDate; } }
    }
}
