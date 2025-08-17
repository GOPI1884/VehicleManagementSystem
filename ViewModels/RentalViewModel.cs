namespace VehicleManagementSystem.ViewModels
{
    public class RentalViewModel
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string VehicleName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal RentalAmount { get; set; }
    }
}
