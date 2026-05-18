using Microsoft.AspNetCore.Mvc;
using NumberToWordsWeb.Models;
using NumberToWordsWeb.Services;

namespace NumberToWordsWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly NumberToWordsService _service;

        public HomeController()
        {
            _service = new NumberToWordsService();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new NumberToWordsModel());
        }

        [HttpPost]
        public IActionResult Index(NumberToWordsModel model)
        {
            try
            {
                if (decimal.TryParse(model.InputNumber, out decimal amount))
                {
                    model.Result = _service.ConvertAmount(amount);
                }
                else
                {
                    model.Result = "INVALID INPUT";
                }
            }
            catch (Exception ex)
            {
                model.Result = ex.Message;
            }

            return View(model);
        }
    }
}