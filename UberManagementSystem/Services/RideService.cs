using UberManagementSystem.Data;
using UberManagementSystem.Models;

namespace UberManagementSystem.Services
{
    public class RideService
    {
        private AppDbContext context = new AppDbContext();

        public void CreateRide(Ride ride)
        {
            context.Rides.Add(ride);
            context.SaveChanges();
        }

        public List<Ride> GetAllRides()
        {
            return context.Rides.ToList();
        }
    }
}