using AutoMapper;
using Core.Interfaces;
using Core.Models.Location;
using Domain;
using Domain.Entities.Location;
using System.Text.Json;

namespace WebApiTransfer.Worker
{
    public class CountrySeedWorker(IMapper mapper, AppDbTransferContext context) : ICountrySeedWorker
    {

        public async Task SeedAsync(string helper)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Helpers/JsonData", helper + ".json");

            if (!File.Exists(path))
                throw new Exception("Такого файлу не знайдено. Seed неможливий");

            var json = await File.ReadAllTextAsync(path);
            var countries = JsonSerializer.Deserialize<List<CountrySeedModel>>(json);
            var entities = mapper.Map<List<CountryEntity>>(countries);
            await context.Countries.AddRangeAsync(entities);
            await context.SaveChangesAsync();
        }
    }
}
