using MercadinhoDoZe.Data;
using MercadinhoDoZe.Models;
using Microsoft.AspNetCore.Mvc;

namespace MercadinhoDoZe.Controllers
{
    public class FornecedoresController : Controller
    {
        private readonly AppDbContext _context;
        public FornecedoresController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Fornecedores = _context.Fornecedores.ToList();
            return View(Fornecedores);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Add(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fornecedor);
        }
        public IActionResult Edit(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            return View(fornecedor);
        }

        [HttpPost]

        public IActionResult Edit(Fornecedor fornecedor)
        {
            _context.Fornecedores.Update(fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Delete(int Id)
        {
            var fornecedor = _context.Fornecedores.Find(Id);
            _context.Fornecedores.Remove(fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
