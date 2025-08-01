using System;
using System.ComponentModel.DataAnnotations;

namespace VehicleManagementSystem.Models
{
    public class Transaction
    {
        public Transaction()
        {
            // Empty constructor - no null! assignments needed for nullable properties
        }
        
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Transaction Type")]
        public TransactionType Type { get; set; }
        
        [Required]
        [Display(Name = "Transaction Date")]
        [DataType(DataType.DateTime)]
        public DateTime TransactionDate { get; set; }
        
        [Required]
        [Display(Name = "Vehicle")]
        public int VehicleId { get; set; }
        public virtual required Vehicle Vehicle { get; set; }
        
        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }
        public virtual required Customer Customer { get; set; }
        
        [Required]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }
        public virtual required Employee Employee { get; set; }
        
        [Display(Name = "Amount")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }
        
        [Display(Name = "Additional Charges")]
        [DataType(DataType.Currency)]
        public decimal AdditionalCharges { get; set; }
        
        // Add any other missing properties that were in your original model
        // For rentals
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
        
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
        
        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }
        
        [Display(Name = "Notes")]
        public required string Notes { get; set; }
    }
    
    public enum TransactionType
    {
        Rental,
        Sale
    }
}