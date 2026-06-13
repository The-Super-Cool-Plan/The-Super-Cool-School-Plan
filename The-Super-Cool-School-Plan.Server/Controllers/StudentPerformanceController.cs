using Microsoft.AspNetCore.Mvc;
using The_Super_Cool_School_Plan.Server.models;

namespace The_Super_Cool_School_Plan.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentPerformanceController : ControllerBase
    {
        private static readonly List<StudentPerformance> performances = new();

        [HttpGet]
        public ActionResult<List<StudentPerformance>> GetAll()
        {
            return performances;
        }

        [HttpGet("{id}")]
        public ActionResult<StudentPerformance> GetById(int id)
        {
            var performance = performances.FirstOrDefault(p => p.Id == id);

            if (performance == null)
            {
                return NotFound();
            }

            return performance;
        }

        [HttpPost]
        public ActionResult<StudentPerformance> AddPerformance(StudentPerformance performance)
        {
            performance.Id = performances.Count + 1;
            performance.DateEntered = DateTime.Now;

            performances.Add(performance);

            return CreatedAtAction(nameof(GetAll), new { id = performance.Id }, performance);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var performance = performances.FirstOrDefault(p => p.Id == id);

            if (performance == null)
            {
                return NotFound();
            }

            performances.Remove(performance);

            return NoContent();
        }
    }
}