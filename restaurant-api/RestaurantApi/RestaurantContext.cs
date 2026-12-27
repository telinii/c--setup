using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

public class RestaurantContext : DbContext
{
    public RestaurantContext(DbContextOptions<RestaurantContext> options) : base(options) { }
    public DbSet<Dish> Dishes => Set<Dish>();
}
