using BellsFishShopAPI.Data;
using BellsFishShopAPI.Models;

namespace BellsFishShopAPI.Services
{
    public class OutletOpeningTimeService
    {
        private readonly ApplicationDbContext _context;

        public List<OutletOpeningTime> OutletOpeningTimes { get; }
        public int nextId = 9999;

        public OutletOpeningTimeService(ApplicationDbContext context)
        {
            _context = context;

            OutletOpeningTimes = _context.OutletOpeningTime.ToList();
        }

        public List<OutletOpeningTime> GetAll() => OutletOpeningTimes;

        public OutletOpeningTime? Get(int outletID) => OutletOpeningTimes.FirstOrDefault(a => a.OutletID == outletID);

        public void Add(OutletOpeningTime outletOpeningTime)
        {
            outletOpeningTime.OutletID = nextId++;
            OutletOpeningTimes.Add(outletOpeningTime);
        }

        public void Delete(int outletID)
        {
            var outletOpeningTime = Get(outletID);
            if (outletOpeningTime is null)
                return;

            OutletOpeningTimes.Remove(outletOpeningTime);
        }

        public void Update(OutletOpeningTime outletOpeningTime)
        {
            var index = OutletOpeningTimes.FindIndex(a => a.OutletID == outletOpeningTime.OutletID);
            if (index == -1)
                return;

            OutletOpeningTimes[index] = outletOpeningTime;
        }
    }
}
