using System;
using System.Collections.Generic;
using System.Text;

namespace UberManagementSystem.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int RideId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
