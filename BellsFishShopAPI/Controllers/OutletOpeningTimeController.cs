using BellsFishShopAPI.Models;
using BellsFishShopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BellsFishShopAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OutletOpeningTimeController : ControllerBase
    {
        private readonly OutletOpeningTimeService _outletOpeningTimeService;

        public OutletOpeningTimeController(OutletOpeningTimeService outletOpeningTimeService)
        {
            _outletOpeningTimeService = outletOpeningTimeService;
        }

        [HttpGet]
        public ActionResult<List<OutletOpeningTime>> GetAll() =>
            _outletOpeningTimeService.GetAll();

        [HttpGet("{outletID}")]
        public ActionResult<OutletOpeningTime> Get(int outletID)
        {
            var outletOpeningTime = _outletOpeningTimeService.Get(outletID);

            if (outletOpeningTime == null)
                return NotFound();

            return outletOpeningTime;
        }

        [HttpPost]
        public IActionResult Create(OutletOpeningTime outletOpeningTime)
        {
            _outletOpeningTimeService.Add(outletOpeningTime);
            return CreatedAtAction(nameof(Get), new { OpeningTime1 = outletOpeningTime.OpeningTime1 }, outletOpeningTime);
        }

        [HttpPut("{outletID}")]
        public IActionResult Update(int outletID, OutletOpeningTime outletOpeningTime)
        {
            if (outletID != outletOpeningTime.OutletID)
                return BadRequest();

            var existingOutletID = _outletOpeningTimeService.Get(outletID);
            if (existingOutletID is null)
                return NotFound();

            _outletOpeningTimeService.Update(outletOpeningTime);

            return NoContent();
        }

        [HttpDelete("{outletID}")]
        public IActionResult Delete(int outletID)
        {
            var outletOpeningTime = _outletOpeningTimeService.Get(outletID);

            if (outletOpeningTime is null)
                return NotFound();

            _outletOpeningTimeService.Delete(outletID);

            return NoContent();
        }
    }
}
