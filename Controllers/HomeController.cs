using BusinessLayer.Interfaces;
using ClothingStore.Models;
using DataAccessLayer;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ClothingStore.Controllers
{
    public class HomeController : Controller
    {
        ClothingStoreContext _context;

        public HomeController(ClothingStoreContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //var productrange = await _productServices.GetProductInRange(20, 80);
            //var p = await _productServices.GetProductByName("Laptop");
            //var pp = await _productServices.GetProductHasDiscount();
            //var oo = await _productServices.GetListOfProducts();

            var pi = 88;
            return View();
        }
    }
}
