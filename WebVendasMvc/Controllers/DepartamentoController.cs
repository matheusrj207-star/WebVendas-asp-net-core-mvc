using Microsoft.AspNetCore.Mvc;
using WebVendasMvc.Models;

namespace WebVendasMvc.Controllers
{
    public class DepartamentoController : Controller
    {
        public IActionResult Index()
        {
            List<Departemento> list = new List<Departemento>();
            list.Add(new Departemento { Id = 1, Nome = "Eletrônicos" });
            list.Add(new Departemento { Id = 2, Nome = "Roupas" });
            list.Add(new Departemento { Id = 3, Nome = "Livros" });

            return View(list);
        }
    }
}
