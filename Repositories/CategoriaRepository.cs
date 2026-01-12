using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using X.PagedList;
using X.PagedList.EF;

namespace APICatalogo.Repositories
{
    public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
    {

        public CategoriaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IPagedList<Categoria>> GetCategoriasAsync(CategoriasParameters categoriasParameters)
        {
            var categorias = await GetAll();

            var categoriasOrdenadas = categorias.OrderBy(p => p.CategoriaId).AsQueryable();

            var resultado = await categoriasOrdenadas.ToPagedListAsync(
                categoriasParameters.PageNumber, 
                categoriasParameters.PageSize
            );
            return resultado;
        }

        public async Task <IPagedList<Categoria>> GetCategoriasFiltroNomeAsync(CategoriasFiltroNome categoriasFiltroNome)
        {
            var categorias = await GetAll();

            if (!string.IsNullOrEmpty(categoriasFiltroNome.Nome))
            {
                categorias = categorias.Where(c => c.Nome!.Contains(categoriasFiltroNome.Nome));
            }

            var categoriasPaginadas = await categorias.AsQueryable().ToPagedListAsync(
                categoriasFiltroNome.PageNumber,
                categoriasFiltroNome.PageSize
            );
            return categoriasPaginadas;
        }
    }
}
