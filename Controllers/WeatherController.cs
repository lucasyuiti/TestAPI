using Microsoft.AspNetCore.Mvc;
using TestAPI.Models;

namespace TestAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private Greneer GetGreneer(int lvl)
        {
            return new Greneer
            {
                HP = ((lvl + 2) * 1000),
                Armor = ((lvl + 10) * 5000),
                Shield = 0,
                Damage = ((lvl + 1) * 100)
            };
        }

        [HttpGet]
        public async Task<IEnumerable<WeatherForecast>> GetWeather()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            }).ToArray();
        }

        [HttpPost]
        public async Task<string> GetDamageCalculation(int damage, int enemyLevel)
        {
            Greneer enemy = GetGreneer(enemyLevel);

            float damageReduction = enemy.Armor / (enemy.Armor + 100);
            float damageFinal = damage * (1f - damageReduction);



            return $"enemy is (HP: {enemy.HP}, Armor: {enemy.Armor}, Shield: {enemy.Shield}) Damage reduction = {damageReduction}, Enemy life = {enemy.HP - damageFinal}";
        }
    }
}
