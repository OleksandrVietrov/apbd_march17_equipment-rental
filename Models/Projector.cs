namespace EquipmentRental.Models
{
    public class Projector : Equipment
    {
        public string QualityRes { get; set; }
        public int Lumens { get; set; }

        public Projector(string title, string desc, string res, int lum) : base(title, desc)
        {
            QualityRes = res;
            Lumens = lum;
        }

        public override string FetchDetails()
        {
            return $"Projector: {Title} - {QualityRes}, {Lumens} lumens";
        }
    }
}
