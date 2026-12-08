using GymRoutineManager.Application.Services;
using GymRoutineManager.Infrastructure.Data;
using GymRoutineManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using GymRoutineManager.Application.Contracts;


var builder = WebApplication.CreateBuilder(args);


var conexion = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<GymContext>(options =>
    options.UseMySql(
        conexion,
        new MySqlServerVersion(new Version(8, 0, 0)),
        b => b.MigrationsAssembly("GymRoutineManager.Infrastructure")
    )
);

// -------------------- Repositorios --------------------
builder.Services.AddScoped<IRoutineRepository, RoutineRepository>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IProgressRepository, ProgressRepository>();

// -------------------- Servicios --------------------
builder.Services.AddScoped<RoutineService>();
builder.Services.AddScoped<ExerciseService>();
builder.Services.AddScoped<IProgressService, ProgressService>();

// -------------------- CORS --------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost5500",
        policy =>
        {
            policy.WithOrigins("http://localhost:5500")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// -------------------- Controllers --------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();

// -------------------- Middleware --------------------
app.UseCors("AllowLocalhost5500");
app.UseStaticFiles(); 

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers(); 
});


app.MapFallback(context =>
{

    if (!context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.ContentType = "text/html";
        return context.Response.SendFileAsync("wwwroot/frontend/login.html");
    }


    context.Response.StatusCode = 404;
    return Task.CompletedTask;
});

app.Run();
