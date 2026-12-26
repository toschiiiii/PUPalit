# PUPalit

*Tara, Latag!*

PUPalit is a student marketplace for PUP Sta. Mesa students and Lagoon sellers. Users can find sellers, post items, send offers and reserve items for pickup.

Built with ASP.NET Core MVC (.NET 10), EF Core 10, ASP.NET Core Identity, MySQL 8.4 in Docker, and Bootstrap.

## Features

- Register with a PUP email, confirm the account, and reset passwords
- Post listings with photos, then edit, renew or delete them
- Search, filter, sort and save listings to a wishlist
- Messages, offers and "Looking For" requests
- Seller profiles, Lagoon schedules and a seller directory
- Reservations for pickup at the Lagoon
- Events board, reports and admin tools

## What you need

- .NET 10 SDK
- Docker Desktop
- Git

## Setup (Windows)

1. Clone the repo and open the folder:

   ```
   git clone https://github.com/toschiiiii/PUPalit.git
   cd PUPalit
   ```

2. Make your `.env` file, then open it and set your own password:

   ```
   copy .env.example .env
   ```

3. Open Docker Desktop, then start the database:

   ```
   docker compose up -d
   ```

4. Save the connection string. Use the same password as in `.env`:

   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3307;Database=pupalitdb;User=root;Password=yourpassword"
   ```

5. Set your admin account. Use your own email and a password with at least 8 characters, including uppercase, lowercase and a number:

   ```
   dotnet user-secrets set "Admin:Email" "admin@example.com"
   dotnet user-secrets set "Admin:Password" "YourOwnPassword"
   ```

   The admin account is created when the app starts.

6. Create the tables:

   ```
   dotnet tool restore
   dotnet ef database update
   ```

7. Run the app and open the link it shows:

   ```
   dotnet run
   ```

In Visual Studio, use **Ctrl+F5**. Running with F5 may crash when uploading a photo.

## Email links

If no email server is set up, confirmation and password reset links are shown in the app's console window. See `SMTP.md` to set up email.

## Roles

- **Buyer:** every student
- **Seller:** students who choose to sell when they register, and stall owners added by an admin
- **Admin:** manages users, categories, meetup locations, Lagoon zones, events, reports and statistics

A new database has no meetup locations or Lagoon zones. Log in as an admin and add them.

## Tests

```
dotnet test PUPalit.Tests
```

## Team

| Name | GitHub | Main area |
|---|---|---|
| Zyrah Mae M. Dotollo | toschiiiii | Messages, offers, reservations and admin |
| Mark Daniel L. Fidelson | tychhh | Seller profiles and Lagoon |
| Alliah M. Gatmen | 1165Silver | Listings and search |
| Stephanie Mae B. Guiang | liiwmi | Accounts |
