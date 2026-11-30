using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleRentalManagementSystem
{
    class Program
    {
        static List<Vehicle> vehicles = new List<Vehicle>();
        static List<Rental> rentals = new List<Rental>();

        static void Main(string[] args)
        {
            LoadApplicationData();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("   VEHICLE RENTAL MANAGEMENT SYSTEM");
                Console.WriteLine("======================================");
                Console.WriteLine("1. View All Vehicles");
                Console.WriteLine("2. Rent Vehicle");
                Console.WriteLine("3. View Rental Records");
                Console.WriteLine("4. Return Vehicle");
                Console.WriteLine("5. Add New Vehicle");
                Console.WriteLine("6. Search Vehicle");
                Console.WriteLine("7. View Active Rentals");
                Console.WriteLine("8. Rental Summary");
                Console.WriteLine("9. Exit");
                Console.WriteLine("======================================");

                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewVehicles();
                        break;

                    case "2":
                        RentVehicle();
                        break;

                    case "3":
                        ViewRentalRecords();
                        break;

                    case "4":
                        ReturnVehicle();
                        break;

                    case "5":
                        AddVehicle();
                        break;

                    case "6":
                        SearchVehicle();
                        break;

                    case "7":
                        ViewActiveRentals();
                        break;

                    case "8":
                        ViewRentalSummary();
                        break;

                    case "9":
                        SaveData();
                        Console.WriteLine("Thank you for using the system!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        static void LoadApplicationData()
        {
            AppData data = DataManager.LoadData();

            foreach (VehicleData item in data.Vehicles)
            {
                Vehicle vehicle;

                if (item.Type == "Car")
                {
                    vehicle = new Car(
                        item.VehicleId,
                        item.Brand,
                        item.Model,
                        item.RentPerDay,
                        item.Seats
                    );
                }
                else
                {
                    vehicle = new Bike(
                        item.VehicleId,
                        item.Brand,
                        item.Model,
                        item.RentPerDay,
                        item.EngineCC
                    );
                }

                vehicle.IsAvailable = item.IsAvailable;
                vehicles.Add(vehicle);
            }

            foreach (RentalData item in data.Rentals)
            {
                Vehicle rentedVehicle = vehicles.FirstOrDefault(
                    v => v.VehicleId == item.VehicleId
                );

                if (rentedVehicle != null)
                {
                    Rental rental = new Rental(
                        item.RentalId,
                        item.CustomerName,
                        rentedVehicle,
                        item.RentalDays
                    );

                    rental.TotalCost = item.TotalCost;
                    rental.RentalStatus = item.RentalStatus;

                    rentals.Add(rental);
                }
            }

            if (vehicles.Count == 0)
            {
                vehicles.Add(new Car(1, "Maruti", "Swift", 1500, 5));
                vehicles.Add(new Car(2, "Mahindra", "Thar", 2500, 4));
                vehicles.Add(new Bike(3, "Honda", "Activa", 500, 110));
                vehicles.Add(new Bike(4, "Royal Enfield", "Classic 350", 1000, 350));

                SaveData();
            }
        }

        static void ViewVehicles()
        {
            Console.Clear();
            Console.WriteLine("========== ALL VEHICLES ==========\n");

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayDetails();
                Console.WriteLine("--------------------------------");
            }
        }

        static void RentVehicle()
        {
            Console.Clear();

            Console.WriteLine("========== RENT VEHICLE ==========\n");

            ViewVehicles();

            Console.Write("\nEnter Vehicle ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Vehicle vehicle = vehicles.FirstOrDefault(
                v => v.VehicleId == id
            );

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found!");
                return;
            }

            if (!vehicle.IsAvailable)
            {
                Console.WriteLine("Vehicle is already rented!");
                return;
            }

            Console.Write("Enter Customer Name: ");
            string customerName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                Console.WriteLine("Customer name cannot be empty!");
                return;
            }

            Console.Write("Enter Rental Days: ");

            if (!int.TryParse(Console.ReadLine(), out int days) || days <= 0)
            {
                Console.WriteLine("Invalid rental days!");
                return;
            }

            double totalCost = vehicle.CalculateRent(days);

            Console.WriteLine("\n========== RENTAL DETAILS ==========");
            Console.WriteLine($"Vehicle: {vehicle.Brand} {vehicle.Model}");
            Console.WriteLine($"Days: {days}");
            Console.WriteLine($"Rent Per Day: ₹{vehicle.RentPerDay}");
            Console.WriteLine($"Total Cost: ₹{totalCost}");

            Console.Write("\nConfirm Rental (Y/N): ");
            string confirmation = Console.ReadLine();

            if (confirmation.ToUpper() == "Y")
            {
                IRentable rentable = (IRentable)vehicle;
                rentable.RentVehicle();

                int rentalId = rentals.Count == 0
                    ? 1
                    : rentals.Max(r => r.RentalId) + 1;

                Rental rental = new Rental(
                    rentalId,
                    customerName,
                    vehicle,
                    days
                );

                rentals.Add(rental);

                SaveData();

                Console.WriteLine("\nVehicle rented successfully!");
            }
            else
            {
                Console.WriteLine("Rental cancelled.");
            }
        }

        static void ViewRentalRecords()
        {
            Console.Clear();

            Console.WriteLine("========== RENTAL HISTORY ==========\n");

            if (rentals.Count == 0)
            {
                Console.WriteLine("No rental records found.");
                return;
            }

            foreach (Rental rental in rentals)
            {
                rental.DisplayRental();
            }
        }

        static void ReturnVehicle()
        {
            Console.Clear();

            Console.WriteLine("========== RETURN VEHICLE ==========\n");

            var activeRentals = rentals
                .Where(r => r.RentalStatus == "Active")
                .ToList();

            if (activeRentals.Count == 0)
            {
                Console.WriteLine("No active rentals found.");
                return;
            }

            foreach (Rental rental in activeRentals)
            {
                rental.DisplayRental();
            }

            Console.Write("Enter Vehicle ID to return: ");

            if (!int.TryParse(Console.ReadLine(), out int vehicleId))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Rental selectedRental = rentals.FirstOrDefault(
                r => r.RentedVehicle.VehicleId == vehicleId
                     && r.RentalStatus == "Active"
            );

            if (selectedRental == null)
            {
                Console.WriteLine("Active rental not found!");
                return;
            }

            IRentable rentable = (IRentable)selectedRental.RentedVehicle;
            rentable.ReturnVehicle();

            selectedRental.MarkReturned();

            SaveData();

            Console.WriteLine("\nVehicle returned successfully!");
        }

        static void AddVehicle()
        {
            Console.Clear();

            Console.WriteLine("========== ADD NEW VEHICLE ==========\n");

            Console.WriteLine("1. Add Car");
            Console.WriteLine("2. Add Bike");

            Console.Write("Select vehicle type: ");

            string type = Console.ReadLine();

            Console.Write("Enter Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Enter Model: ");
            string model = Console.ReadLine();

            Console.Write("Enter Rent Per Day: ");

            if (!double.TryParse(Console.ReadLine(), out double rent) || rent <= 0)
            {
                Console.WriteLine("Invalid rent amount!");
                return;
            }

            int id = vehicles.Count == 0
                ? 1
                : vehicles.Max(v => v.VehicleId) + 1;

            if (type == "1")
            {
                Console.Write("Enter Number of Seats: ");

                if (!int.TryParse(Console.ReadLine(), out int seats) || seats <= 0)
                {
                    Console.WriteLine("Invalid seat count!");
                    return;
                }

                vehicles.Add(new Car(id, brand, model, rent, seats));

                Console.WriteLine("\nCar added successfully!");
            }
            else if (type == "2")
            {
                Console.Write("Enter Engine CC: ");

                if (!int.TryParse(Console.ReadLine(), out int engineCC) || engineCC <= 0)
                {
                    Console.WriteLine("Invalid Engine CC!");
                    return;
                }

                vehicles.Add(new Bike(id, brand, model, rent, engineCC));

                Console.WriteLine("\nBike added successfully!");
            }
            else
            {
                Console.WriteLine("Invalid vehicle type!");
                return;
            }

            SaveData();
        }

        static void SearchVehicle()
        {
            Console.Clear();

            Console.WriteLine("========== SEARCH VEHICLE ==========\n");

            Console.Write("Enter ID, Brand or Model: ");

            string search = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(search))
            {
                Console.WriteLine("Search input cannot be empty!");
                return;
            }

            List<Vehicle> result = vehicles.Where(v =>
                v.VehicleId.ToString() == search
                || v.Brand.Contains(search, StringComparison.OrdinalIgnoreCase)
                || v.Model.Contains(search, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (result.Count == 0)
            {
                Console.WriteLine("No vehicle found!");
                return;
            }

            foreach (Vehicle vehicle in result)
            {
                vehicle.DisplayDetails();
                Console.WriteLine("--------------------------------");
            }
        }

        static void ViewActiveRentals()
        {
            Console.Clear();

            Console.WriteLine("========== ACTIVE RENTALS ==========\n");

            List<Rental> activeRentals = rentals
                .Where(r => r.RentalStatus == "Active")
                .ToList();

            if (activeRentals.Count == 0)
            {
                Console.WriteLine("No active rentals.");
                return;
            }

            foreach (Rental rental in activeRentals)
            {
                rental.DisplayRental();
            }
        }

        static void ViewRentalSummary()
        {
            Console.Clear();

            Console.WriteLine("========== RENTAL SUMMARY ==========\n");

            int totalVehicles = vehicles.Count;

            int availableVehicles = vehicles.Count(
                v => v.IsAvailable
            );

            int rentedVehicles = vehicles.Count(
                v => !v.IsAvailable
            );

            int totalRentalRecords = rentals.Count;

            int activeRentals = rentals.Count(
                r => r.RentalStatus == "Active"
            );

            int completedRentals = rentals.Count(
                r => r.RentalStatus == "Returned"
            );

            double totalRevenue = rentals
                .Where(r => r.RentalStatus == "Returned")
                .Sum(r => r.TotalCost);

            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Total Vehicles       : {totalVehicles}");
            Console.WriteLine($"Available Vehicles  : {availableVehicles}");
            Console.WriteLine($"Rented Vehicles     : {rentedVehicles}");
            Console.WriteLine($"Total Rental Records: {totalRentalRecords}");
            Console.WriteLine($"Active Rentals      : {activeRentals}");
            Console.WriteLine($"Completed Rentals   : {completedRentals}");
            Console.WriteLine($"Total Revenue       : ₹{totalRevenue}");
            Console.WriteLine("--------------------------------------");
        }

        static void SaveData()
        {
            DataManager.SaveData(vehicles, rentals);
        }
    }
}