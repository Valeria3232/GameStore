using Microsoft.AspNetCore.Mvc;
using GameStore.Repositories;
namespace GameStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repository;
        public ProductController(IProductRepository repository) { _repository = repository; }
        public IActionResult Index() => View(_repository.GetAllProducts());
        // 1. Открыть пустую форму для добавления
        public IActionResult Create()
        {
            return View(new GameStore.Models.Product());
        }

        [HttpPost]
        public IActionResult Create(GameStore.Models.Product product)
        {
            try
            {
                // Если ID категории не передан (равен 0), ставим принудительно 1
                if (product.CategoryId == 0) product.CategoryId = 1;

                _repository.SaveProduct(product);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Если произошла ошибка, мы передадим её текст в View
                ViewBag.ErrorMessage = "ОШИБКА БАЗЫ ДАННЫХ: " + ex.Message;
                if (ex.InnerException != null)
                {
                    ViewBag.ErrorMessage += " | ПОДРОБНОСТИ: " + ex.InnerException.Message;
                }
                return View(product);
            }
        }

        // 3. Удалить товар по его ID
        public IActionResult Delete(int id)
        {
            _repository.DeleteProduct(id);
            return RedirectToAction("Index"); // Вернуться к списку
        }
    }
}