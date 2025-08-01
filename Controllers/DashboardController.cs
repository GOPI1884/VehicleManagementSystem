using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleManagementSystem.Data;
using VehicleManagementSystem.Models;
using VehicleManagementSystem.ViewModels;

namespace VehicleManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Dashboard
        public async Task<IActionResult> Index()
        {
            var dashboardViewModel = new DashboardViewModel
            {
                TotalVehicles = await _context.Vehicles.CountAsync(),
                AvailableVehicles = await _context.Vehicles.CountAsync(v => v.Status == VehicleStatus.Available),
                RentedVehicles = await _context.Vehicles.CountAsync(v => v.Status == VehicleStatus.Rented),
                SoldVehicles = await _context.Vehicles.CountAsync(v => v.Status == VehicleStatus.Sold),
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalEmployees = await _context.Employees.CountAsync(),
                RecentTransactions = await _context.Transactions
                    .Include(t => t.Vehicle)
                    .Include(t => t.Customer)
                    .Include(t => t.Employee)
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(10)
                    .ToListAsync(),
                MonthlyRevenue = await GetMonthlyRevenue()
            };
            
            return View(dashboardViewModel);
        }
        
        private async Task<decimal[]> GetMonthlyRevenue()
        {
            var currentYear = DateTime.Now.Year;
            var revenue = new decimal[12];
            
            var transactions = await _context.Transactions
                .Where(t => t.TransactionDate.Year == currentYear)
                .ToListAsync();
                
            foreach (var transaction in transactions)
            {
                var month = transaction.TransactionDate.Month - 1; // 0-based index
                revenue[month] += transaction.Amount + transaction.AdditionalCharges;
            }
            
            return revenue;
        }
    }
}