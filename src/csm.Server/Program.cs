using csm.Server.Riot;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DotNetEnv;
using csm.Server.Pipeline;
using csm.Server.DTO;
using System.Text.Json;
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHostedService<Initial>();
builder.Services.AddHostedService<MatchIdWorker>();
builder.Services.AddHostedService<MatchDataWorker>();
builder.Services.AddHostedService<DBWorker>();
builder.Services.AddHostedService<DelayedDBWorker>();

builder.Services.AddSingleton<SharedQueue>();

//Ihttpclientfactory
builder.Services.AddHttpClient();

builder.Services.AddSingleton<RiotRateLimiter>();
builder.Services.AddTransient<RiotService>();
builder.Services.AddScoped<csm.Server.Services.SummonerService>();
builder.Services.AddScoped<csm.Server.Services.TierlistService>();
builder.Services.AddScoped<csm.Server.Services.BuildService>();
builder.Services.AddScoped<csm.Server.Services.DragontailService>();
builder.Services.AddScoped<csm.Server.Services.LadderService>();

builder.Services.AddDbContext<csm.Server.Data.AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

var summoner = app.MapGroup("/api/v1/summoner");

summoner.MapGet("/{server}/{gameName}/{tagLine}", async (csm.Server.Services.SummonerService summonerService, string server, string gameName, string tagLine, int count = 10) =>
{
    var obj = await summonerService.GetSummonerProfileAsync(server, gameName, tagLine, count);

    if (obj == null)
    {
        return Results.NotFound($"Could not find summoner '{gameName}#{tagLine}' on '{server}'");
    }

    return Results.Ok(obj);
});

summoner.MapGet("/{server}/{gameName}/{tagLine}/{matchid}", async (RiotService riotservice, string server, string matchid) =>
{
    var route = RegionRouter.Resolve(server);

    var regional = route.Regional;

    try
    {
        var obj = await riotservice.GetMatchData(regional, matchid);
        return obj;
    }
    catch(Exception ex)
    {
        throw new Exception($"Could not fetch match data from: {matchid}", ex);
    }

});

// get all player info and display it using wpf
//summoner.MapGet("/{server}/{name}", (string name, int count = 10) => );

/*
Get a specific match on player profile
summoner.MapGet("/{server}/{name}/{matchid}", lambda)

Get most played champions
summoner.MapGet("/{server}/{name}/champions", lambda)

Get live game
summoner.MapGet("/{server}/{name}/live", lambda function)

We should have a PUT request for a refresh

summoner.MapPut("/{server}/{name}/refresh", lambda)
 */

var ladder = app.MapGroup("/api/v1/ladder");

ladder.MapGet("/", async (csm.Server.Services.LadderService ladderService) =>
{
    var obj = await ladderService.GetLadderAsync();

    if (obj == null)
    {
        return Results.NotFound("Could not return the ranked ladder");
    }

    return Results.Ok(obj);
});

//Get ladder for a specific server
ladder.MapGet("/{server}", async (string server, csm.Server.Services.LadderService ladderService) =>
{
    var obj = await ladderService.GetLadderByServerAsync(server);

    if (obj == null)
    {
        return Results.NotFound($"Could not return the ranked ladder for '{server}'");
    }

    return Results.Ok(obj);
});

//Update ladder with PUT req
//ladder.MapPut("/{server}", lambda)


var build = app.MapGroup("/api/v1/champions");

/*
Get a champions build based on tier and lane 
build.MapGet("/{championName}", (string championName, string lane, string tier) => ...) 
*/

build.MapGet("/{championName}", async (csm.Server.Services.BuildService buildService, string championName) =>
{
    var obj = await buildService.GetBuildAsync(championName);
    if (obj == null)
    {
        return Results.NotFound($"Could not return a build for champion '{championName}'");
    }
    return Results.Ok(obj);
});

build.MapGet("/{championName}/{position}", async (csm.Server.Services.BuildService buildService, string championName, string position) =>
{
    var obj = await buildService.GetBuildAsync(championName, position);
    if (obj == null)
    {
        return Results.NotFound($"Could not return a build for champion '{championName}' in position '{position}'");
    }
    return Results.Ok(obj);
});

build.MapGet("/{championName}/{position}/{tier}", async (csm.Server.Services.BuildService buildService, string championName, string position, int tier) =>
{
    var obj = await buildService.GetSpecificTierBuildAsync(championName, tier.ToString(), position);
    if (obj == null)
    {
        return Results.NotFound($"Could not return a build for champion '{championName}' in position '{position}' and tier '{tier}'");
    }
    return Results.Ok(obj);
});

var tierlist = app.MapGroup("/api/v1/tierlist");

tierlist.MapGet("/", async (csm.Server.Services.TierlistService tierlistservice) =>
{
    var obj = await tierlistservice.GetTierlistAsync();

    if (obj == null)
    {
        return Results.NotFound("Could not return a tier list");
    }

    return Results.Ok(obj);   
});

tierlist.MapGet("/{position}", async (csm.Server.Services.TierlistService tierlistservice, string position) =>
{
    var obj = await tierlistservice.GetSpecificTierlistAsync(position);

    if (obj == null)
    {
        return Results.NotFound("Could not return a tier list for the specified position");
    }

    return Results.Ok(obj);
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
