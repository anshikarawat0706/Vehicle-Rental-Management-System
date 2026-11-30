namespace VehicleRentalManagementSystem
{
    public class Car : Vehicle, IRentable
    {
        public int Seats { get; set; }

        public Car(int id, string brand, string model, double rentPerDay, int seats)
            : base(id, brand, model, rentPerDay)
        {
            Seats = seats;
        }

        public override double CalculateRent(int days)
        {
            return RentPerDay * days;
        }

        public void RentVehicle()
        {
            IsAvailable = false;
        }

        public void ReturnVehicle()
        {
            IsAvailable = true;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}