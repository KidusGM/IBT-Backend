using AddisEatsNew.Api.Models;
//using Microsoft.AspNetCore.Mvc;
namespace AddisEatsNew.Api.Services.MenuItemServices;

public class MenuItemServices  : IMenuItemServices
{

    private readonly List<MenuItem> _menuitems = new()

    {
         new MenuItem { Id = 1, Name = "Burger", Category = "Food", PriceSantim = 1050 },
      new MenuItem { Id = 2, Name = "Piza", Category = "Food", PriceSantim = 1350 },
        new MenuItem { Id = 3, Name = "Chekolte-Cake", Category = "Dessert", PriceSantim = 1650 },
        new MenuItem { Id = 4, Name = "Grilled-Chicken", Category = "Main Dish", PriceSantim = 2050 },
         new MenuItem { Id = 5, Name = "Stake", Category = "Main Dish", PriceSantim = 2650 },
          new MenuItem { Id = 6, Name = "French-Fries", Category = "Side Dish", PriceSantim = 750 },

           };
        //public MenuItemServices()
        //{
        //    _menuitems = new List<MenuItem>();
        //    {
        //        new MenuItem { Id = 1, Name = "Burger", Category = "Food", PriceSantim = 1050 },
        //    new MenuItem { Id = 2, Name = "Piza", Category = "Food", PriceSantim = 1350 },
        //     new MenuItem { Id = 3, Name = "Chekolte-Cake", Category = "Dessert", PriceSantim = 1650 },

        //     };
        //}

    public List<MenuItem> GetAll(string? category)

    {
        var items = _menuitems
           .Where(x => category == null || x.Category == category).ToList();
    return items;
    }

    public MenuItem GetById(int id) {

        return _menuitems.Where(m => m.Id == id).FirstOrDefault();
    }
}
