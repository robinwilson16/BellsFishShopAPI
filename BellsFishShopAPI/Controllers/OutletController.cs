using BellsFishShopAPI.Models;
using BellsFishShopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BellsFishShopAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OutletController : ControllerBase
    {
        private readonly OutletService _outletService;

        public OutletController(OutletService outletService)
        {
            _outletService = outletService;
        }

        [HttpGet]
        public ActionResult<List<Outlet>> GetAll() =>
            _outletService.GetAll();

        [HttpGet("{outletID}")]
        public ActionResult<Outlet> Get(int outletID)
        {
            var outlet = _outletService.Get(outletID);

            if (outlet == null)
                return NotFound();

            return outlet;
        }

        [HttpGet("Ref/{outletRef}")]
        public ActionResult<Outlet> Get(string outletRef)
        {
            var outlet = _outletService.GetByRef(outletRef);

            if (outlet == null)
                return NotFound();

            return outlet;
        }

        [HttpPost]
        public IActionResult Create(Outlet outlet)
        {
            _outletService.Add(outlet);
            return CreatedAtAction(nameof(Get), new { OutletID = outlet.OutletID }, outlet);
        }

        [HttpPut("{outletID}")]
        public IActionResult Update(int outletID, Outlet outlet)
        {
            if (outletID != outlet.OutletID)
                return BadRequest();

            var existingOutletID = _outletService.Get(outletID);
            if (existingOutletID is null)
                return NotFound();

            _outletService.Update(outlet);

            return NoContent();
        }

        [HttpDelete("{outletID}")]
        public IActionResult Delete(int outletID)
        {
            var outlet = _outletService.Get(outletID);

            if (outlet is null)
                return NotFound();

            _outletService.Delete(outletID);

            return NoContent();
        }
    }
}
