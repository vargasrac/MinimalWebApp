using Microsoft.AspNetCore.Mvc;

namespace MinimalWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MoodController : ControllerBase
    {
        private static readonly string[] Moods =
        [
            "Remek", "Nem rossz", "Rendben van"
        ];

        /// <summary>
        /// Hangulat jelentés
        /// </summary>
        /// <returns></returns>
        [HttpGet(Name = "GetMood")]
        public IActionResult Get()
        {
            return Ok(new
            {
                Mood = $"A Világ mai hangulata: {Moods[Random.Shared.Next(Moods.Length)]}",
                Timestamp = DateTime.UtcNow
            });
        }
    }
}
