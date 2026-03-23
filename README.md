# apbd_march17_equipment-rental

## Project Overview
This is a C# console application designed for an equipment rental service. The objective is to manage users (students and employees), track available equipment (laptops, projectors, cameras), and handle rental and return lifecycle, including calculating any late return fees.

## Design Decisions
1. Separation of Concerns: The project is split into Models, Interfaces, Database mock, and Service logic. `Program.cs` is used for testing scenarios.

2. SOLID Principles: Each class has a single responsibility. Interfaces are used to abstract the rental service operations (`IRentalManager`) from the implementation (`RentalStore`), ensuring low coupling.

3. Data Storage: An in-memory mock database (`StoreContext`) follows singleton pattern, ensuring all service logic accesses the exact same list of users, devices, and rentals

4. Inheritance & Hierarchy: `User` acts as the base class for `Student` and `Employee`, similarly, `Equipment` is the base class for `Laptop`, `Projector`, and `Camera`

## Execution
Run `dotnet run` inside the project folder.