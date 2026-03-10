using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ZapasExamen.Models;
using ZapasExamen.Repositories;

namespace ZapasExamen.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repo;

        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await this.repo.GetZapatillasAsync();
            return View(zapatillas);
        }

        public async Task<IActionResult> DetailsUnico(int? posicion, int idproducto)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numeroRegistros = await this.repo.GetNumeroZapatillasAsync(idproducto);
            int siguiente = posicion.Value + 1;

            if (siguiente > numeroRegistros)
            {
                siguiente = numeroRegistros;
            }

            int anterior = posicion.Value - 1;

            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["ULTIMO"] = numeroRegistros;

            Zapatilla zapatilla = await this.repo.FindZapatillaAsync(idproducto);
            ImagenZapatilla imagen = await this.repo.GetImageneZapatillaAsync(
                posicion.Value,
                idproducto
            );

            ZapatillaUniqueModel model = new ZapatillaUniqueModel
            {
                Zapatilla = zapatilla,
                Registros = numeroRegistros,
                Imagen = imagen,
            };

            return View(model);
        }

        public async Task<IActionResult> DetailsUnicoAjax(int? posicion, int idproducto)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numeroRegistros = await this.repo.GetNumeroZapatillasAsync(idproducto);
            int siguiente = posicion.Value + 1;

            if (siguiente > numeroRegistros)
            {
                siguiente = numeroRegistros;
            }

            int anterior = posicion.Value - 1;

            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["ULTIMO"] = numeroRegistros;

            Zapatilla zapatilla = await this.repo.FindZapatillaAsync(idproducto);
            ImagenZapatilla imagen = await this.repo.GetImageneZapatillaAsync(
                posicion.Value,
                idproducto
            );

            ZapatillaUniqueModel model = new ZapatillaUniqueModel
            {
                Zapatilla = zapatilla,
                Registros = numeroRegistros,
                Imagen = imagen,
            };

            return View(model);
        }
    }
}
