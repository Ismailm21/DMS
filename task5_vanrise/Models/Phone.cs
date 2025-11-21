using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace task5_vanrise.Models
{
    public class Phone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Number { get; set; }

        // Foreign key property
        [ForeignKey("Device")]
        public int DeviceId { get; set; }

        // Navigation property
        public Device Device { get; set; }
    }
}