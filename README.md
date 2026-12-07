# AboutMeWeb
This is my personal portfolio website. Here you can learn about me, order a service (GMod/Minecraft server, website, AI integration, custom application) and leave a review.
The administrator manages orders, reviews, the services catalog and the biography from an admin panel.

This is my course project for **ASP.NET Advanced** at SoftUni. It started as my ASP.NET Fundamentals project and was extended with roles, an admin area, pagination, search, unit tests and more.

## Concept
I make game servers, websites and small applications for people. The idea of the site is simple:
1. A visitor reads my story on the home page and looks at the catalog.
2. A registered user orders a service, chooses a tier and the price is calculated automatically.
3. After the order the user can leave a review with 1–5 stars.
4. The administrator changes the order status (Pending → In progress → Completed / Cancelled), removes bad reviews and edits the catalog and biography without touching the code.

## Features

### For everyone
- **Home** – my biography as a timeline (loaded from the database) and the latest reviews.
- **Catalog** – all services with icon, image, description and base price.
- **All orders** – list of orders with search, filter by service type and status, and pagination.
- **Reviews** – all reviews with search, filter by rating and pagination.
- **Privacy** page, custom **404** and **500** pages.

### For registered users (role `User`)
- Register, login, logout, profile page (username, email, password).
- Order a service – choose service and tier (Basic ×1, Advanced ×1.5, Hard ×2), the price is calculated on the server.
- Reviews CRUD – create, edit and delete **only your own** reviews ("My reviews" page).
- Success messages after create, edit and delete.

### For the administrator (role `Administrator`, area `Admin`)
- **Dashboard** – number of orders by status, number of reviews and average rating.
- **Orders** – search, filters, pagination, change status, delete.
- **Reviews** – search, filter by rating, delete.
- **Catalog** – edit title, description, base price, icon and image of every service.
- **Biography** – create, edit and delete timeline entries on the home page.

## Technologies
- ASP.NET Core MVC (.NET 10), Razor views, Areas, View Components
- Entity Framework Core 10 + SQL Server (SQL Express)
- ASP.NET Core Identity with roles
- Bootstrap 5, jQuery Validation (client-side validation)
- NUnit, EF Core InMemory, Moq, coverlet (unit tests)

## Architecture
The site is a **monolithic MVC application** (one web project). The code is split into layers by folders:

- **Controllers**
- **Services**
- **ViewModels**
- **Data**

### Design decisions
- **Service layer with interfaces** – controllers are thin and the logic can be unit tested without a web server.
- **Area `Admin`** – all admin controllers inherit from `AdminBaseController`, which has `[Area("Admin")]` and `[Authorize(Roles = "Administrator")]`, so no admin page can be forgotten without protection.
- **The price is calculated on the server** – the form sends only the service type and tier, so the user cannot change the price.
- **The catalog is in the database** – the administrator can change prices and texts without changing the code. New orders use the new base price.
- **`PaginatedList<T>`** – one generic class for all paging. It works with `IQueryable`, so only one page is loaded from the database.
- **Page sizes in `appsettings.json`** (`Pagination` section) – read with `IOptions<PaginationSettings>`.
- **Migrations and seeding run on start** – the project works after clone + F5 without extra commands.

## Project structure

### AboutMeWeb (web project)
- `Controllers/` – `HomeController`, `ServicesController` (catalog, orders), `ReviewsController` (reviews CRUD), `ErrorController` (404 / 500).
- `Areas/Admin/` – admin area: `AdminBaseController`, `HomeController` (dashboard), `OrdersController`, `ReviewsController`, `CatalogController`, `BioController` and their views.
- `Areas/Identity/` – scaffolded Identity pages (Register, Login, Logout, Profile).
- `Services/` – business logic (see below).
- `ViewModels/` – view models for forms, lists, pager and dashboard.
- `ViewComponents/` – `LatestReviewsViewComponent` (latest reviews on the home page).
- `Models/` – entities: `Service`, `Review`, `CatalogItem`, `BioEntry`.
- `Data/` – `ApplicationDbContext`, `ApplicationUser`, `Configurations/` (Fluent API), `Seeding/` (`IdentitySeeder`, `DemoDataSeeder`).
- `Migrations/` – EF Core migrations.
- `Common/` – `ValidationConstants`, `RoleConstants`, `PaginatedList<T>`, `PaginationSettings`.
- `Enums/` – `ServiceType`, `ServiceTier`, `OrderStatus`.
- `Views/` – Razor views, layout and partial views (`_LoginPartial`, `_Stars`, `_StatusBadge`, `_Pagination`, `_AlertMessage`, `_BioItem`, `_ReviewForm`).

### AboutMeWeb.Tests (unit tests project)
- `TestDb.cs` – creates a new InMemory database for every test and helper methods to add users, orders and reviews.
- `Services/` – tests for every service.
- `Common/` – tests for `PaginatedList<T>`.

## Services
| Service | What it does |
|---|---|
| `ServiceCatalogService` | Orders: paged list with search and filters, user orders, create, change status, delete, counts for the dashboard |
| `ReviewService` | Reviews: paged list with search and rating filter, latest reviews, create, edit, delete, average rating |
| `CatalogItemService` | Catalog items: get all, get by id / type, edit |
| `BioService` | Biography entries: get all sorted by year, create, edit, delete |
| `ImageService` | Returns the images from `wwwroot/img` and checks that an image really exists |
| `ServicePricing` | Static helper: tier multiplier and final price calculation |

## Database
- `ApplicationUser` – registered user (extends `IdentityUser`). One user can have many orders.
- `Service` (order) – title, description, price, service type, tier, status, created on. If the user is deleted, the order stays without an owner.
- `Review` – rating 1–5, comment, created on. One order can have only one review. If the order is deleted, the review is deleted too.
- `CatalogItem` – a service in the catalog: type (unique), title, description, base price, icon, image.
- `BioEntry` – an entry in the biography timeline: year, title, text, image.
- Identity tables + `IdentityRole` for the roles.

Relations:
- `ApplicationUser` 1 → many `Service`
- `Service` 1 → 0..1 `Review`

## Validation and security
- **Validation constants** – all min/max values are in `Common/ValidationConstants.cs` and are used in entities, view models and database constraints.
- **Server and client validation** – data annotations + jQuery Validation, and `ModelState` is always checked on the server.
- **Database check constraints** – `Rating` 1–5, `Price` 0–10000, `BasePrice` 1–5000, `Year` 2000–2100. Wrong data cannot be saved even with a direct SQL query.
- **CSRF** – every POST action has `[ValidateAntiForgeryToken]`.
- **XSS** – Razor encodes all output, `Html.Raw` is not used anywhere.
- **Parameter tampering** – forms bind to view models, not entities; the list of services in the order form is `[BindNever]`; enum values are checked with `Enum.IsDefined`; image names are checked with a regex and must exist on disk; a user can edit and delete only reviews of their own orders (otherwise 404).
- **Authorization** – `[Authorize]` for ordering and reviews, `[Authorize(Roles = "Administrator")]` for the admin area. The Admin link in the menu is visible only for administrators.
- **Identity settings** – password rules (min 6 characters, a digit and a lowercase letter), unique email, lockout after 5 wrong attempts for 5 minutes.
- **Security headers** – `X-Content-Type-Options`, `X-Frame-Options` and `Referrer-Policy` are added to every response.
- **Errors** – custom 404 and 500 pages; exceptions are logged with `ILogger` and the user never sees the stack trace.

## Seeding
When the application starts it:
1. Applies all migrations (`Database.MigrateAsync()`).
2. Creates the roles `Administrator` and `User` and the admin account from the `AdminAccount` section in `appsettings.json`.
3. Adds demo data only once (if the demo users do not exist): 3 users, 10 orders with different statuses and 6 reviews.

The catalog (5 services) and the biography (5 entries) are seeded with `HasData` in the migrations.

### Test accounts
| Role | Username | Email | Password |
|---|---|---|---|
| Administrator | `admin` | `admin@gmail.com` | `admin1` |
| User | `alex_dev` | `alex@demo.com` | `demo123` |
| User | `maria` | `maria@demo.com` | `demo123` |
| User | `gamer_john` | `john@demo.com` | `demo123` |

You can log in with the username or the email. You can also register a new account.

## Getting started

### Requirements
- .NET 10 SDK
- SQL Server Express (instance `.\SQLEXPRESS`)
- Visual Studio 2026 (or the `dotnet` CLI)

### Connection string
The connection string is in `AboutMeWeb/appsettings.json`:

```
Server=.\SQLEXPRESS;Database=AboutMeWebDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```
If you use another SQL Server instance, change only the `Server` part. No other secrets are needed.

### Run
1. Clone the repository
   ```
   git clone https://github.com/Moxovina929/AboutMeWeb.git
   ```
2. Open `AboutMeWeb.slnx` in Visual Studio.
3. Run the `AboutMeWeb` project (F5) and open `https://localhost:7182`.

The database, migrations, roles, admin and demo data are created automatically on the first start.

Or from the terminal:
```
cd AboutMeWeb
dotnet run
```

## Tests
The tests are in a separate project `AboutMeWeb.Tests` in the same solution.

- **NUnit** – test framework
- **EF Core InMemory** – a new empty database for every test (with the `HasData` seed)
- **Moq** – mock for `IWebHostEnvironment` in the `ImageService` tests

Run in Visual Studio: **Test → Test Explorer → Run All**, or:
```
dotnet test
```

Test coverage (coverlet):
```
dotnet test --collect:"XPlat Code Coverage"
```

| Class | Line coverage |
|---|---|
| `ServiceCatalogService` | 100% |
| `ReviewService` | 100% |
| `CatalogItemService` | 100% |
| `BioService` | 100% |
| `ImageService` | 100% |
| `ServicePricing` | 100% |
| `PaginatedList<T>` | 88.9% |

51 tests, all passing. The business logic in the services is fully covered.

## Screenshots
### Home
![Home page](screenshots/home.png)

### Catalog
![Services catalog](screenshots/catalog.png)

### Reviews
![Reviews page](screenshots/reviews.png)

### Admin dashboard
![Admin dashboard](screenshots/admin.png)

### Profile
![Profile page](screenshots/profile.png)

## Author
Michael / Moxovina - https://github.com/Moxovina929
