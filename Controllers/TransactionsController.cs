using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using VehicleManagementSystem.Data;
using VehicleManagementSystem.Models;
using VehicleManagementSystem.ViewModels;

namespace VehicleManagementSystem.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.Transactions
                .Include(t => t.Vehicle)
                .Include(t => t.Customer)
                .Include(t => t.Employee)
                .ToListAsync();
                
            return View(transactions);
        }

        // GET: Transactions/Rentals
        public async Task<IActionResult> Rentals()
        {
            var rentals = await _context.Transactions
                .Where(t => t.Type == TransactionType.Rental)
                .Include(t => t.Vehicle)
                .Include(t => t.Customer)
                .Select(t => new RentalViewModel
                {
                    Brand = t.Vehicle.Brand,
                    Model = t.Vehicle.Model,
                    VehicleName = t.Vehicle.Name,
                    CustomerName = t.Customer.FullName,
                    RentalAmount = t.Amount
                })
                .ToListAsync();

            return View("~/Views/Rentals/Index.cshtml", rentals);
        }



        // GET: Transactions/Sales
        public async Task<IActionResult> Sales()
        {
            var sales = await _context.Transactions
                .Include(t => t.Vehicle)
                .Include(t => t.Customer)
                .Include(t => t.Employee)
                .Where(t => t.Type == TransactionType.Sale)
                .ToListAsync();
                
            return View("Index", sales);
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.Vehicle)
                .Include(t => t.Customer)
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }


        // GET: Transactions/Create
        public IActionResult Create()
        {
            ViewData["VehicleId"] = new SelectList(_context.Vehicles.Where(v => v.Status == VehicleStatus.Available), "Id", "Name");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            return View();
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Type,TransactionDate,VehicleId,CustomerId,EmployeeId,Amount,AdditionalCharges")] Transaction transaction)
        {
            if (!ModelState.IsValid)
            {
                // Debug error messages
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                TempData["ErrorMessages"] = string.Join(" | ", errors);

                ViewData["VehicleId"] = new SelectList(_context.Vehicles.Where(v => v.Status == VehicleStatus.Available), "Id", "Name", transaction.VehicleId);
                ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", transaction.CustomerId);
                ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", transaction.EmployeeId);
                return View(transaction);
            }

            var vehicle = await _context.Vehicles.FindAsync(transaction.VehicleId);
            if (vehicle != null)
            {
                vehicle.Status = transaction.Type == TransactionType.Rental ? VehicleStatus.Rented : VehicleStatus.Sold;
                _context.Update(vehicle);
            }

            _context.Add(transaction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            
            ViewData["VehicleId"] = new SelectList(_context.Vehicles, "Id", "Name", transaction.VehicleId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", transaction.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", transaction.EmployeeId);
            return View(transaction);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Type,TransactionDate,VehicleId,CustomerId,EmployeeId,Amount,StartDate,EndDate,ReturnDate,AdditionalCharges,Notes")] Transaction transaction)
        {
            if (id != transaction.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionExists(transaction.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["VehicleId"] = new SelectList(_context.Vehicles, "Id", "Name", transaction.VehicleId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", transaction.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", transaction.EmployeeId);
            return View(transaction);
        }

        // GET: Transactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.Vehicle)
                .Include(t => t.Customer)
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction != null)
            {
                // Update vehicle status if transaction is deleted
                var vehicle = await _context.Vehicles.FindAsync(transaction.VehicleId);
                if (vehicle != null)
                {
                    vehicle.Status = VehicleStatus.Available;
                    _context.Update(vehicle);
                }
                
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }
    }
}
// This code is part of a Vehicle Management System that handles transactions such as rentals and sales of vehicles.