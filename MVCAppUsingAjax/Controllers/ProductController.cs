using MVCAppUsingAjax.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;

namespace MVCAppUsingAjax.Controllers
{
    public class ProductController : Controller
    {
        NorthwindEntities dc = new NorthwindEntities();
        public ViewResult DisplayProducts()
        {
            return View(dc.Products);
        }
        [HttpPost]
        public ViewResult SearchProduct(string SearchTerm)
        { 
            var Products= (from P in dc.Products where P.ProductName.Contains(SearchTerm) select P).ToList();
            return View("DisplayProducts",Products);
        }
        public JsonResult GetProducts(string term)
        {
            List<string> Products = dc.Products.Where(
                P => P.ProductName.StartsWith(term)).Select(P => P.ProductName).ToList();
            return Json(Products, JsonRequestBehavior.AllowGet);
        }
    }
}