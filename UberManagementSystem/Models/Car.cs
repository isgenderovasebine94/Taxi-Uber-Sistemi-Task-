using System;
using System.Collections.Generic;
using System.Text;

namespace UberManagementSystem.Models
{
    public class Car
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public string PlateNumber { get; set; }
        public string Model { get; set; }
    }
}
