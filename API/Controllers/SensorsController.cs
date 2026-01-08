using Microsoft.AspNetCore.Mvc;

namespace AquaFlow.API
{
    [ApiController]
    [Route("api/sensors")]
    public class SensorsController : ControllerBase
    {
        
        public static List<SensorItem> Sensors = new List<SensorItem>();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Sensors);
        }

        [HttpPost]
        public IActionResult Create(SensorItem sensor)
        {
            Sensors.Add(sensor);
            return Ok(sensor.Id); 
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var item = Sensors.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                Sensors.Remove(item);
            }
            return Ok();
        }
    }
}