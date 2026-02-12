using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddPolicy("UiDev", policy =>
        policy
            .WithOrigins("http://localhost:3000", "http://localhost:5173", "http://localhost:5432")
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});


var connString = builder.Configuration.GetConnectionString("Db");

builder.Services.AddDbContext<DonationsDb>(opt => opt.UseNpgsql(connString));

var app = builder.Build();
app.UseCors("UiDev");

// Ensure DB exists (beginner-friendly). In production, use migrations instead.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DonationsDb>();
    db.Database.EnsureCreated();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/donations", async (DonationsDb db) =>
    await db.Donations.OrderByDescending(d => d.CreatedAt).ToListAsync());

app.MapPost("/donations", async (DonationCreateDto dto, DonationsDb db) =>
{
    if (string.IsNullOrWhiteSpace(dto.UserName)) return Results.BadRequest("UserName required");
    if (dto.Amount <= 0) return Results.BadRequest("Amount must be > 0");

    var donation = new Donation
    {
        UserName = dto.UserName.Trim(),
        Amount = dto.Amount,
        ImageUrl = dto.ImageUrl?.Trim(),
        CreatedAt = DateTime.UtcNow
    };

    db.Donations.Add(donation);
    await db.SaveChangesAsync();

    return Results.Created($"/donations/{donation.Id}", donation);
});

app.Run("http://0.0.0.0:8080");

public record DonationCreateDto(string UserName, decimal Amount, string? ImageUrl);

public class Donation
{
    public int Id { get; set; }
    public string UserName { get; set; } = "";
    public decimal Amount { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DonationsDb : DbContext
{
    public DonationsDb(DbContextOptions<DonationsDb> options) : base(options) { }
    public DbSet<Donation> Donations => Set<Donation>();
}