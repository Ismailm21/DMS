using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace task5_vanrise.Models
{
    public class PhoneNumberReservation
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int PhoneNumberId { get; set; }
        public DateTime BED { get; set; }
        public DateTime? EED { get; set; }
        
        // For displaying in Angular
        public string Phone { get; set; }
    }
    
}