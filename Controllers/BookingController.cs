using Microsoft.AspNetCore.Mvc;
using TraviyoBookingDemo.Models;

namespace TraviyoBookingDemo.Controllers
{
    public class BookingController : Controller
    {
        public IActionResult Details()
        {
            var model = new BookingDetailsVM
            {
                BookingId = 101,
                Status = "Pending",
                Package = new PackageVM
                {
                    PackageName = "Goa Holiday Package",
                    TravelDate = DateTime.Today.AddDays(10),
                    Nights = 4
                },
                Passengers = new List<PassengerVM>
                {
                    new() { FullName = "Ayush Kumar Jha", Age = 24 },
                    new() { FullName = "Rahul Verma", Age = 26 }
                },
                Price = new PriceVM
                {
                    BaseFare = 30000,
                    Tax = 4500
                }
            };

            return View(model);
        }
    }
}
