namespace VehicleRentalManagementSystem
{
    public abstract class Vehicle
    {
        public int VehicleId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double RentPerDay { get; set; }
        public bool IsAvailable { get; set; }

        public Vehicle(int id, string brand, string model, double rentPerDay)
        {
            VehicleId = id;
            Brand = brand;
            Model = model;
            RentPerDay = rentPerDay;
            IsAvailable = true;
        }

        public abstract double CalculateRent(int days);

        public virtual void DisplayDetails()
        {
            Console.WriteLine($"ID: {VehicleId}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Rent Per Day: ₹{RentPerDay}");
            Console.WriteLine($"Status: {(IsAvailable ? "Available" : "Rented")}");
        }
    }
}