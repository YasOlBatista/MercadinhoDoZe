using MercadinhoDoZe.Data;
using MercadinhoDoZe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MercadinhoDoZe.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly AppDbContext _context;
        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Produtos = _context.Produtos.ToList();
            return View(Produtos);
        }

        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores, "Id", "Nome");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(produto);
        }
        public IActionResult Edit(int id)
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores, "Id", "Nome");
            var produto = _context.Produtos.Find(id);
            return View(produto);
        }

        [HttpPost]

        public IActionResult Edit(Produto produto)
        {
            _context.Produtos.Update(produto);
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
            var produto = _context.Produtos.Find(Id);
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

