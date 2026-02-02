using UberManagementSystem.Models;
using UberManagementSystem.Services;

class Program
{
    static void Main()
    {
        PassengerService passengerService = new PassengerService();

        passengerService.AddPassenger(new Passenger
        {
            FullName = "Sebine Isgenderova",
            Phone = "0550000000"
        });

        var passengers = passengerService.GetAllPassengers();
        foreach (var p in passengers)
        {
            Console.WriteLine(p.FullName);
        }
    }
}


