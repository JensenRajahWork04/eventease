# EventEase — Venue Booking System Portfolio of Evidence

**Module:** Cloud Development A (CLDV6211)
**Assessment:** Portfolio of Evidence (Part 3)
**Developer:** Jensen Rajah | ST10442661

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF_Core-Code_First-388E3C?style=for-the-badge&logo=database)](https://learn.microsoft.com/en-us/ef/core/)
[![Azure SQL](https://img.shields.io/badge/Azure_SQL-Live-0078D4?style=for-the-badge&logo=microsoftazure)](https://azure.microsoft.com/en-us/products/azure-sql/database/)
[![Azure Blob](https://img.shields.io/badge/Azure_Blob-Live-0089D6?style=for-the-badge&logo=microsoftazure)](https://azure.microsoft.com/en-us/products/storage/blobs/)
[![Azure App Service](https://img.shields.io/badge/Azure_App_Service-Deployed-0078D4?style=for-the-badge&logo=microsoftazure)](https://azure.microsoft.com/en-us/products/app-service/)
[![SweetAlert2](https://img.shields.io/badge/SweetAlert2-Toasts-FF6384?style=for-the-badge)](https://sweetalert2.github.io/)
[![Custom CSS](https://img.shields.io/badge/Custom_CSS-Dark_Theme-00d4aa?style=for-the-badge&logo=css3)](https://developer.mozilla.org/en-US/docs/Web/CSS)

---

## Project Overview

EventEase is a modern, fully cloud-deployed web application designed to streamline venue management and booking coordination for Durban's premier event management company. Built as a "Dev-to-Prod" workflow project, the system allows booking specialists to manage locations, schedule events, and securely process bookings — while preventing double-bookings and enforcing referential integrity at every level.

Now in **Part 3 (Live Cloud Deployment)**, the application is fully deployed on Microsoft Azure — running on Azure App Service, backed by Azure SQL Database, with images stored in Azure Blob Storage. The UI has been completely overhauled with a premium dark theme, and advanced filtering, EventType classification, and animated interactions have been added throughout.

---

## Demo Videos

| Part | Link |
|------|------|
| Part 1 — Project Foundation | https://youtu.be/IpY8SXYPe94 |
| Part 2 — Enhanced Functionality | https://youtu.be/sr0utFMgu6w |
| Part 3 — Cloud Deployment & Full Feature Demo | https://youtu.be/lEUFunf2mZo |

---

## Screenshots

### Dashboard — Live on Azure

<img width="1304" height="577" alt="Screenshot 2026-06-03 111056" src="https://github.com/user-attachments/assets/91ab3f61-bc59-4c7b-8b19-28dfe6c492c8" />


### Venue Directory — Search & Availability Filter

<img width="1919" height="909" alt="Screenshot 2026-06-04 085232" src="https://github.com/user-attachments/assets/37c2bb08-019f-4759-b87b-761cd9db229b" />

### Event Directory — EventType Badge & Filter

<img width="1919" height="906" alt="Screenshot 2026-06-04 085412" src="https://github.com/user-attachments/assets/9f801270-401e-4b2f-adbe-082cdd5ae344" />

### Booking Ledger — Thumbnails, Filters & Gradient Columns

<img width="1919" height="911" alt="Screenshot 2026-06-04 085654" src="https://github.com/user-attachments/assets/dbeebb4b-e80b-498a-9a8b-82110c2aac39" />

### Booking Details — Split Image Strip

<img width="1919" height="905" alt="Screenshot 2026-06-04 085758" src="https://github.com/user-attachments/assets/b668dd42-9455-4d55-b39a-aaeb45effd79" />

### Azure Blob Storage — venue-images Container
<img width="1919" height="872" alt="Screenshot 2026-06-03 113601" src="https://github.com/user-attachments/assets/cddbb505-103e-4d98-bd59-367ea768e428" />


### Azure SQL — Query Editor showing tables
<img width="1919" height="759" alt="Screenshot 2026-06-03 113512" src="https://github.com/user-attachments/assets/728e80ac-6887-4eaf-b0b1-656c6291e995" />


### Azure Resources Deleted — Proof
<img width="1919" height="868" alt="Screenshot 2026-06-03 113051" src="https://github.com/user-attachments/assets/8395e3a5-c283-4a80-8086-ee1856819fc1" />
<img width="1917" height="868" alt="Screenshot 2026-06-03 113038" src="https://github.com/user-attachments/assets/a5900cb1-ac90-425c-8ecb-6e462a326cf2" />


---

## What's New in Part 3

### Live Azure Deployment
- Published to **Azure App Service** via Visual Studio Publish
- Database migrated from SQL LocalDB to **Azure SQL Database**
- Images migrated from Azurite emulator to live **Azure Blob Storage**
- Connection strings managed via **User Secrets** locally and **Azure App Service Environment Variables** in production — credentials never committed to source control
- Retry logic added to database connection (`EnableRetryOnFailure`) to handle Azure SQL cold-start latency

### EventType Lookup Table
- New `EventTypes` reference table added via EF Core migration (`AddEventTypeLookupTable`)
- Six seeded categories: Corporate, Social, Sports, Concert, Academic, Private Function
- `Event` model updated with nullable `EventTypeId` FK — nullable so existing data was preserved during migration
- EventType badge overlaid on event card images on Events Index
- EventType label shown in Booking Ledger rows, Booking Details, and Event Details

### Advanced Filtering
- **Events Index:** search + EventType dropdown filter simultaneously
- **Bookings Ledger:** search + EventType dropdown + status dropdown + date range (from/to) — all four work simultaneously
- **Venues Index:** search + availability dropdown filter
- Clear filters link appears whenever any filter is active

### Premium UI Overhaul
- Completely rebuilt `_Layout.cshtml` and `site.css` — no Bootstrap visual layer
- Deep navy dark theme (`#0d0f1c`) with electric teal (`#00d4aa`) accent
- Google Fonts: **Syne** (headings) + **DM Sans** (body) via CDN
- CSS custom properties system — every colour, spacing, and transition is a variable
- Glass-blur sticky navbar with teal gradient top line

### Animations
- Page enter fade-up animation on every page load
- Page exit fade-out fires on internal link clicks before navigation
- Table rows slide in from the left with staggered nth-child delays
- Cards cascade in on grid pages with sequential animation delays
- Card hover lifts with `translateY(-3px) scale(1.01)`

### Booking Ledger Upgrades
- Event image thumbnail (42×42px) inline next to event name in every row
- Venue image thumbnail (34×34px) inline next to venue name in every row
- EventType label shown below event name
- Booking ID rendered with teal-to-blue CSS gradient
- Gradient column colouring across all seven columns
- Icon-only action buttons (👁 ✏️ 🗑) with coloured hover states
- Summary row showing live Confirmed / Pending / Cancelled counts

### Blob Storage Improvements
- All Create and Edit forms use `enctype="multipart/form-data"` with styled file input
- Live image preview in browser before submission using FileReader API
- 5MB file size limit enforced server-side with visible error message shown below upload area
- File type validation: JPG, PNG, WEBP, GIF only
- Edit forms show current image and allow replacement — old blob deleted from Azure Storage on replace
- Graceful degradation — app continues running if blob storage is unavailable

### SweetAlert2 Toast Notifications
- Bottom-right toast notifications replacing all inline alert divs
- Three-note ascending chime (C→E→G) via Web Audio API — no audio file needed
- Teal progress bar and dark theme styling matching the app
- Triggered by `TempData["SuccessMessage"]` and `TempData["ErrorMessage"]` from any controller

---

## Key Features

| Feature | Details |
|---|---|
| Full CRUD | Venues, Events, Bookings — Create, Read, Update, Delete |
| EventType Lookup | Normalised category table with 6 seeded types |
| Advanced Filtering | 4 simultaneous filters on Bookings, 2 on Events, 2 on Venues |
| Azure Blob Storage | Styled upload with live preview, size/type validation, replacement |
| Double-Booking Prevention | SQL AnyAsync interval-overlap check |
| Deletion Protection | Venues and Events with active bookings cannot be deleted |
| Past-Event Guard | Bookings cannot be created for events that have already started |
| SweetAlert2 + Chime | Toast notifications with Web Audio API sound |
| Premium Dark UI | Full custom CSS design system with animations |
| Azure Deployment | App Service + SQL Database + Blob Storage all live |

---

## Technology Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| Database | SQL Server LocalDB (dev) → Azure SQL Database (prod) |
| ORM | Entity Framework Core (Code-First) |
| Blob Storage | Azurite emulator (dev) → Azure Blob Storage (prod) |
| Blob SDK | Azure.Storage.Blobs |
| Frontend | Razor (.cshtml), Custom CSS, HTML5 |
| Fonts | Syne + DM Sans (Google Fonts CDN) |
| Notifications | SweetAlert2 (CDN) + Web Audio API |
| Hosting | Azure App Service |
| IDE | Visual Studio 2022 |

---

## Project Structure

```
EventEase/
├── Controllers/
│   ├── HomeController.cs              ← Dashboard
│   ├── VenuesController.cs            ← CRUD + Azurite/Azure upload + search + availability filter
│   ├── EventsController.cs            ← CRUD + Azurite/Azure upload + search + EventType filter
│   └── BookingsController.cs          ← CRUD + double-booking + search + EventType + status + date filter
├── Data/
│   └── ApplicationDbContext.cs        ← DbContext, relationships, seed data, EventType seeding
├── Models/
│   ├── Venue.cs
│   ├── Event.cs                       ← Updated: nullable EventTypeId FK
│   ├── Booking.cs
│   └── EventType.cs                   ← NEW: Lookup table (Part 3)
├── Migrations/
│   ├── ..._InitialCreate.cs
│   └── ..._AddEventTypeLookupTable.cs ← NEW: EventTypes table + seeding
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml             ← Dark glass navbar, SweetAlert2, audio chime, page animations
│   ├── Home/
│   │   └── Index.cshtml               ← Animated feature card dashboard
│   ├── Venues/                        ← Index (search+availability), Create (blob+preview),
│   │                                     Edit (blob+current image), Details, Delete (booking guard)
│   ├── Events/                        ← Index (search+EventType+badges), Create (blob+type),
│   │                                     Edit (blob+type+image error), Details, Delete
│   └── Bookings/                      ← Index (thumbnails+4 filters+gradient cols+summary),
│                                         Create, Edit, Details (split image strip), Delete (previews)
├── wwwroot/
│   └── css/
│       └── site.css                   ← Full custom dark theme, CSS variables, all animations
├── appsettings.json                   ← Logging config only — no secrets
├── Program.cs                         ← DI, retry logic, blob container init
└── EventEase.csproj
```

---

## Getting Started (Local Development)

### Prerequisites
1. Visual Studio 2022 with ASP.NET and Azure development workloads
2. .NET 10 SDK
3. SQL Server Express LocalDB
4. Azurite (`npm install -g azurite`)

### Running Locally
1. Clone the repository
2. Set up User Secrets (right-click project → Manage User Secrets):
```json
{
  "ConnectionStrings:DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventEaseDb;Trusted_Connection=True;",
  "StorageConnection": "UseDevelopmentStorage=true"
}
```
3. Start Azurite: `azurite --silent --location .azurite --debug .azurite/debug.log`
4. Run `Update-Database` in Package Manager Console
5. Press F5

---

## Validation & Safety Features

| Feature | Implementation |
|---|---|
| Double-booking prevention | `IsVenueDoubleBooked()` — SQL AnyAsync date overlap |
| Past-event guard | Create + Edit POST — rejects events already started |
| Delete with bookings blocked | TempData error toast with booking count |
| Image size limit | 5MB enforced server-side, visible error message shown |
| Image type validation | JPG, PNG, WEBP, GIF only |
| EndDate after StartDate | `IValidatableObject` on Event model |
| Cascade delete disabled | `DeleteBehavior.Restrict` on both FK relationships |
| Antiforgery tokens | `[ValidateAntiForgeryToken]` on all POST actions |

---

## Product Roadmap

| Phase | Status | Description |
|---|---|---|
| Phase 1 — Foundation | ✅ Complete | Local MVC, SQL LocalDB, Code-First, placeholder images |
| Phase 2 — Enhanced Local | ✅ Complete | Azurite blob, validation, SweetAlert2, booking ledger |
| Phase 3 — UI & Features | ✅ Complete | Dark UI, EventType, advanced filtering, animations |
| Phase 3 — Deployment | ✅ Completed and Deleted | Azure App Service + SQL + Blob Storage — live |

---

## References

- Bagha, A. and Madisetti, V., 2019. *Cloud Computing Solutions Architect: A Hands-On Approach.* Atlanta: VPT.
- Huawei Technologies Co. Ltd., 2022. *Cloud Computing Technology.* Singapore: Springer.
- Microsoft, 2022. *The Developer's Guide to Azure.* Washington: Microsoft Press.
- Mrzyglod, K., 2022. *Azure for Developers.* Birmingham: Packt Publishing.
- The Independent Institute of Education (IIE), 2026. *Portfolio of Evidence: Cloud Development A [CLDV6211/w].* Unpublished.
