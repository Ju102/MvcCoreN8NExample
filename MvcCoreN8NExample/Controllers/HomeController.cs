using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcCoreN8NExample.Models;
using MvcCoreN8NExample.Services;

namespace MvcCoreN8NExample.Controllers
{
    public class HomeController : Controller
    {
        private readonly N8NService service;

        public HomeController(N8NService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("http://www.marca.com");
            urlList.Add("https://www.elpais.com");
            urlList.Add("https://www.fcbarcelona.es/es/");
            urlList.Add("https://www.casadellibro.com/");
            ViewData["urls"] = urlList;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string paginaweb)
        {
            List<string> urlList = new List<string>();
            urlList.Add("http://www.marca.com");
            urlList.Add("https://www.elpais.com");
            urlList.Add("https://www.fcbarcelona.es/es/");
            urlList.Add("https://www.casadellibro.com/");
            ViewData["urls"] = urlList;

            Response response = await this.service.Execute(paginaweb);
            return View(response.Imagenes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
