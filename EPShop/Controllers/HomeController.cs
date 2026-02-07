using EPShop.Models;
using EPShop.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Threading.Tasks;

namespace EPShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IApiHelper _apiHelper;
        public HomeController(ILogger<HomeController> logger, IApiHelper apiHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
        }


      
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Products()
        {
            
            var model = await _apiHelper.RestSharpAsync<List<HomeProductModel>>(ApiConfig.BaseUrl, "ProductApi/Get",RestSharp.Method.Get);
            if (model.IsSuccessStatusCode)
            {
                return View(model.Data);
            }
            return View(null);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(HomeProductModel homeProductModel)
        {
            var model = new HomeProductModel()
            {
                Id = homeProductModel.Id,
                DateTime = homeProductModel.DateTime,
                Description = homeProductModel.Description,
                Name = homeProductModel.Name,
                Price = homeProductModel.Price,
                ProductType = homeProductModel.ProductType
            };
            var response = await _apiHelper.RestSharpAsync<object>(ApiConfig.BaseUrl, "ProductApi/Create", RestSharp.Method.Post, model);
            if (!response.IsSuccessStatusCode)
                return NotFound();

            return RedirectToAction("Products");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _apiHelper.RestSharpAsync<HomeProductModel>(ApiConfig.BaseUrl, $"ProductApi/GetById/{id}", RestSharp.Method.Get);
            if (!response.IsSuccessStatusCode || response == null)
                return NotFound();

            return View(response.Data);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(HomeProductModel homeProductModel)
        {
            var model = new HomeProductModel()
            {
                Id = homeProductModel.Id,
                DateTime = homeProductModel.DateTime,
                Description = homeProductModel.Description,
                Name = homeProductModel.Name,
                Price = homeProductModel.Price,
                ProductType = homeProductModel.ProductType
            };

            var response = await _apiHelper.RestSharpAsync<HomeProductModel>(ApiConfig.BaseUrl, $"ProductApi/Update", RestSharp.Method.Put, model);

            return RedirectToAction("Products");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _apiHelper.RestSharpAsync<object>(ApiConfig.BaseUrl, $"ProductApi/Delete/{id}", RestSharp.Method.Delete);

            return RedirectToAction("Products");
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var response = await _apiHelper.RestSharpAsync<HomeProductModel>(ApiConfig.BaseUrl, $"ProductApi/GetById/{id}", RestSharp.Method.Get);


            return View(response.Data);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
