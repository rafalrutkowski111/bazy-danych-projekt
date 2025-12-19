using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using OnlineStore.Data.Contexts;
using OnlineStore.Data.Models.Mongo.Documents;
using OnlineStore.Data.Settings;
using Postgres = OnlineStore.Data.Models.Postgres;
using SqlServer = OnlineStore.Data.Models.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactDev", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SqlServerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")
    ));

builder.Services.AddDbContext<PostgresContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoDB"));

builder.Services.AddSingleton<MongoContext>();

var app = builder.Build();

//seed, wymagany do testów
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SqlServerContext>();

    if (!db.Categories.Any())
    {
        db.Categories.Add(new SqlServer.Category { Name = "Default Category" });
    }

    if (!db.Brands.Any())
    {
        db.Brands.Add(new SqlServer.Brand { Name = "Default Brand" });
    }

    if (!db.Roles.Any())
    {
        db.Roles.Add(new SqlServer.Role { Name = "User" });
    }

    db.SaveChanges();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PostgresContext>();

    if (!db.Categories.Any())
    {
        db.Categories.Add(new Postgres.Category { Name = "Default Category" });
    }

    if (!db.Brands.Any())
    {
        db.Brands.Add(new Postgres.Brand { Name = "Default Brand" });
    }

    if (!db.Roles.Any())
    {
        db.Roles.Add(new Postgres.Role { Name = "User" });
    }

    db.SaveChanges();
}

using (var scope = app.Services.CreateScope())
{
    var mongo = scope.ServiceProvider.GetRequiredService<MongoContext>();

    if (!await mongo.Users.Find(_ => true).AnyAsync())
    {
        await mongo.Users.InsertOneAsync(new UserDocument
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            PasswordHash = "hashedpass",
            Role = "User",
            RegisteredAt = DateTime.UtcNow
        });
    }

    if (!await mongo.Products.Find(_ => true).AnyAsync())
    {
        await mongo.Products.InsertOneAsync(new ProductDocument
        {
            Name = "Default Product",
            Description = "Seed product",
            Price = 10,
            StockAvailable = 100,
            Category = "Default Category",
            Brand = "Default Brand"
        });
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
