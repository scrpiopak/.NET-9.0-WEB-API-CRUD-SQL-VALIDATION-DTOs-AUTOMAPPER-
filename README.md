## .NET 9.0 WebAPI in VS Code
(1) Open terminal in VS Code and write:
dotnet new webapi -n EnterpriseApi
(2) cd EnterpriseApi
(3) verify version 
dotnet --version (9.0.314)
(4) Also check project file: EnterpriseApi.csproj, must have
<TargetFramework>net9.0</TargetFramework>

(5) Install Required Packages
## Entity Framework SQL Server
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.15

## EF Migrations
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9.0.15

## EF Tools
dotnet tool install --global dotnet-ef --version 9.0.15

## Swagger
dotnet add package Swashbuckle.AspNetCore --version 9.0.6

## run in terminal : dotnet restore

## Add connection string in appsettings.json

"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EnterpriseERP_DB;Trusted_Connection=True;TrustServerCertificate=True;"
}

## Register DbContext in Program.cs
(1) Add
using EnterpriseApi.Data;
using Microsoft.EntityFrameworkCore;

(2) Add
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

## Create folders and files
Models/User.cs
Data/AppDbContext.cs

## Create Database in SQL Server using DBeaver
name: EnterpriseERP_DB
donot create any table in this database

## Migration + Database
Run: dotnet ef migrations add InitialCreate
Then: dotnet ef database update

After these commands all  tables will be created in SQL Server database: EnterpriseERP_DB

## Create DTOs Folder and following files
(1) CreateUserDto.cs
(2) UpdateUserDto.cs
(3) UserResponseDto.cs

## Create Controllers Folder and following files
(1) UsersController.cs

## Change Program.cs as given in this project