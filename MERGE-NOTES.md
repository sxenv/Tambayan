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
Migrations: InitialCreate -> OfficialStatusUpdatedAt -> OwnershipClaims -> ProfileAndFriendsClean -> AvatarUrlToUsers.
(The old master-only `AddProfilePlaces` / `AddFriendships` migrations are replaced by `ProfileAndFriendsClean`.)
If your local DB was built from the old master chain, drop it and let the app recreate it (Development runs Migrate on start).
