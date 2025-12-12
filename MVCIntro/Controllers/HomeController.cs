using MVCIntro.Models;
using System;
using Microsoft.AspNetCore.Mvc;
using MVCIntro.ViewModels;
namespace MVCIntro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>()
            {
                new Product("Image" , "Prod1" , "Bu prod 1 di",10 , 8.5f ,"Prods?" , "Black" ),
                new Product("Image22" , "Prod12" , "Bu prod 12 di",102 , 82.52f ,"Prods22?" , "Black22" )
            };
            HomeVM homeVM = new HomeVM()
            {
                Products = products  
            };
            return View(homeVM);
        }
        public IActionResult Product()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }

    }
}