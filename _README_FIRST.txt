MEDIRESERVE - DELIVERABLE 2 (ASP.NET CORE MVC + IDENTITY)

OPENING THE PROJECT
1. Extract this ZIP.
2. Open MediReserve.csproj in Visual Studio 2022.
3. Allow NuGet packages to restore.
4. Press F5. The app uses SQLite and creates medireserve.db automatically.

WHAT IS INCLUDED
- D1 Home, Login, Sign Up, Customer Dashboard and Pharmacy Dashboard converted to MVC Razor Views.
- ASP.NET Core Identity user registration, password hashing, sign-in and sign-out.
- Customer and Pharmacy roles seeded automatically.
- Customer and Pharmacy dashboards protected by role authorization.
- Pharmacy can add medicine stock; the data is saved in SQLite.
- Home-page medicine search reads pharmacy stock from SQLite.

IMAGE PLACEMENT (YOU WILL ADD THESE YOURSELF)
Open wwwroot/images. Put your original image files there with these exact names:
- pills.png      (used in Views/Home/Index.cshtml)
- customer.png   (used in Views/Home/Index.cshtml)
- pharmacy.png   (used in Views/Home/Index.cshtml)
The relevant Razor view contains HTML comments marking each image location.

NOTES
- This project targets .NET 8.0.
- Login requires selecting the same role used during registration.
- This is a Deliverable 2 MVC/Identity conversion, not the full reservation workflow.
- The original D1 dashboard demo rows and summary figures are retained to preserve its appearance.
