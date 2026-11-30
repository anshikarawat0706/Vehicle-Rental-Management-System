namespace VehicleRentalManagementSystem
{
    public class Rental
    {
        public int RentalId { get; set; }
        public string CustomerName { get; set; }
        public Vehicle RentedVehicle { get; set; }
        public int RentalDays { get; set; }
        public double TotalCost { get; set; }
        public string RentalStatus { get; set; }

        public Rental(int rentalId, string customerName, Vehicle vehicle, int days)
        {
            RentalId = rentalId;
            CustomerName = customerName;
            RentedVehicle = vehicle;
            RentalDays = days;
            TotalCost = vehicle.CalculateRent(days);
            RentalStatus = "Active";
        }

        public void MarkReturned()
        {
            RentalStatus = "Returned";
        }

        public void DisplayRental()
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Rental ID: {RentalId}");
            Console.WriteLine($"Customer: {CustomerName}");
            Console.WriteLine($"Vehicle: {RentedVehicle.Brand} {RentedVehicle.Model}");
            Console.WriteLine($"Rental Days: {RentalDays}");
            Console.WriteLine($"Total Cost: ₹{TotalCost}");
            Console.WriteLine($"Rental Status: {RentalStatus}");
            Console.WriteLine("---------------------------------");
        }
    }
}