using System.Collections.Generic;
using VehicleManagementSystem.Models;

namespace VehicleManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalVehicles { get; set; }
        public int AvailableVehicles { get; set; }
        public int RentedVehicles { get; set; }
        public int SoldVehicles { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalEmployees { get; set; }
        public required IEnumerable<Transaction> RecentTransactions { get; set; }
        public required decimal[] MonthlyRevenue { get; set; }
    }
}