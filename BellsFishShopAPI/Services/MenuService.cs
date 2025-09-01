using BellsFishShopAPI.Data;
using BellsFishShopAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BellsFishShopAPI.Services
{
    public class MenuService
    {
        private readonly ApplicationDbContext _context;

        public List<Menu> Menus { get; }
        public int nextId = 9999;

        public MenuService(ApplicationDbContext context)
        {
            _context = context;

            Menus = _context.Menu
                .Include(menu => menu.MenuCategory)
                !.ThenInclude(menuCategory => menuCategory.MenuItem)
                .ToList();
        }

        public List<Menu> GetAll() => Menus;

        public Menu? Get(int menuID) => Menus.FirstOrDefault(a => a.MenuID == menuID);

        public Menu? GetByRef(string menuRef) => Menus.FirstOrDefault(a => a.MenuRef == menuRef);

        public Menu? GetByItemName(string menuRef, string itemName) => _context.Menu
                .Include(menu => menu.MenuCategory)
                !.ThenInclude(menuCategory => menuCategory.MenuItem.Where(i => i.Title.Contains(itemName)))
                .AsNoTracking() //Needed for Where to work
                .FirstOrDefault(a => a.MenuRef == menuRef);
            
                

        public void Add(Menu menu)
        {
            menu.MenuID = nextId++;
            Menus.Add(menu);
        }

        public void Delete(int menuID)
        {
            var menu = Get(menuID);
            if (menu is null)
                return;

            Menus.Remove(menu);
        }

        public void Update(Menu menu)
        {
            var index = Menus.FindIndex(a => a.MenuID == menu.MenuID);
            if (index == -1)
                return;

            Menus[index] = menu;
        }
    }
}
