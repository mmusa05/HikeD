# HikeD 🥾
### A Hiking Safety & Trail Management Web Application

HikeD is a full-stack web app built for hikers in Pakistan to explore trails, report hazards, track trips in real time, and request emergency rescue — all in one platform.

---

## Features

- **Trail Explorer** — Browse trails with details like difficulty, distance, elevation gain, estimated time, and best season. Admins can add/edit trails with images.
- **Interactive Maps** — Google Maps integration for visualizing trail locations and pinpointing hazard reports.
- **AI Hazard Detection** — Powered by Groq (LLaMA 3.1), the app fetches real-time AI-generated hazard alerts for trails in Pakistan.
- **Community Hazard Reports** — Users can report trail hazards with location, severity, and description. Admins review and approve reports.
- **Real-Time Trip Tracking** — GPS-based live trip tracking with route recording and safety check-ins.
- **Emergency SOS** — Users can submit emergency rescue requests with live location. Admins manage and dispatch rescue teams.
- **Community Forum** — Users can post hiking tips, trip reports, and advice. Full CRUD with post moderation.
- **Marketplace** — Buy and sell hiking gear listings within the community.
- **Role-Based Access** — Separate user and admin dashboards with session-based authentication.
- **Weather Integration** — Real-time weather data via OpenWeather API for trail conditions.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core (MVC), C#, .NET 10 |
| Frontend | Razor Views (.cshtml), Bootstrap, JavaScript |
| Database | SQL Server (LocalDB / MSSQL) |
| ORM | Entity Framework Core |
| Maps | Google Maps JavaScript API |
| AI | Groq API (LLaMA 3.1 8B) |
| Weather | OpenWeather API |
| Auth | Session-based authentication |

---

## Getting Started

### Prerequisites
- Visual Studio 2022+
- .NET 10 SDK
- SQL Server / LocalDB
- API keys for Google Maps, OpenWeather, and Groq

### Setup

1. **Clone the repo**
   ```bash
   git clone https://github.com/mmusa05/HikeD.git
   cd HikeD
   ```

2. **Add your API keys**

   Create `appsettings.Development.json` in the project root (this file is gitignored):
   ```json
   {
     "GoogleMapsApiKey": "your_google_maps_key",
     "OpenWeatherApiKey": "your_openweather_key",
     "GroqApiKey": "your_groq_key"
   }
   ```

3. **Set up the database**

   Update the connection string in `appsettings.json` if needed, then run:
   ```bash
   dotnet ef database update
   ```

4. **Run the app**
   ```bash
   dotnet run
   ```
   Or press **F5** in Visual Studio.

---

## Project Structure

```
HikeD/
├── Controllers/        # Auth, Trail, Hazard, Emergency, Community, Marketplace, Trip, TrackTrip
├── Models/             # EF Core models and DbContext
├── Views/              # Razor views per controller
├── wwwroot/            # Static files (CSS, JS, uploaded images)
├── appsettings.json    # Config (placeholders only)
└── Program.cs          # App startup and middleware
```

---

## Screenshots

> *Coming soon*

---

## Author

**Musaa** — [github.com/mmusa05](https://github.com/mmusa05)
