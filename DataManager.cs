using System;
using System.Collections.Generic;
using MySqlConnector;

namespace VehicleRentalManagementSystem
{
    public static class DataManager
    {
        private static string connectionString =
            "Server=localhost;Database=vehicle_rental_db;Uid=root;Pwd=;";

        public static AppData LoadData()
        {
            AppData data = new AppData();

            using MySqlConnection connection =
                new MySqlConnection(connectionString)
            {
            };

            connection.Open();

            string vehicleQuery = "SELECT * FROM Vehicles";

            using (MySqlCommand command =
                new MySqlCommand(vehicleQuery, connection))
            {
                using MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    VehicleData vehicle = new VehicleData();

                    vehicle.VehicleId = Convert.ToInt32(reader["VehicleId"]);
                    vehicle.Brand = reader["Brand"].ToString();
                    vehicle.Model = reader["Model"].ToString();
                    vehicle.RentPerDay = Convert.ToDouble(reader["RentPerDay"]);
                    vehicle.IsAvailable = Convert.ToBoolean(reader["IsAvailable"]);
                    vehicle.Type = reader["VehicleType"].ToString();
                    vehicle.Seats = Convert.ToInt32(reader["Seats"]);
                    vehicle.EngineCC = Convert.ToInt32(reader["EngineCC"]);

                    data.Vehicles.Add(vehicle);
                }
            }

            string rentalQuery = "SELECT * FROM Rentals";

            using (MySqlCommand command =
                new MySqlCommand(rentalQuery, connection))
            {
                using MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    RentalData rental = new RentalData();

                    rental.RentalId = Convert.ToInt32(reader["RentalId"]);
                    rental.CustomerName = reader["CustomerName"].ToString();
                    rental.VehicleId = Convert.ToInt32(reader["VehicleId"]);
                    rental.RentalDays = Convert.ToInt32(reader["RentalDays"]);
                    rental.TotalCost = Convert.ToDouble(reader["TotalCost"]);
                    rental.RentalStatus = reader["RentalStatus"].ToString();

                    data.Rentals.Add(rental);
                }
            }

            return data;
        }

        public static void SaveData(
            List<Vehicle> vehicles,
            List<Rental> rentals)
        {
            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            using MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // Delete old rental records first
                ExecuteQuery(
                    connection,
                    transaction,
                    "DELETE FROM Rentals"
                );

                // Delete old vehicles
                ExecuteQuery(
                    connection,
                    transaction,
                    "DELETE FROM Vehicles"
                );

                // Save vehicles
                foreach (Vehicle vehicle in vehicles)
                {
                    string type = vehicle is Car ? "Car" : "Bike";

                    int seats = vehicle is Car car ? car.Seats : 0;

                    int engineCC = vehicle is Bike bike ? bike.EngineCC : 0;

                    string query = @"
                        INSERT INTO Vehicles
                        (VehicleId, Brand, Model, RentPerDay,
                         IsAvailable, VehicleType, Seats, EngineCC)
                        VALUES
                        (@id, @brand, @model, @rent,
                         @available, @type, @seats, @engineCC)
                    ";

                    using MySqlCommand command =
                        new MySqlCommand(query, connection, transaction);

                    command.Parameters.AddWithValue("@id", vehicle.VehicleId);
                    command.Parameters.AddWithValue("@brand", vehicle.Brand);
                    command.Parameters.AddWithValue("@model", vehicle.Model);
                    command.Parameters.AddWithValue("@rent", vehicle.RentPerDay);
                    command.Parameters.AddWithValue("@available", vehicle.IsAvailable);
                    command.Parameters.AddWithValue("@type", type);
                    command.Parameters.AddWithValue("@seats", seats);
                    command.Parameters.AddWithValue("@engineCC", engineCC);

                    command.ExecuteNonQuery();
                }

                // Save rental records
                foreach (Rental rental in rentals)
                {
                    string query = @"
                        INSERT INTO Rentals
                        (RentalId, CustomerName, VehicleId,
                         RentalDays, TotalCost, RentalStatus)
                        VALUES
                        (@id, @customer, @vehicleId,
                         @days, @cost, @status)
                    ";

                    using MySqlCommand command =
                        new MySqlCommand(query, connection, transaction);

                    command.Parameters.AddWithValue("@id", rental.RentalId);
                    command.Parameters.AddWithValue("@customer", rental.CustomerName);
                    command.Parameters.AddWithValue("@vehicleId",
                        rental.RentedVehicle.VehicleId);
                    command.Parameters.AddWithValue("@days", rental.RentalDays);
                    command.Parameters.AddWithValue("@cost", rental.TotalCost);
                    command.Parameters.AddWithValue("@status", rental.RentalStatus);

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static void ExecuteQuery(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string query)
        {
            using MySqlCommand command =
                new MySqlCommand(query, connection, transaction);

            command.ExecuteNonQuery();
        }
    }

    public class AppData
    {
        public List<VehicleData> Vehicles { get; set; }
            = new List<VehicleData>();

        public List<RentalData> Rentals { get; set; }
            = new List<RentalData>();
    }

    public class VehicleData
    {
        public int VehicleId { get; set; }

        public string Brand { get; set; } = "";

        public string Model { get; set; } = "";

        public double RentPerDay { get; set; }

        public bool IsAvailable { get; set; }

        public string Type { get; set; } = "";

        public int Seats { get; set; }

        public int EngineCC { get; set; }
    }

    public class RentalData
    {
        public int RentalId { get; set; }

        public string CustomerName { get; set; } = "";

        public int VehicleId { get; set; }

        public int RentalDays { get; set; }

        public double TotalCost { get; set; }

        public string RentalStatus { get; set; } = "";
    }
}