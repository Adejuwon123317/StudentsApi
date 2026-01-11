using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudentsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JuwonController : ControllerBase
    {
        [HttpGet("Greetingmessage")]
        [Authorize]
        public IActionResult Greetingmessage(string name)
        {
            return Ok($"Hi {name} Nice to meet you{name}");
        }
        [HttpGet("GradeCalculator")]
        public IActionResult GradeCalculator(String Name, int Score, int average = 0)
        {
            average = Score / 2;
            if (Score <= 39)
            {
                return Ok($"Sorry {Name} but the {Score} is too poor you are retaking the course");
            }
            else
            {
                return Ok($"You have passed {Name} congratulations with the score of {Score} and average of {average}");   
            }
           
        }    
    }

}
