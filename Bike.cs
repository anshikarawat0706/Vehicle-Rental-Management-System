namespace VehicleRentalManagementSystem
{
    public class Bike : Vehicle, IRentable
    {
        public int EngineCC { get; set; }

        public Bike(int id, string brand, string model, double rentPerDay, int engineCC)
            : base(id, brand, model, rentPerDay)
        {
            EngineCC = engineCC;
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
            Console.WriteLine($"Engine CC: {EngineCC}");
        }
    }
}