using BellsFishShopAPI.Models;
using BellsFishShopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BellsFishShopAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public ActionResult<List<Menu>> GetAll() =>
            _menuService.GetAll();

        [HttpGet("{menuID}")]
        public ActionResult<Menu> Get(int menuID)
        {
            var menu = _menuService.Get(menuID);

            if (menu == null)
                return NotFound();

            return menu;
        }

        [HttpGet("Ref/{menuRef}")]
        public ActionResult<Menu> Get(string menuRef)
        {
            var menu = _menuService.GetByRef(menuRef);

            if (menu == null)
                return NotFound();

            return menu;
        }

        [HttpGet("Ref/{menuRef}/{itemName}")]
        public ActionResult<Menu> Get(string menuRef, string itemName)
        {
            var menu = _menuService.GetByItemName(menuRef, itemName);

            if (menu == null)
                return NotFound();

            return menu;
        }

        [HttpPost]
        public IActionResult Create(Menu menu)
        {
            _menuService.Add(menu);
            return CreatedAtAction(nameof(Get), new { MenuID = menu.MenuID }, menu);
        }

        [HttpPut("{menuID}")]
        public IActionResult Update(int menuID, Menu menu)
        {
            if (menuID != menu.MenuID)
                return BadRequest();

            var existingMenuID = _menuService.Get(menuID);
            if (existingMenuID is null)
                return NotFound();

            _menuService.Update(menu);

            return NoContent();
        }

        [HttpDelete("{menuID}")]
        public IActionResult Delete(int menuID)
        {
            var menu = _menuService.Get(menuID);

            if (menu is null)
                return NotFound();

            _menuService.Delete(menuID);

            return NoContent();
        }
    }
}
