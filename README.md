# CSM

CSM is a League of Legends statistics tool for Ranked Solo/Duo. A background server continuously collects ranked matches from the Riot Games API in four regions (EUW, EUNE, NA and KR), aggregates them into champion and build statistics, and serves them to a Windows desktop client. In the client you can browse tier lists, view the most played build for each champion, follow the Challenger leaderboard, look up players, and import a build's runes straight into the League of Legends client with one click.

![CSM home page](src/csm.Client/Resources/HomepageCSM.png)

## Features

### Tier lists
Champions ranked by win rate, with pick rate and number of games. You can see all positions at once or filter by position (Top, Jungle, Middle, Bottom, Support). Click a champion to open its build.

![Tier list](src/csm.Client/Resources/AllTierlistCSM.png)

### Champion builds
The most played build for a champion: items, summoner spells and runes, along with the build's win rate, pick rate and number of games. **One-click import** creates the rune page in the League of Legends client if it's running.

![Fizz build page](src/csm.Client/Resources/FizzBuildCSM.png)

### Leaderboard
The top 50 Challenger players for each region, with win rate, LP and games played. Click a player to open their profile.

![Leaderboard](src/csm.Client/Resources/LeaderboardEUW.png)

### Player profiles
Search for any player by region and Riot ID (`name#tag`) from the home page or the search bar. A profile shows the player's rank, overall win rate and KDA, their most played champions, and recent matches with items and summoner spells.

![Player profile](src/csm.Client/Resources/ProfileCSM.png)

## How it works

```
Riot API ──► csm.Server (background workers) ──► SQL Server ──► csm.Server (REST API) ──► csm.Client (WPF)
                                                                                             │
                                                    Data Dragon CDN (icons) ◄────────────────┤
                                                    League of Legends client (rune import) ◄─┘
```

- **`src/csm.Server`** is an ASP.NET Core application. It contains:
  - A pipeline of background workers that crawls ranked matches starting from each region's Challenger ladder, within the Riot API rate limits.
  - A REST API under `/api/v1` that serves the aggregated statistics.
- **`src/csm.Client`** is a WPF (MVVM) desktop application that shows the statistics. It loads icons from Riot's Data Dragon CDN.
- **`tests/`** contains xUnit test projects for the server and the client.

The client never contacts the Riot API directly. All Riot data comes from the CSM server's database, so the API key only lives on the server.

## Requirements

| Requirement | Notes |
|---|---|
| **Windows** | The client is a WPF application and only runs on Windows. The server runs anywhere .NET runs. |
| **.NET 10 SDK** | Both projects target .NET 10 (`net10.0` / `net10.0-windows`). |
| **SQL Server** | SQL Server Express, Developer edition or LocalDB. The default connection string uses Windows authentication against `localhost`. |
| **EF Core CLI** | `dotnet-ef`, used to create the database from the migrations. |
| **Riot API key** | A development key from the [Riot Developer Portal](https://developer.riotgames.com/). |
| **League of Legends** *(optional)* | Only needed for one-click rune import. It must be installed in `C:\Riot Games\League of Legends`. |
| **Visual Studio 2026** *(optional)* | With the *.NET desktop development* and *ASP.NET and web development* workloads. You can also use the `dotnet` CLI. |

## Setup

### 1. Get the code

Clone the repository and open a terminal in its root folder (the folder containing `csm.slnx`).

### 2. Create the `.env` file

Create a file called `.env` in the **csm.Server root**:

```env
RIOT_API_KEY=RGAPI-xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
CSM_API_BASE_URL=http://localhost:5021/
```

| Variable | Used by | Description |
|---|---|---|
| `RIOT_API_KEY` | Server | Your Riot API key. |
| `CSM_API_BASE_URL` | Client | Address of the CSM server. Optional; defaults to `http://localhost:5021/`. |

Both applications search the current folder and its parent folders for `.env`, so one file in the root works for both.

> `.env` is in `.gitignore`. Never commit your API key.
>
> Development keys **expire every 24 hours**. If the server starts logging errors from the Riot API, generate a new key on the developer portal and update `.env`.

### 3. Create `appsettings.json`

`appsettings.json` is also ignored by git, so you need to create it yourself in `src/csm.Server/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CSM;Trusted_Connection=True;TrustServerCertificate=true;"
  },
  "Pipeline": {
    "Regions": [ "euw1", "eun1", "na1", "kr" ]
  }
}
```

- **`DefaultConnection`**: adjust this to your SQL Server instance. For example:
  - SQL Server Express: `Server=localhost\\SQLEXPRESS;...`
  - LocalDB: `Server=(localdb)\\MSSQLLocalDB;...`
- **`Pipeline:Regions`**: the regions the server collects data from. Supported values are `euw1`, `eun1`, `na1` and `kr`. Fewer regions means the data within each region builds up faster, because all regions share one API key.

### 4. Create the database

Install the EF Core CLI once:

```bash
dotnet tool install --global dotnet-ef
```

Then apply the migrations, which creates the `CSM` database and all tables:

```bash
dotnet ef database update --project src/csm.Server
```

### 5. Run the server

```bash
dotnet run --project src/csm.Server --launch-profile http
```

The server starts on `http://localhost:5021`. The background workers start right away. They fetch the Challenger ladders, then match histories, then matches. The database is empty at first, so **let the server run for a while** before you expect tier lists and builds to show up. The ladder is available after the first minute or so. Builds and tier lists improve as more matches are collected.

You can check the API with the requests in `src/csm.Server/csm.Server.http`, or by opening e.g. `http://localhost:5021/api/v1/tierlist` in a browser.

### 6. Run the client

With the server running, start the client in a second terminal:

```bash
dotnet run --project src/csm.Client
```

Or set both `csm.Server` and `csm.Client` as startup projects in Visual Studio (*Solution → Configure Startup Projects → Multiple startup projects*).

### 7. Run the tests (optional)

```bash
dotnet test
```

The tests use an in-memory database and mocked services, so they need neither SQL Server, a Riot API key, nor a running server.

## API

All endpoints use `GET` and are prefixed with `/api/v1`. Segments in brackets are optional.

| Endpoint | Returns |
|---|---|
| `/tierlist[/{position}]` | Tier list, optionally for one position |
| `/champions/{champion}[/{position}[/{tier}]]` | Most played build, optionally by position and tier |
| `/ladder[/{server}]` | Most recent ladder, optionally for one region |
| `/summoner/{server}/{gameName}/{tagLine}` | Player profile |

## Troubleshooting

- **The client shows "Unable to reach the CSM server".** Check that the server is running and that `CSM_API_BASE_URL` matches its address.
- **Tier lists or builds are empty.** The server hasn't collected enough matches yet. Leave it running and check that rows are appearing in the `Builds` table.
- **The server logs `401`/`403` errors from Riot.** Your API key is missing or has expired. Update `RIOT_API_KEY` in `.env` and restart the server.
- **Rune import does nothing.** The League of Legends client must be running and logged in, and installed in `C:\Riot Games\League of Legends`. Import also fails if you have no free rune page slot and the current page can't be deleted.
- **`dotnet ef` can't connect to the database.** Check the connection string in `appsettings.json` and that the SQL Server service is running.

## Legal

CSM isn't endorsed by Riot Games and doesn't reflect the views or opinions of Riot Games or anyone officially involved in producing or managing Riot Games properties. Riot Games and all associated properties are trademarks or registered trademarks of Riot Games, Inc.
