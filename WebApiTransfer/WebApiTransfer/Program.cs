using Core.Interfaces;
using Core.Quartz;
using Core.Services;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Quartz.Spi;
using System.Data;
using WebApiTransfer.Quartz;
using WebApiTransfer.Worker;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbTransferContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddCors();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddSingleton<JobFactory>();
builder.Services.AddScoped<SeedCountriesJob>();
builder.Services.AddSingleton<IJobFactory, JobFactory>();
builder.Services.AddScoped<ICountrySeedWorker, CountrySeedWorker>();

var app = builder.Build();

using (var scoped = app.Services.CreateScope())
{
    var categoriesAppDbContext = scoped.ServiceProvider.GetRequiredService<AppDbTransferContext>();
    if (!categoriesAppDbContext.Countries.Any())
    {
        await DataSchelduler.Start(app.Services);
    }

}
   

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

var dirImageName = builder.Configuration.GetValue<string>("DirImageName") ?? "images";

var path = Path.Combine(Directory.GetCurrentDirectory(), dirImageName);
Directory.CreateDirectory(dirImageName);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(path),
    RequestPath = $"/{dirImageName}"
});

app.Run();
