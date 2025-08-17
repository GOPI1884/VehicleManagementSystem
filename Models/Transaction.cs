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
        
        
        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }
        
        
        [Required]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }
        
        
        [Required]
        [Display(Name = "Amount")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }
        
        [Display(Name = "Additional Charges")]
        [DataType(DataType.Currency)]
        public decimal AdditionalCharges { get; set; }
        
        // Navigation properties
        public Vehicle? Vehicle { get; set; }
        public Customer? Customer { get; set; }
        public Employee? Employee { get; set; }
    }
    
    public enum TransactionType
    {
        Rental,
        Sale
    }
}