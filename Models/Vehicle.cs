using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VehicleManagementSystem.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Vehicle Name")]
        public required string Name { get; set; }
        
        [Required]
        [Display(Name = "Brand")]
        public required string Brand { get; set; }
        
        [Required]
        [Display(Name = "Model")]
        public required string Model { get; set; }
        
        [Required]
        [Display(Name = "Year")]
        public int Year { get; set; }
        
        [Required]
        [Display(Name = "Registration Number")]
        public required string RegistrationNumber { get; set; }
        
        [Display(Name = "Color")]
        public required string Color { get; set; }
        
        [Required]
        [Display(Name = "Status")]
        public VehicleStatus Status { get; set; }
        
        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }
        
        [Display(Name = "Purchase Price")]
        [DataType(DataType.Currency)]
        public decimal PurchasePrice { get; set; }
        
        [Display(Name = "Selling Price")]
        [DataType(DataType.Currency)]
        public decimal SellingPrice { get; set; }
        
        [Display(Name = "Daily Rental Rate")]
        [DataType(DataType.Currency)]
        public decimal DailyRentalRate { get; set; }
        
        // Computed property for backward compatibility
        public string VehicleName => Name;
        
        // Navigation properties
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
    
    public enum VehicleStatus
    {
        Available,
        Rented,
        Sold,
        Maintenance
    }
}
