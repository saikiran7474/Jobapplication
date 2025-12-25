using Jobapplication.Models;

namespace Jobapplication.Service
{
    public class JobService : IJobService
    {
        public Job GetJobDetails()
        {
            var job = new Job
            {
                JobTitle = "Software Developer",
                Experience = 3.5f,
                CurrentSalary = 60000f,
                ExpectedSalary = 75000f,
                Skills = "C#, ASP.NET Core, SQL, JavaScript",
                NoticePeriod = 30
            };
            return job;
        }
    }

}
