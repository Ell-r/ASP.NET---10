using Core.Interfaces;
using Quartz;

namespace Core.Quartz
{
    public class SeedCountriesJob : IJob
    {

        private readonly ICountrySeedWorker _seedService;

        public SeedCountriesJob(ICountrySeedWorker seedService)
        {
            _seedService = seedService;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _seedService.SeedAsync("countries");
        }
    }
}
