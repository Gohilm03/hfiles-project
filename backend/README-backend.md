# Backend (HFilesApi)

## Requirements
- .NET 8 SDK
- MySQL

## Setup
1. Edit `appsettings.json` and set your MySQL password in ConnectionStrings:Default
2. Run the SQL in `../db-init.sql` to create DB and tables.
3. Open `backend` (the project) in Visual Studio or VS Code.
4. Restore packages: `dotnet restore`
5. Run: `dotnet run` or use Visual Studio run button.
6. The API will be available at the port shown in console (e.g., https://localhost:7130). Update frontend base URL if needed.
