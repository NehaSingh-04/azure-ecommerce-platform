<div align="center">
<img width="100%" alt="Pink header" src="https://capsule-render.vercel.app/api?type=waving&color=F7B6C8&height=100&section=header" />

# ABC Retailers ♡
### Cloud-Based E-commerce Platform

![C#](https://img.shields.io/badge/C%23-F7B6C8?style=for-the-badge)
![.NET 8](https://img.shields.io/badge/.NET_8-E8D7FF?style=for-the-badge)
![Azure](https://img.shields.io/badge/Azure-F7B6C8?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-E8D7FF?style=for-the-badge)

</div>

## ౨ৎ Overview
ABC Retailers is an academic e-commerce web application for technology products, with customer shopping and administration interfaces. Originally developed for Cloud Development in 2025.

## ✧ Features
- Customer registration, login and profile management
- Product browsing and shopping cart management
- Checkout and order history
- Administrator product and order management
- Stock monitoring and revenue reporting
- Product image uploads

## ♡ Technology Stack
<img src="https://skillicons.dev/icons?i=cs,dotnet,azure,html,css,js,bootstrap,git&theme=light" />

| Technology | Purpose |
|---|---|
| C# and .NET 8 | Application logic and runtime |
| ASP.NET Core MVC | Web application architecture |
| Entity Framework Core 8 | Database access and migrations |
| SQL Server / Azure SQL | Relational data storage |
| Bootstrap, HTML, CSS, JavaScript | Web interface |

## ✦ Project Structure
```text
ABCRetailers/
├── Controllers/
├── Data/
├── Migrations/
├── Models/
├── Services/
├── Views/
├── wwwroot/
├── Properties/
├── Program.cs
├── appsettings.json
├── ABCRetailers.csproj
└── ABCRetailers.sln
```

## Getting Started
Install the .NET 8 SDK, SQL Server and the EF Core CLI (8.x). Open a PowerShell terminal in the repository root:

```powershell
cd ABCRetailers
$env:ConnectionStrings__DefaultConnection = "YOUR_OWN_SQL_SERVER_CONNECTION_STRING"
dotnet restore
dotnet ef database update
dotnet run
```

Use a local test database and open the URL printed in the terminal. Never commit real connection strings. The original Azure deployment has not been verified as active.

## Security & Limitations
This academic application uses plaintext password handling and is not suitable for production or real customer data. Use synthetic test data only. Review authentication and authorisation before deployment. The portfolio copy has blank database credentials; configure your own securely. Previous Git commits are not sanitised by replacing these files.

## Author
**Neha Singh** · [LinkedIn](https://www.linkedin.com/in/neha-singh12/) · [GitHub](https://github.com/NehaSingh-04)

<img width="100%" alt="Pink footer" src="https://capsule-render.vercel.app/api?type=waving&color=F7B6C8&height=80&section=footer" />
