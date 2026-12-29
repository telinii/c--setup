using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<RestaurantContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/dishes", async (RestaurantContext db) =>
    await db.Dishes.AsNoTracking().ToListAsync());

app.MapGet("/dishes/{id:int}", async (int id, RestaurantContext db) =>
{
    var dish = await db.Dishes.FindAsync(id);
    return dish is null ? Results.NotFound() : Results.Ok(dish);
});

app.MapPost("/dishes", async (Dish dish, RestaurantContext db) =>
{
    dish.Id = 0; // ignora um Id eventualmente enviado no JSON
    db.Dishes.Add(dish);
    await db.SaveChangesAsync();
    return Results.Created($"/dishes/{dish.Id}", dish);
});

app.MapPut("/dishes/{id:int}", async (int id, Dish input, RestaurantContext db) =>
{
    var dish = await db.Dishes.FindAsync(id);
    if (dish is null) return Results.NotFound();

    dish.Name = input.Name;
    dish.Price = input.Price;
    dish.Category = input.Category;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/dishes/{id:int}", async (int id, RestaurantContext db) =>
{
    var dish = await db.Dishes.FindAsync(id);
    if (dish is null) return Results.NotFound();

    db.Dishes.Remove(dish);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
