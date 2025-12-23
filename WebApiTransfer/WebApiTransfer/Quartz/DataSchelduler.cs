using Core.Quartz;
using Quartz;
using Quartz.Impl;
using Microsoft.Extensions.DependencyInjection;
using Quartz.Impl.AdoJobStore.Common;
using System.Data;

namespace WebApiTransfer.Quartz
{
    public static class DataSchelduler
    {
        public static async Task Start(IServiceProvider services)
        {
            var scheduler = await StdSchedulerFactory.GetDefaultScheduler();
            scheduler.JobFactory = services.GetRequiredService<JobFactory>();

            var job = JobBuilder.Create<SeedCountriesJob>()
                .WithIdentity("CountrySeedJob")
                .Build();

            var trigger = TriggerBuilder.Create()
                .StartNow()
                .WithIdentity("CountrySeedJob")
                .Build();

            await scheduler.ScheduleJob(job, trigger);
            await scheduler.Start();
        }
    }
}
