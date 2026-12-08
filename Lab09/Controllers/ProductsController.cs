using Microsoft.AspNetCore.Mvc;
using Lab09.Data;
using Lab09.Models;

namespace Lab09.Controllers
{
    /// <summary>
    /// Serves the CRUD pages for products.
    /// </summary>
    public class ProductsController : Controller
    {
        private readonly ProductRepository _repository;

        public ProductsController(ProductRepository repository)
        {
            _repository = repository;
        }

        // READ: list every product.
        public async Task<IActionResult> Index()
        {
            var products = await _repository.GetAllAsync();
            return View(products);
        }

        // CREATE: show the empty form.
        [HttpGet]
        public IActionResult Create() => View();

        // CREATE: save the submitted product.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            await _repository.CreateAsync(product);

            TempData["Success"] = "Product created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // UPDATE: show the form for an existing product.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product is null ? NotFound() : View(product);
        }

        // UPDATE: save the submitted changes.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            if (await _repository.GetByIdAsync(id) is null)
            {
                return NotFound();
            }

            await _repository.UpdateAsync(product);

            TempData["Success"] = "Product updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE: show the confirmation page.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product is null ? NotFound() : View(product);
        }

        // DELETE: remove the record after confirmation.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _repository.GetByIdAsync(id) is null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(id);

            TempData["Success"] = "Product deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
