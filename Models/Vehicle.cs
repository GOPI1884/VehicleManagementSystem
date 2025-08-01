using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VehicleManagementSystem.Models
{
    public enum VehicleStatus
    {
        Available,
        Rented,
        InMaintenance,
        Sold
    }

    public class Vehicle
    {
        public int Id { get; set; }

        [Required]
        public string Brand { get; set; }

        [Required]
        public string VehicleName { get; set; }

        [Required]
        public string Model { get; set; }

        [Required]
        public string VC { get; set; }

        [Required]
        public string RegistrationNumber { get; set; }

        [Required]
        public string Color { get; set; }

        [Required]
        public VehicleStatus Status { get; set; }

        public string Name { get; set; }
        public int Year { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal DailyRentalRate { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
    }
}
