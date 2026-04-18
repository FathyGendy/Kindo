<div align="center">

# Kindo — Kindness, Made Visible

[![Live Demo](https://img.shields.io/badge/Live_Demo-kindo.runasp.net-blue?style=for-the-badge)](https://kindo.runasp.net/)
[![GitHub](https://img.shields.io/badge/GitHub-FathyGendy%2FKindo-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/FathyGendy/Kindo)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/)
[![EF Core](https://img.shields.io/badge/EF%20Core-Database-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Data-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![SignalR](https://img.shields.io/badge/SignalR-Realtime-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/signalr/)
[![Hangfire](https://img.shields.io/badge/Hangfire-Jobs-2D2D2D?style=for-the-badge)](https://www.hangfire.io/)
[![D3.js](https://img.shields.io/badge/D3.js-Visualization-F9A03C?style=for-the-badge&logo=d3dotjs&logoColor=white)](https://d3js.org/)
[![Leaflet](https://img.shields.io/badge/Leaflet-Maps-199900?style=for-the-badge&logo=leaflet&logoColor=white)](https://leafletjs.com/)

> **“Small acts. Real ripples.”**

</div>

Kindo is a server-rendered ASP.NET Core MVC social platform where users share small acts of kindness (**Kindos**) and explore how those actions inspire others through **ripple chains** and a **global impact map**.

---

## Screenshots

**Landing**
![Kindo Landing](docs/screenshots/landing.jpeg)

<br>

| Login | Feed |
|:---:|:---:|
| <img src="docs/screenshots/login.jpeg" width="400" alt="Login"> | <img src="docs/screenshots/feed.jpeg" width="400" alt="Feed"> |

<br>

**Global Impact Map**
![Global Impact Map](docs/screenshots/impact-map.jpeg)

---

## Key Features

### Core Social
- **Kindo feed**: create posts, tag acts, react, comment, save, and follow other users
- **Profiles & relationships**: followers/following, saved Kindos, user activity

### Visualizing Impact
- **Ripple Chain visualization (D3.js)**: renders inspiration links between Kindos to show how kindness spreads
- **Global Impact Map (Leaflet.js)**: maps Kindos by location (city/country) for a “world view” of impact

### Real-time & Messaging
- **Conversations + messages (SignalR)**: live updates for chat and messaging UX

### Challenges & Gamification
- **Challenges + badges (Hangfire)**: background jobs for awarding badges and expiring challenges

### Security & Resilience
- **Identity + cookie auth**: ASP.NET Core Identity
- **CSRF protection**: antiforgery enabled by default for MVC actions
- **Rate limiting**: scoped policies for auth routes, chat endpoints, and hub connections
- **Safer defaults**: server header disabled; hardened antiforgery cookie behavior by environment

---

## Technical Architecture

Kindo uses a classic MVC + Razor approach for fast, server-rendered UX, with a layered structure around EF Core repositories/services.

### Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Backend** | ASP.NET Core MVC, Razor Views (.NET 9) |
| **Database** | SQL Server, Entity Framework Core (code-first migrations) |
| **Auth** | ASP.NET Core Identity (cookie authentication) |
| **Real-time** | SignalR |
| **Background jobs** | Hangfire (SQL Server storage) |
| **Visualization** | D3.js (Ripple Chain) |
| **Maps** | Leaflet.js (Impact Map) |

---
Built with ❤️ by Fathy
