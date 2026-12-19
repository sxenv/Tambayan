# Tambayan

A community-driven directory for finding hangout spots, study hubs, cafés, co-working spaces, and food places, with real-time crowd status, amenity tags, and student reviews.

🌟 **Community-Powered:** Anyone can add places, post crowd pulses, write reviews, and earn badges for helping out!

## 🎯 Features

### Discover
- ✅ **Place Directory** with search, category filters, and sorting
- ✅ **Explore Page** for browsing spots
- ✅ **Detailed Place Pages** with photos, reviews, crowd status, and Q&A
- ✅ **Category Filtering:** Cafe, Study Hub, Tambayan, Co-Working, Food Spot
- ✅ **Amenity & Vibe Tags** (WiFi, Sockets, Aircon, Budget, and more)
- ✅ **People Search** from the same search box (by name; emails are never searched)
- ✅ **Google Maps links** for every address

### Live Crowd Status
- ✅ **Crowd Pulses:** signed-in users check in with `Maluwag`, `Moderate`, or `Full` plus an optional vibe note
- ✅ **Community Pulse Summary:** averages check-ins from the last 60 minutes
- ✅ **Effective Status:** the latest pulse counts for 30 minutes, then the place falls back to its official status
- ✅ **Official Status:** verified owners can update their place's status directly

### Community
- ✅ **Reviews & Ratings** (1-5 stars with an optional comment)
- ✅ **Venue Q&A:** ask a question on any place, and anyone can answer
- ✅ **Profiles** with bio, country, and avatar
- ✅ **Friends:** send, accept, and remove friend requests
- ✅ **Personal Place Lists:** Visited (with star rating), Favourites, Want to Visit, and Top Picks (drag-and-drop ranking)
- ✅ **Spot Lists:** save places to your own titled lists
- ✅ **Notifications:** a bell that tells you when your place or claim is approved or rejected

### Contribution & Moderation
- ✅ **Add a Place** with a photo (JPG, PNG, or WEBP, up to 5 MB)
- ✅ **Admin Approval:** new places stay hidden until an admin approves them, and rejections include a reason
- ✅ **Ownership Claims:** business owners upload proof; admins review and verify
- ✅ **Role-Based Access:** Visitor, VenueOwner, and Admin

### Accounts
- ✅ **Forgot Password:** request a reset link by email from the login page
- ✅ **Secure Reset Links:** expire after 30 minutes and work only once

## 🏅 Scout Points & Badge Ranks

Contributions earn **ScoutPoints**, which unlock badge ranks shown on your profile.

| Rank | Points | Tagline |
|------|--------|---------|
| 🧭 Scout | 0 | Every legend starts by exploring. |
| 🔍 Regular Spotter | 50 | You always know what's going on. |
| 🗺️ Neighborhood Guide | 100 | People ask you where to go. |
| 🔑 Local Insider | 200 | You know the hidden gems. |
| 👑 Tambayan Legend | 500 | The neighborhood's top contributor. |

**How to earn points (+1 each):**
- Having a submitted place approved by an admin
- Posting a crowd pulse
- Writing a review
- Answering a question on a place

Ranks are defined in one place: `Helpers/ScoutRanks.cs`. Change names, emojis, colors, or thresholds there.

## 🛠️ Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 11) with Razor views
- **Language:** C#
- **Database:** SQL Server (LocalDB for development) via Entity Framework Core 11
- **Auth:** Cookie authentication (14-day sliding expiration, HttpOnly, SameSite Lax)
- **Email:** SMTP via `System.Net.Mail` (password reset emails)
- **Password Hashing:** ASP.NET Core `PasswordHasher`
- **Frontend:** Bootstrap 5 utility classes, custom CSS (`wwwroot/css/site.css`)
- **Fonts:** Fraunces and Montserrat (Google Fonts)

## 🔒 Security

- ✅ **Password policy:** 10-64 characters, an uppercase letter required, and checks against repeated characters, sequences like `1234`, and passwords built from your name or email
- ✅ **Login lockout:** 5 failed attempts triggers a 15-minute lock (in-memory, resets on app restart)
- ✅ **Signed, expiring reset tokens** using ASP.NET Core Data Protection (no database table needed)
- ✅ **One-time reset links:** a link stops working once the password changes, and the new password can't match the old one
- ✅ **Reset request limits:** 5 per 15 minutes per email and per email+IP
- ✅ **No account discovery:** the same response is shown whether or not the email is registered
- ✅ **Anti-forgery tokens** on state-changing actions
- ✅ **Real image validation:** uploads are checked by file header bytes, not just extension
- ✅ **Random file names** for uploaded photos and ownership proof
- ✅ **Server-set notification links:** only local URLs, never user-supplied

## 📦 Getting Started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (included with Visual Studio) or another SQL Server instance
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### Installation

1. **Clone the repository and restore packages:**
   ```bash
   git clone <your-repo-url>
   cd Tambayan
   dotnet restore
   ```

2. **Check the connection string** in `appsettings.json` (defaults to LocalDB):
   ```json
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TambayanDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   ```

3. **Set up the first admin account** with user secrets (keeps credentials out of source control):
   ```bash
   dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
   dotnet user-secrets set "SeedAdmin:Password" "YourStrongPassword1!"
   ```
   On startup, the app creates this admin if no user with that email exists.

4. **Run the app:**
   ```bash
   dotnet run
   ```
   In Development, pending migrations are applied automatically on startup.

5. **Open the app:**
   - http://localhost:5143
   - https://localhost:7206

### Useful Commands

```bash
# Development
dotnet run                 # Start the app
dotnet watch run           # Start with hot reload
dotnet build               # Build the project

# Database
dotnet ef migrations add <Name>   # Create a new migration
dotnet ef database update         # Apply migrations manually
dotnet ef migrations remove       # Undo the latest migration
```

## ✉️ Email Setup (Password Reset)

The Forgot Password flow sends its link through SMTP, configured under the `Email` section.

| Setting | Description |
|---------|-------------|
| `Email:Host` | SMTP server (for example `smtp.gmail.com`) |
| `Email:Port` | Usually `587` |
| `Email:EnableSsl` | `true` for most providers |
| `Email:Username` / `Email:Password` | SMTP login (for Gmail, use an [App Password](https://support.google.com/accounts/answer/185833)) |
| `Email:FromEmail` / `Email:FromName` | Sender shown to the user |
| `PasswordReset:BaseUrl` | *Optional.* Your public site URL (e.g. `https://tambayan.example.com`) so emailed links can't be altered by a forged Host header |

**Keep credentials out of source control.** Use user secrets locally and environment variables in production:

```bash
dotnet user-secrets set "Email:Host" "smtp.gmail.com"
dotnet user-secrets set "Email:Username" "you@example.com"
dotnet user-secrets set "Email:Password" "your-app-password"
dotnet user-secrets set "Email:FromEmail" "you@example.com"
```

**No SMTP yet?** If `Email:Host` isn't set, the reset link is written to the app log, and in Development it's also shown after you submit the form, so you can test locally.

## 📁 Project Structure

```
Tambayan/
├── Controllers/        # Account, Venues, Profile, Friends, MyPlaces, SpotLists,
│                       # CrowdPulses, VenueReviews, VenueQuestion, Notifications,
│                       # PlaceSubmissions, OwnershipClaims, PasswordReset, Home
├── Data/               # ApplicationDbContext (EF Core)
├── Helpers/            # ScoutRanks, PasswordPolicy, VenueImageStorage,
│                       # AvatarHelper, MapHelper, input rules
├── Migrations/         # EF Core migrations
├── Models/             # Venue, User, CrowdPulse, VenueReview, VenueQuestion,
│                       # Friendship, Notification, OwnershipClaim, PlaceEntry, ...
├── Services/           # VenuePulseService, NotificationService, LoginAttemptTracker,
│                       # PasswordResetTokenService, PasswordResetEmailSender
├── ViewComponents/     # NotificationBell, ProfileBadge, PlaceActions, AdminReviewLinks
├── Views/              # Razor views per controller + Shared layout and partials
├── wwwroot/            # css, images, and uploads (venue photos and avatars)
├── Program.cs          # App setup, auth, DI, admin seeding
└── Tambayan.csproj
```

## 🗄️ Data Model

| Entity | Purpose |
|--------|---------|
| `User` | Account with role, bio, avatar, and `ScoutPoints` |
| `Venue` | A place: category, address, vibe tags, official crowd status, approval state, photo |
| `CrowdPulse` | A user's crowd check-in for a venue |
| `VenueReview` | Star rating and comment |
| `VenueQuestion` | A question on a venue, with an optional answer |
| `PlaceEntry` | A user's Visited / Favourite / Want to Visit / Top Pick entry |
| `SpotList` | A user's titled list entry for a venue |
| `Friendship` | Friend request (Pending or Accepted) |
| `OwnershipClaim` | Owner's claim with uploaded proof; Pending, Approved, or Rejected |
| `Notification` | An admin-to-user message with an optional local link |

## 🤝 Contributing

Tambayan is community-driven. There are a few ways to help.

### As a user

1. **Create an account** and sign in
2. **Add a place:** go to *Add a Tambayan* and fill in the name, category, address, crowd status, vibe tags, and a photo
3. **Wait for review:** an admin checks for accuracy and duplicates, and you'll get a notification either way
4. **It goes live:** the place appears in the directory and you earn +1 ScoutPoint

**Guidelines:**
- Only submit real, active hangout or study spots with accurate details
- One submission per place; check the directory first
- Keep descriptions and reviews factual, not promotional
- Tag amenities and vibes honestly
- Be respectful

### As a business owner

Find your place, choose *Claim*, and upload proof of ownership. Once an admin approves, your place is marked verified and you can update its official crowd status and respond to the community.

### As a developer

1. Fork the repository
2. Create a branch: `git checkout -b feature/your-feature`
3. Make your changes and test locally
4. If you change the data model, add a migration: `dotnet ef migrations add <Name>`
5. Submit a pull request

## 🚀 Deployment

Migrations are applied automatically **only in Development**. For production:

1. Set the production connection string (environment variable or secret store)
2. Set `SeedAdmin:Email` and `SeedAdmin:Password` for the first admin account, plus the `Email:*` settings and `PasswordReset:BaseUrl` so reset emails work and link to your real site
3. Apply migrations: `dotnet ef database update` (or generate a SQL script with `dotnet ef migrations script`)
4. Publish: `dotnet publish -c Release`
5. Make sure `wwwroot/uploads/` is writable and persisted. Venue photos and avatars are stored there, and the database only keeps file names.

---

Built with ❤️ for students, barkadas, and everyone looking for a good place to tambay.
