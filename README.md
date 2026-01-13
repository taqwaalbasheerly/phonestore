# PhoneStore (ASP.NET Core MVC)

A simple university project for a phone store:
- Public catalog (Shop) with **search**
- **Cart + Checkout** (creates Orders and reduces Stock) ✅ use-case
- Admin area: **Manage Phones (CRUD)** + **Sales Reports**
- Authentication & Authorization using **ASP.NET Core Identity**
- Validation using **DataAnnotations**

## Run the project (first time)
1) Open the solution `phonestore.sln`
2) In **Package Manager Console** run:

```powershell
Add-Migration AddPhones
Update-Database
```

3) Run the project.

## Default Admin Account
- Email: `admin@phonestore.local`
- Password: `Admin123!`

## Pages
- `/` Home (Landing)
- `/Shop` Public shop + search
- `/Cart` Cart + checkout
- `/Phones` Admin CRUD (Admin only)
- `/Reports` Admin sales dashboard (Admin only)

## Notes
- Stock is reduced automatically when an order is created.
- If you are not logged in, Checkout will redirect to Login.
