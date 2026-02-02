using System;
using System.Collections.Generic;
using System.Text;

namespace UberManagementSystem.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public int RideId { get; set; }
        public int Score { get; set; }
    }
}
