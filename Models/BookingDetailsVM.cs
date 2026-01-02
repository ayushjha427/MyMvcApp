namespace TraviyoBookingDemo.Models
{
    public class BookingDetailsVM
    {
        public int BookingId { get; set; }
        public PackageVM Package { get; set; }
        public List<PassengerVM> Passengers { get; set; }
        public PriceVM Price { get; set; }
        public string Status { get; set; }
    }

    public class PackageVM
    {
        public string PackageName { get; set; }
        public DateTime TravelDate { get; set; }
        public int Nights { get; set; }
    }

    public class PassengerVM
    {
        public string FullName { get; set; }
        public int Age { get; set; }
    }

    public class PriceVM
    {
        public decimal BaseFare { get; set; }
        public decimal Tax { get; set; }
        public decimal Total => BaseFare + Tax;
    }
}
