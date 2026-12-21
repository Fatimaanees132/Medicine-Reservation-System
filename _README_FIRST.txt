MEDIRESERVE - DELIVERABLE 3
ASP.NET CORE MVC | IDENTITY | DAPPER | REPOSITORY PATTERN | AJAX | IIS

OPENING THE PROJECT
1. Extract this ZIP.
2. Open MediReserve.csproj in Visual Studio 2022.
3. Use .NET 8 SDK and allow NuGet packages to restore.
4. Press F5. SQLite database medireserve.db is created automatically.

DELIVERABLE 3 IMPLEMENTATION
- Dapper package added for parameterized SQLite queries.
- Repository pattern added with three interfaces and implementations:
  IMedicineRepository / MedicineRepository
  IReservationRepository / ReservationRepository
  IPharmacyRepository / PharmacyRepository
- Dependency Injection registrations added in Program.cs (Scoped lifetime).
- AJAX examples added without changing the existing page theme:
  1. jQuery $.get: live medicine search for customers; partial-name matching is supported.
  2. jQuery $.post: customer medicine reservation request with a selected quantity.
  3. jQuery $.ajax: pharmacy can add and remove stock without a page refresh.
- Medicine search, medicine management, reservations and pharmacy actions require the appropriate signed-in role.
- Customers choose the quantity to reserve. Stock is decreased atomically by the requested quantity when the reservation is created.
- Pharmacy medicine management is available on a separate screen with Add, Edit and Remove actions.
- Pharmacy reservations are available on a separate screen with customer details and working Confirm / Complete actions.
- Pending or Ready reservations expire after 24 hours if not completed. The reservation is marked Expired and its full reserved quantity is returned to stock automatically.
- About and How It Works are separate authenticated pages with expanded content and a matching footer.
- Identity configuration customized with unique email, password rules and lockout.
- Shared MVC layout includes optional Styles and Scripts sections. Existing pages
  intentionally remain standalone so their Deliverable 2 layout does not change.
- IIS folder publish profile and web.config included for local IIS deployment.
- All Deliverable 2 controllers, views, registration/login, roles, stock and search
  functionality are retained.

IMAGES
The Deliverable 2 ZIP did not contain the three original image files. To ensure
all referenced image paths resolve, this package includes theme-matched replacements:
  wwwroot/images/pills.png
  wwwroot/images/customer.png
  wwwroot/images/pharmacy.png
The filenames and existing view references are unchanged. If you have the exact
original D1/D2 image files, replace these three files using the same filenames.

RUNNING / TESTING
- Register a Customer account, then search stock and submit a reservation.
- Register a Pharmacy account, add stock, and review reservations.
- For a new database, the Reservations table is created by EnsureCreated.
- If you already have an older medireserve.db, keep it. On startup the app adds
  the Quantity column to the existing Reservations table when needed; older
  reservations receive Quantity = 1. Back up the database before testing as a
  normal precaution. A database reset is not required for this update.

IIS LOCAL DEPLOYMENT
1. Install IIS and the .NET 8 Hosting Bundle on Windows.
2. In Visual Studio choose the IISFolder publish profile, or run:
   dotnet publish -c Release -o .\publish
3. Create an IIS site pointing to the published folder and assign a free port.
4. Give the IIS App Pool identity Modify permission on the folder containing
   medireserve.db (SQLite needs write access).
5. Browse to the site URL. HTTPS binding/certificate can be configured in IIS.

NOTES
- Target framework: .NET 8.0.
- This is a classroom project, not a production medical booking service.
- Pharmacy dashboard totals and low-stock counts are database-driven. Low stock means quantity below 5.
- Customer active and past reservation sections are populated from saved reservations.
- Reservation timestamps are displayed in Pakistan Standard Time (UTC+5).
- Authenticated users are redirected to their role dashboard instead of the public Home page.

DELIVERABLE 4 ADDITIONS
- Generic IRepository<T> and Repository<T> using the existing EF Core DbContext.
- Existing Dapper medicine repository retained behind a cache decorator to preserve existing SQL behavior.
- Reusable StatusMessage View Component (same Bootstrap alert markup).
- ASP.NET Core Session middleware; last medicine search is stored in session.
- SignalR reservation status notifications for customers when pharmacy changes a reservation to Ready or Completed.
- IMemoryCache for medicine search and pharmacy inventory, with invalidation after medicine writes and reservation stock changes.
- Azure App Service deployment preparation notes in AZURE_DEPLOYMENT.md and appsettings.Azure.json.

IMPORTANT AZURE NOTE
Azure App Service deployment itself requires the project owner's Azure subscription and credentials. The current project uses SQLite and SQLite-specific Dapper SQL; do not point it at Azure SQL without migrating those repositories and the Identity database first. See AZURE_DEPLOYMENT.md.


DELIVERABLE 4 IMPLEMENTATION DETAILS
- Role-based authorization remains in place for Customer and Pharmacy controllers.
- Admin access uses the Admin role plus the Permission=Platform.Manage claim policy.
- The Admin Portal is available at /Admin after an administrator account has been configured.
- To bootstrap the first admin securely, set AdminBootstrap__Email and AdminBootstrap__Password as environment variables (and optionally AdminBootstrap__FullName). Do not put a real password in source control or appsettings files.
- The admin login entry is /Auth/Login?role=Admin. Customer and Pharmacy login options remain unchanged. Public registration cannot create Admin accounts.
- RequestContextMiddleware adds basic security response headers, a request identifier, and request timing logs.
- Generic repository CRUD tests are in the sibling MediReserve.Tests project. Open MediReserve.sln and run `dotnet test`.
- Existing Dapper repositories, database schema, customer/pharmacy pages, images, prices and reservation workflows are retained.

AZURE DEPLOYMENT
- Azure deployment preparation is documented in AZURE_DEPLOYMENT.md. A real deployment still requires an Azure subscription and deployment credentials. The current data layer uses SQLite and SQLite-specific Dapper SQL; a production Azure SQL migration is not included because it would change the existing data implementation.
