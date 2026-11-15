# PharmaKos Backend (.NET)

ASP.NET Core Web API on .NET 10, with Entity Framework Core and MySQL. It replaces the Node/Express backend and keeps the same addresses and JSON.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and MySQL (or MariaDB/XAMPP).

1. **Database.** If you already have the `pharmkos` database, keep it as it is. For a new one, run `mysql -u root < database/schema.sql`, or import that file in phpMyAdmin.
2. **Connection.** The default is user `root` with no password on `localhost:3306`. Change `ConnectionStrings:PharmaKos` in `src/PharmaKos.Api/appsettings.json` if yours is different.
3. **Start.**

   ```
   dotnet run --project src/PharmaKos.Api
   ```

   The API runs on `http://localhost:5000`, where the frontend expects it.

In Visual Studio, open `PharmaKos.sln` and set `PharmaKos.Api` as the startup project.

### Make an admin

Nobody can register as an admin. Register a normal account first, then run this with its email:

```sql
INSERT INTO UserRoles (user_id, role_id, createdAt, updatedAt)
SELECT u.user_id, r.role_id, UTC_TIMESTAMP(), UTC_TIMESTAMP()
FROM Users u JOIN Roles r ON r.role_name = 'admin'
WHERE u.email = 'you@example.com';
```

### Outside development

The secrets in `appsettings.Development.json` are only for your own computer. On a server, set your own with the environment variables `Jwt__AccessTokenSecret` and `Jwt__RefreshTokenSecret`. They must be different and at least 32 characters long, or the app will not start.

## Structure

| Project | What it holds | Depends on |
| --- | --- | --- |
| `PharmaKos.Domain` | Entities and their rules | nothing |
| `PharmaKos.Application` | Services, requests and responses, repository interfaces | Domain |
| `PharmaKos.Infrastructure` | Database, repositories, passwords, tokens | Application |
| `PharmaKos.Api` | Controllers, error handling, startup | Infrastructure |

A request goes **controller → service → repository → MySQL**.

### Where the OOP is

- **Inheritance:** `Customer`, `Pharmacist` and `Administrator` extend `UserProfile`. `Reminder` and `Report` extend `CustomerEntry`. Every repository extends `Repository<T>`, and every controller extends `ApiControllerBase`.
- **Encapsulation:** entity properties cannot be set from outside. They change through methods that check the rules, such as `BranchMedicine.ChangeQuantity`.
- **Abstraction:** services only know interfaces such as `IMedicineRepository` and `ITokenService`. The real classes are connected in `InfrastructureServiceExtensions` and `ApplicationServiceExtensions`.
- **Polymorphism:** each repository overrides `Query` and `Id`, and `Repository<T>` uses them. Every error extends `PharmaKosException`, and one handler turns it into the right status code.

## What differs from the Node version

Fixed, because it did not work:

- An admin can edit a user. This always failed with "User is not defined".
- A pharmacy can view, edit and delete its own branch medicines. The old query used a column that does not exist.
- A new pharmacist keeps the chosen branch. It was not saved before.
- An admin can add a branch. It failed because the form sends no license, so the pharmacy's license is now used.
- If registration fails halfway, nothing is saved. Before, it could leave an account without a pharmacy or customer.

Added for the frontend:

- `GET /api/users/profile` also returns the customer, pharmacy, pharmacist or administrator details that the profile page shows.
- `PUT /api/users/profile` lets every user change their own name and email.

Made safer, because any signed-in user with the role could do it to someone else:

- Customers can only change their own profile and their own reminders.
- The profile page sends the user ID where the customer ID belongs, which could overwrite another customer. The backend now always updates the signed-in customer.
- A pharmacy can only change its own details, and the pharmacists in its own branches or without a branch.

Small changes: some error messages and status codes are more precise, and access tokens last 15 minutes instead of 1 (`Jwt:AccessTokenMinutes`).
