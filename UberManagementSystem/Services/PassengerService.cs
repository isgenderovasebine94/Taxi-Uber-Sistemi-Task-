using UberManagementSystem.Data;
using UberManagementSystem.Models;

namespace UberManagementSystem.Services
{
    public class PassengerService
    {
        private AppDbContext context = new AppDbContext();

        public void AddPassenger(Passenger passenger)
        {
            context.Passengers.Add(passenger);
            context.SaveChanges();
        }

        public List<Passenger> GetAllPassengers()
        {
            return context.Passengers.ToList();
        }
    }
}
