# Vehicle Rental Management System

## Project Overview

The Vehicle Rental Management System is a console-based application developed using C# and .NET. It allows users to manage vehicles, rent vehicles, return vehicles, search for vehicles, and maintain rental records using a MySQL database.

## Features

- View all vehicles
- Add cars and bikes
- Search vehicles by ID, brand, or model
- Rent vehicles
- Calculate rental charges
- Return rented vehicles
- View rental history
- View active rentals
- Rental summary
- MySQL database connectivity
- Data persistence

## Technologies Used

- C#
- .NET
- MySQL
- MySqlConnector
- Visual Studio Code
- ADO.NET-style database interaction

## OOP Concepts Used

- Classes and Objects
- Encapsulation
- Inheritance
- Abstraction
- Polymorphism
- Interfaces

## Database

The project uses MySQL for storing vehicle and rental information.

### Database Name

vehicle_rental_db

### Tables

- Vehicles
- Rentals

## How to Run

1. Install .NET SDK.
2. Install MySQL using XAMPP.
3. Start MySQL in XAMPP.
4. Create the database `vehicle_rental_db`.
5. Create the `Vehicles` and `Rentals` tables.
6. Open the project in Visual Studio Code.
7. Install the MySqlConnector package.
8. Run the following commands:

   ```bash
   dotnet restore
   dotnet run