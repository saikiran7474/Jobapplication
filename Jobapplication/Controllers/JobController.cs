using Jobapplication.Models;
using Jobapplication.Service;
using Microsoft.AspNetCore.Mvc;

namespace Jobapplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;
        public JobController(IJobService jobService) 
        {
            _jobService = jobService;
        }
        [HttpGet("Details")]
        public IActionResult GetJobDetails()
        {

            return Ok(_jobService.GetJobDetails());
        }

    }
}
