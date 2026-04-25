using Microsoft.AspNetCore.Mvc;
using POC.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AspNetCoreGeneratedDocument;

namespace POC.Controllers
{
    public class VeiculosController : Controller
    {

        private readonly AppDbContext context;

        public VeiculosController(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<ActionResult> Index()
        {
            var dados = await context.veiculos.ToListAsync();

            return View(dados);
        }


        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Veiculo veiculo)
        {
            if (ModelState.IsValid)
            {
                context.veiculos.Add(veiculo);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(veiculo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var dados = await context.veiculos.FindAsync(id);

            if (dados == null)
                return NotFound();

            return View(dados);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Veiculo veiculo)
        {
            if (id != veiculo.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                context.veiculos.Update(veiculo);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(veiculo);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            
            var dados =  await context.veiculos.FindAsync(id);

            if (dados == null)
                return NotFound();

            return View(dados);
        
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            
            var dados = await context.veiculos.FindAsync(id);
            
            if (dados == null)
                return NotFound();
            
            return View(dados);
        }

        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
                return NotFound();

            var dados = await context.veiculos.FindAsync(id);

            context.veiculos.Remove(dados); 
            await context.SaveChangesAsync();

            if (dados == null)
                return NotFound();

            return RedirectToAction("Index");
        }
    }
}

