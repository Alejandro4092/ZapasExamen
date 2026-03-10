using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ZapasExamen.Data;
using ZapasExamen.Models;

namespace ZapasExamen.Repositories
{
    public class RepositoryZapatillas
    {
        private ZapatillasContext context;

        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<Zapatilla> FindZapatillaAsync(int idzapatilla)
        {
            return await this.context.Zapatillas.FindAsync(idzapatilla);
        }

        public async Task<int> GetNumeroZapatillasAsync(int idproducto)
        {
            return await this
                .context.ImagenZapatilla.Where(i => i.IdProducto == idproducto)
                .CountAsync();
        }

        public async Task<ImagenZapatilla> GetImageneZapatillaAsync(int posicion, int idproducto)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @idproducto, @posicion";
            SqlParameter pamIdProducto = new SqlParameter("@idproducto", idproducto);
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);

            var consulta = await this
                .context.ImagenZapatilla.FromSqlRaw(sql, pamIdProducto, pamPosicion)
                .ToListAsync();

            ImagenZapatilla imagen = consulta.FirstOrDefault();

            return imagen;
        }

        public async Task<int> GetRegistrosZapatillasAsync(int idproducto)
        {
            return await this
                .context.Zapatillas.Where(z => z.IdProducto == idproducto)
                .CountAsync();
        }
    }
}
