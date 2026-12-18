# Merge notes

Base: the newest upload (`Tambayan-master (2)`), which already contained everything in `dev`.
Brought back from the older `master`: Profile links on reviewers/askers, the "Open in Maps" address link,
and the "Your place tracker" (Visited / Favourites / Want to visit) panel on the venue page.

## Admin account (credentials are no longer stored in the repo)
Run once from the project folder, using your own values:

    dotnet user-secrets set "SeedAdmin:Email" "you@example.com"
    dotnet user-secrets set "SeedAdmin:Password" "a-strong-password"

The admin is created on first start if that email doesn't exist yet.
To promote an account that already exists, use `Scripts/PromoteAdmin.sql`.

## Database
SQLite and the committed `tambayan.db*` files were removed (they contained hardcoded accounts, venues and lists).
The app now uses SQL Server through `ConnectionStrings:DefaultConnection` in `appsettings.json`.
The old SQLite migrations were deleted. Create a fresh one once:

    dotnet ef migrations add InitialCreate
    dotnet ef database update

Only the admin (from `SeedAdmin` settings) exists on a fresh database.
