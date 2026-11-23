using Microsoft.AspNetCore.Mvc;

namespace MinimalWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MoodController : ControllerBase
    {
        private static readonly string[] Moods =
        [
            "Remek", "Nem rossz", "Cool"
        ];

        [HttpGet(Name = "GetMood")]
        public string Get()
        {
            return $"A világ hangulata: {Moods[Random.Shared.Next(Moods.Length)]}";
        }
    }
}
