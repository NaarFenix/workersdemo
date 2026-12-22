using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkersApp.Data;
using WorkersApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

static string Row(Worker w) =>
    $"<tr><td>{WebUtility.HtmlEncode(w.FullName)}</td><td>{WebUtility.HtmlEncode(w.Role)}</td><td>{w.Wage}</td></tr>";

app.MapGet("/workers", async (AppDbContext db) =>
{
    var workers = await db.Workers.ToListAsync();
    return Results.Content(string.Concat(workers.Select(Row)), "text/html");
});

app.MapPost("/workers", async ([FromForm] Worker worker, AppDbContext db) =>
{
    db.Workers.Add(worker);
    await db.SaveChangesAsync();
    return Results.Content(Row(worker), "text/html");
}).DisableAntiforgery();

app.Run();