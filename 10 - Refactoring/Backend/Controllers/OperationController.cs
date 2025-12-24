using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// To be able to run this project on Linux Using VS Code and .Net (dotnet), please run "dotnet watch" to run this
// Or dotnet run and add at the end of the url given "/swagger"
// We have: http://localhost:5124/api/operation?a=2&b=3 or http://localhost:5124/swagger/index.html

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : ControllerBase
    {
        [HttpGet]
        public decimal Get(decimal a, decimal b)
        {
            return a + b;
        }

        [HttpPost]
        /*public decimal Add(decimal a, decimal b, Numbers numbers)
        {
            return a - b;
        }*/

        // Create a custom header in the API client and send it as part of the request, for example "X-Some: Duck". 
        // (Example to get a custom header from a possible third-party service)
        public decimal Add(Numbers numbers, [FromHeader] string Host, 
            [FromHeader(Name = "Content-Length")] string ContentLength, // How to rename parameters that already come in the header
            [FromHeader(Name = "X-Some")] string Xsome) 
        {
            Console.WriteLine(Xsome);
            Console.WriteLine(ContentLength);
            Console.WriteLine(Host);
            return numbers.A - numbers.B;
        }

        [HttpPut]
        public decimal Edit(decimal a, decimal b)
        {
            return a * b;
        }

        [HttpDelete]
        public decimal Delete(decimal a, decimal b)
        {
            return a / b;
        }
    }

    public class Numbers
    {
        public decimal A {get; set;}
        public decimal B {get; set;}
    }
}
