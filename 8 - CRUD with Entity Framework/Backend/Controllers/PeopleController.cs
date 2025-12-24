using Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    // http://localhost:5124/swagger/index.html 
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {   
        private IPeopleService _peopleService;

        /*
        It is better to receive it in the constructor in an injected manner
        public PeopleController()
        {   
            // We have to leave the responsibility of creating this object here
            _peopleService = new PeopleService();
        }*/
        /*public PeopleController(IPeopleService peopleService)
        {
            _peopleService = peopleService;
        }*/
        // To select which implementation we are going to have in this controller (see the Program.cs file)
        public PeopleController([FromKeyedServices("people2Service")] IPeopleService peopleService)
        {
            _peopleService = peopleService;
        }

        // Setting the word "all" as a keyword to access our service
        // http://localhost:5124/api/People/all
        [HttpGet("all")]
        public List<People> GetPeople() => Repository.People; // Specific data type response

        // Filtering information for response
        // http://localhost:5124/api/People/3
        // ActionResult is used to ensure that the service does not break when requesting a resource that does not exist.
        // Example of the above: http://localhost:5124/api/People/100
        /*[HttpGet("{id}/{some}")]
        public People Get(int id, string some)*/
        [HttpGet("{id}")]
        public ActionResult<People> Get(int id)
        {
            var people = Repository.People.FirstOrDefault(p => p.Id == id);

            if (people == null)
            {
                return NotFound();
            }

            return Ok(people);
        }

        // http://localhost:5124/api/People/search/e or http://localhost:5124/api/People/search/ter
        [HttpGet("search/{search}")]
        public List<People> Get(string search) => Repository.People.Where(p => p.Name.ToUpper().Contains(search.ToUpper())).ToList();

        // http://localhost:5124/api/People/
        [HttpPost]
        // IActionResult is an Interface that is used to indicate that a method will not return content (Nothing in the body).
        public IActionResult Add(People people)
        {
            if (!_peopleService.Validate(people))
            {
                return BadRequest();
            }

            Repository.People.Add(people);

            return NoContent();
        }
    }

    public class Repository
    {
        public static List<People> People = new List<People>
        {
            new People()
            {
                Id = 1, Name = "Monica", Birthdate = new DateTime(1990, 12, 3)
            },
            new People()
            {
                Id = 2, Name = "Sofia", Birthdate = new DateTime(1991, 12, 4)
            },
            new People()
            {
                Id = 3, Name = "Teresa", Birthdate = new DateTime(1992, 12, 5)
            },
            new People()
            {
                Id = 4, Name = "Joseline", Birthdate = new DateTime(1993, 12, 6)
            }
        };
    }

    public class People
    {
        public int Id {get; set;}
        public string Name {get; set;}
        public DateTime Birthdate {get; set;}
    }
}
