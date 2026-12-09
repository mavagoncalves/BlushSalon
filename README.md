<p align="center"><img src="docs/logo.svg" width="80" alt=""></p>
<h1 align="center">Blush Salon</h1>
<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-9D4561?style=flat-square"> <img alt="Blazor" src="https://img.shields.io/badge/Blazor-9D4561?style=flat-square"> <img alt="EF Core · SQLite" src="https://img.shields.io/badge/EF%20Core%20%C2%B7%20SQLite-9D4561?style=flat-square"></p>

Book a salon visit, manage the appointment calendar and review monthly treatment revenue.

## Features

- Browse treatments and request a time with a stylist.
- Manage workers, services and bookings from the administrator view.
- Review completed visits at the price recorded when booked.

A small hair salon booking app built with Blazor, ASP.NET Core Identity and EF Core SQLite. Prices are in Swedish kronor and appointment times are local to Sweden.

## Run locally

Install the .NET 10 SDK. Open PowerShell in the folder containing `BlushSalon.csproj` and run:

```powershell
$env:AdminEmail = "owner@blush.example"
$password = Read-Host "Choose an admin password" -AsSecureString
$env:AdminPassword = [System.Net.NetworkCredential]::new("", $password).Password
dotnet run --urls http://localhost:5080
```

Open http://localhost:5080. The password needs at least six characters, including an uppercase letter, a lowercase letter, a digit and a symbol. The first run creates `salon.db`, the treatments, two stylists and the admin account. Later runs only need the `dotnet run --urls http://localhost:5080` command.

Register with a different email to try the customer view. Customers can request available times up to three months ahead and cancel upcoming visits. Sign in with the admin account to manage treatments and workers, confirm bookings and mark finished visits as completed.

The dashboard groups completed visits by treatment for the selected month. Each booking keeps its original price, so changing a treatment price leaves earlier revenue totals intact.
