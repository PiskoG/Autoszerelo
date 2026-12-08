using Autoszerelo.Api.Data;
using Autoszerelo.Api.Models;
using Microsoft.EntityFrameworkCore;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Api.Services;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
            policy.WithOrigins("http://localhost:5111")
                .AllowAnyHeader()
                .AllowAnyMethod());
    });
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("AutoszereloDb")));
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddSingleton<IWorkHourEstimator, WorkHourEstimator>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
    
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    UserSeeder.Seed(dbContext, passwordHasher);
}
app.UseExceptionHandler("/Error");
app.UseCors("Frontend");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();