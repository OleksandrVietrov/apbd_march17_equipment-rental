namespace EquipmentRental.Models
{
    public class Camera : Equipment
    {
        public int MpCount { get; set; }
        public bool IncludesLens { get; set; }

        public Camera(string title, string desc, int mp, bool lens) : base(title, desc)
        {
            MpCount = mp;
            IncludesLens = lens;
        }

        public override string FetchDetails()
        {
            string strLens = "No";
            if (IncludesLens) 
            {
                strLens = "Yes";
            }
            return $"Camera: {Title} ({MpCount} Megapixels, Has Lens: {strLens})";
        }
    }
}
