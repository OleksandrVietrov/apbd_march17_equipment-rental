namespace EquipmentRental.Models
{
    public class Laptop : Equipment
    {
        public int MemoryGB { get; set; }
        public double DisplaySize { get; set; }

        public Laptop(string title, string desc, int mem, double display) : base(title, desc)
        {
            MemoryGB = mem;
            DisplaySize = display;
        }

        public override string FetchDetails()
        {
            return $"Laptop: {Title} ({MemoryGB}GB RAM, {DisplaySize}\")";
        }
    }
}
