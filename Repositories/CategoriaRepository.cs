using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using X.PagedList;
using X.PagedList.EF;
using X.PagedList.Extensions;

namespace APICatalogo.Repositories
{
    public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
    {

        public CategoriaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IPagedList<Categoria>> GetCategoriasAsync(CategoriasParameters categoriasParameters)
        {
            var query = GetAllQueryableAsync().OrderBy(p => p.CategoriaId);

            return await query.ToPagedListAsync(
                categoriasParameters.PageNumber,
                categoriasParameters.PageSize
            );
        }

        public async Task<IPagedList<Categoria>> GetCategoriasFiltroNomeAsync(CategoriasFiltroNome categoriasFiltroNome)
        {
            var query = GetAllQueryableAsync();

            if (!string.IsNullOrEmpty(categoriasFiltroNome.Nome))
            {
                query = query.Where(c => c.Nome!.Contains(categoriasFiltroNome.Nome));
            }

            //var categoriasPaginadas = Pagination.PagedList<Categoria>.ToPagedList(
            //    categorias.AsQueryable(),
            //    categoriasFiltroNome.PageNumber,
            //    categoriasFiltroNome.PageSize
            //);

            var categoriasFiltradas = await query.AsQueryable().ToPagedListAsync(
                categoriasFiltroNome.PageNumber,
                categoriasFiltroNome.PageSize
            );

            return categoriasFiltradas;
        }
    }
}
