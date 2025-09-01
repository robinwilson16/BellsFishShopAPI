using BellsFishShopAPI.Data;
using BellsFishShopAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BellsFishShopAPI.Services
{
    public class OutletService
    {
        private readonly ApplicationDbContext _context;

        public List<Outlet> Outlets { get; }
        public int nextId = 9999;

        public OutletService(ApplicationDbContext context)
        {
            _context = context;

            Outlets = _context.Outlet
                .Include(outlet => outlet.OutletFacility)
                !.ThenInclude(outletFacility => outletFacility.Facility)
                .Include(outlet => outlet.OutletOpeningTime)
                .ToList();
        }

        public List<Outlet> GetAll() => Outlets;

        public Outlet? Get(int outletID) => Outlets.FirstOrDefault(a => a.OutletID == outletID);

        public Outlet? GetByRef(string outletRef) => Outlets.FirstOrDefault(a => a.OutletRef == outletRef);

        public void Add(Outlet outlet)
        {
            outlet.OutletID = nextId++;
            Outlets.Add(outlet);
        }

        public void Delete(int outletID)
        {
            var outlet = Get(outletID);
            if (outlet is null)
                return;

            Outlets.Remove(outlet);
        }

        public void Update(Outlet outlet)
        {
            var index = Outlets.FindIndex(a => a.OutletID == outlet.OutletID);
            if (index == -1)
                return;

            Outlets[index] = outlet;
        }
    }
}
