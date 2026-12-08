# LandscapingPro

Mohamed Rayene Sassi · CIS 641

LandscapingPro is a small ASP.NET Core MVC application for a landscaping company. Customers browse services and request quotes. The owner prices requests, schedules accepted quotes, and marks jobs complete.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). In a terminal, run `dotnet --list-sdks` and confirm a 10.0 SDK is listed. To download the project with Git, run:

```sh
git clone https://github.com/SassiMohamedRayene/GVSU-CIS641-LandscapingPro.git
cd GVSU-CIS641-LandscapingPro
```

If you downloaded a ZIP, extract it and open a terminal in the folder containing `LandscapingPro.sln`. From the repository root, run:

```sh
dotnet run --project src/LandscapingPro
```

Open [http://localhost:5180](http://localhost:5180) and keep the terminal running during the demo. Press Ctrl+C to stop the server. You can also open `LandscapingPro.sln` in Visual Studio with .NET 10 support and run the LandscapingPro launch profile.

The first run restores the EF Core packages, applies the included migration, and creates `landscaping.db` in the application folder. SQLite keeps the demo self-contained. You can close and restart the app without losing your records.

## Try the customer and owner workflow

1. Choose a service and select **Request a quote**. Create a customer account, enter the property address, describe the project, and choose a preferred date and time.
2. Open the site in a private browser window and sign in as the demo owner. Use **owner@landscaping.test** and **GardenDemo!641**. This account is seeded by the Development launch profile.
3. In **Dashboard**, enter the estimate and select **Send quote**.
4. Refresh **My requests** in the customer window. Accept the quote to continue or decline to close the request.
5. In the owner window, refresh the dashboard and schedule an accepted request. The customer can see the confirmed time and duration. After the service, select **Mark job complete**.

The owner can also add or edit services and hide them from the catalog. The public JSON catalog is available at `GET /api/services`. Quotes and appointments are delivered in the customer dashboard. Dates and times use the local business time.

## CIS 641 deliverables

- [Final Software Requirements Specification](docs/software_requirements_specification_final.md), including the change management plan and traceability tables
- [Midterm SRS](docs/software_requirements_specification.md) and [original proposal](docs/proposal-template.md)
- [Design artifacts](artifacts/README.md) and [project website](https://sassimohamedrayene.github.io/GVSU-CIS641-LandscapingPro/)

## Source layout

The application lives in `src/LandscapingPro/`.

| Folder | Contents |
| --- | --- |
| Entities | Accounts, services, and service requests |
| Models | Input fields and validation for the account and request forms |
| Data | EF Core database context and starter data |
| Migrations | Initial database schema and model snapshot |
| Controllers | Account, catalog, customer workflow, and owner actions |
| Views | Razor views rendered by MVC |
| wwwroot | Local stylesheet and garden photograph |

Each request holds one quote and one appointment. Its status tracks the job through completion. The MVP uses this single record to keep the workflow easy to follow.

Garden photograph from [Unsplash](https://images.unsplash.com/photo-1558904541-efa843a96f01).
