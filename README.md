# PUPalit

A student marketplace for PUP students and Lagoon sellers. Built with ASP.NET Core MVC (.NET 10), EF Core 10, and MySQL 8.4 in Docker.

## Group Members

|            Name               | GitHub Username | 
|-------------------------------|-----------------|
| (Zyrah Mae M. Dotollo)        | (toschiiiii)    |
| (Mark Daniel L. Fidelson)     | (tychhh)        |
| (Alliah M. Gatmen)            | (1165Silver)    |
| (Stephanie Mae B. Guiang)     | (liiwmi)        |


## What you need

- .NET 10 SDK
- Docker Desktop
- Git

## Run it on your laptop

1. Clone the repo and go into the folder:

   ```
   git clone https://github.com/toschiiiii/PUPalit.git
   cd PUPalit
   ```

2. Make your own `.env` file. Open it and change the password:

   ```
   Copy-Item .env.example .env
   ```

3. Start the database (Docker Desktop must be open):

   ```
   docker compose up -d
   ```

4. Save the connection string on your laptop. Use the same password as in `.env`:

   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3307;Database=pupalitdb;User=root;Password=yourpassword"
   ```

5. Restore the tools and create the tables:

   ```
   dotnet tool restore
   dotnet ef database update
   ```

6. Run the app and open the link it prints. Click **Listings** in the menu:

   ```
   dotnet run
   ```

## Admin pages

Until login is ready, anyone can open these pages:

- `/Categories` to manage categories
- `/MeetupLocations` to manage meetup places
- `/Reports` to review reports and remove listings
- `/Stats` to see statistics
- `/Events` to manage the events board

After pulling, run `dotnet ef database update` to get the new tables.

## Starter data

A new database starts with no meetup locations or Lagoon zones. Log in as an admin and add some:

- Meetup locations: open `/MeetupLocations`. Suggested: Lagoon, Library, Oval.
- Lagoon zones: open `/LagoonZones`.

## Roles

- Buyer: every student.
- Seller: students who tick "I want to sell" when they register, and stall owners made by an admin.
- Admin: manages users, categories, meetup locations, Lagoon zones, reports and statistics.

After every pull, run `dotnet ef database update`.

## Rules for the team

- Never commit passwords or the `.env` file.
- Work on your own branch, like `feature/your-task`.
- Open a pull request to merge your work.
