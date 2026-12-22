using Microsoft.EntityFrameworkCore;
using StreamingApi.Data;
using StreamingApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<StreamingContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<MovieService>();
builder.Services.AddScoped<MovieQueries>();
builder.Services.AddScoped<TvShowQueries>();

var app = builder.Build();

// La base est recréée à chaque lancement, avec les mêmes données de départ.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StreamingContext>();
    DbInitializer.Reset(context);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
