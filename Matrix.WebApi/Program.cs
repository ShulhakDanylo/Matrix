using Matrix.DAL.Data;
using Matrix.WebApi.Extensions;
using Microsoft.EntityFrameworkCore;
using Matrix.BLL.Mappers;
using Matrix.BLL.Services;
using FluentValidation.AspNetCore;
using Matrix.BLL.Commands.Users.Register;
using Matrix.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Matrix.DAL.Repositories.Interfaces.Base;
using Matrix.DAL.Repositories.Realizations.Base;
using Matrix.DAL.Repositories.Realizations.Users;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); 
builder.Services.AddSignalR();
builder.Services.AddHostedService<TaskExecutorService>();
builder.Services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
builder.Services.AddServicesFromAssembly(typeof(TokenService).Assembly);
builder.Services.AddRepositoriesFromAssembly(typeof(UserRepository).Assembly);
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(UsersProfile).Assembly);
});

builder.Services.AddFluentValidation(cfg =>
{
    cfg.RegisterValidatorsFromAssemblyContaining<UsersProfile>();
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateUserHandler>();
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<MatrixDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsAssembly(typeof(MatrixDbContext).Assembly.FullName);
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");
app.UseRouting();
app.MapControllers();
app.UseHttpsRedirection();

app.Run();
