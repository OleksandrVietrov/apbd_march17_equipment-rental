using EquipmentRental.Enum;
using System;

namespace EquipmentRental.Models
{
    public abstract class Equipment
    {
        private static int _autoId = 1;

        public int Id { get; }

        public string Title { get; set; }

        public string Description { get; set; }

        public bool Available { get; set; } = true;

        public DeviceState State { get; set; }

        public DateTime DateAdded { get; set; }

        public Equipment(string title, string desc) 
        {
            Id = _autoId++;
            Title = title;
            Description = desc;
        }

        public abstract string FetchDetails();
    }
}
