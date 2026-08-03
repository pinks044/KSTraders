namespace KSTraders.Models.Location
{
    public class CountryLookupModel
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; } = string.Empty;
    }

    public class StateLookupModel
    {
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string StateName { get; set; } = string.Empty;
    }

    public class CityLookupModel
    {
        public int CityId { get; set; }
        public int StateId { get; set; }
        public string CityName { get; set; } = string.Empty;
    }

    public class PincodeLookupModel
    {
        public string Pincode { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
    }
}
