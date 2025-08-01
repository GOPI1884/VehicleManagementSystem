using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VehicleManagementSystem.Models
{
    public class Customer
    {
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "First Name")]
        public required string FirstName { get; set; }
        
        [Required]
        [Display(Name = "Last Name")]
        public required string LastName { get; set; }
        
        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";
        
        [Required]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        
        [Display(Name = "Age")]
        public int Age => CalculateAge(DateOfBirth);
        
        [Required]
        [Display(Name = "Gender")]
        public required string Gender { get; set; }
        
        [Required]
        [Display(Name = "Address")]
        public required string Address { get; set; }
        
        [Required]
        [Display(Name = "Phone Number")]
        [DataType(DataType.PhoneNumber)]
        public required string PhoneNumber { get; set; }
        
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        
        [Display(Name = "Insurance ID")]
        public required string InsuranceId { get; set; }
        
        [Display(Name = "Insurance Company")]
        public required string InsuranceCompany { get; set; }
        
        // Navigation properties
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        
        private int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}