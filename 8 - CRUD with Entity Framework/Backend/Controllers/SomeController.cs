using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SomeController : ControllerBase
    {
        // http://localhost:5124/api/some/sync
        [HttpGet("sync")]
        public IActionResult GetSync()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start();

            Thread.Sleep(1000);
            Console.WriteLine("Database connection finished");

            Thread.Sleep(1000);
            Console.WriteLine("Mail sending completed");

            Console.WriteLine("It's all over");

            stopwatch.Stop();

            return Ok(stopwatch.Elapsed);
        }

        // http://localhost:5124/api/some/async
        [HttpGet("async")]
        public async Task<IActionResult> GetAsync()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start();
            /*var task1 = new Task(() => {
                Thread.Sleep(1000);
                Console.WriteLine("Database connection finished");
            });*/
            var task1 = new Task<int>(() => {
                Thread.Sleep(1000);
                Console.WriteLine("Database connection finished");
                return 1;
            });

            var task2 = new Task<int>(() => {
                Thread.Sleep(1000);
                Console.WriteLine("Mail sending completed");
                return 2;
            });

            task1.Start();
            task2.Start();

            Console.WriteLine("Doing other thing");

            // await task1; // Don't run the next line until the previous code finishes
            var result1 = await task1;
            var result2 = await task2;

            Console.WriteLine("It's all over");

            // return Ok();
            // return Ok(result1);
            return Ok(result1 + " " + result2 + " " + stopwatch.Elapsed);
        }
    }
}
