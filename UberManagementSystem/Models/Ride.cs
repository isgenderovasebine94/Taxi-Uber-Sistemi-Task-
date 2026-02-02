using System;
using System.Collections.Generic;
using System.Text;

namespace UberManagementSystem.Models
{
    public class Ride
    {
        public int Id { get; set; }
        public int PassengerId { get; set; }
        public int DriverId { get; set; }
        public string StartLocation { get; set; }
        public string EndLocation { get; set; }
        public decimal Price { get; set; }
    }
}
