using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<ContactDb>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("ContactDb");
    options
        .UseNpgsql(connectionString)
        .UseSnakeCaseNamingConvention();
});
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

#region Endpoints
var contactsApi = app.MapGroup("/api/contacts");

contactsApi.MapGet("/", async (ContactDb db) =>
    Results.Ok(await db.Contacts.ToListAsync()));

contactsApi.MapPost("/", async (Contact inputContact, ContactDb db) =>
{
    db.Contacts.Add(inputContact);
    await db.SaveChangesAsync();

    return Results.Created($"/{inputContact.Id}", inputContact);
});
#endregion

app.Run();

class Contact
{
    public int Id { get; set; }
    required public string FirstName { get; set; }
    required public string LastName { get; set; }
    public int? Age { get; set; }
    public string? Address { get; set; }
}

sealed class ContactDb(DbContextOptions<ContactDb> options) : DbContext(options)
{
    public DbSet<Contact> Contacts => Set<Contact>();
}