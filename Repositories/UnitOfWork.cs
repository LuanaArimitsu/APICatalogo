using APICatalogo.Context;
using System.Threading.Tasks;

namespace APICatalogo.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private IProdutoRepository? _produtoRepo;
        private ICategoriaRepository? _categoriaRepo;
        public AppDbContext _context;

        public UnitOfWork(AppDbContext context, IProdutoRepository produtoRepo, ICategoriaRepository categoriaRepo)
        {
            _context = context;
        }

        //Obtém uma instância do repositório de produtos
        //Verifica se a instância já foi criada, se não, cria uma nova
        public IProdutoRepository ProdutoRepository 
        { 
            get 
            {
                //return _produtoRepo = _produtoRepo ?? new ProdutoRepository(_context);

                if (_produtoRepo == null)
                {
                    _produtoRepo = new ProdutoRepository(_context);
                }
                return _produtoRepo;
            }
        }

        //Obtém uma instância do repositório de categorias
        //Verifica se a instância já foi criada, se não, cria uma nova
        public ICategoriaRepository CategoriaRepository
        {
            get
            {
                //return _categoriaRepo = _categoriaRepo ?? new CategoriaRepository(_context);

                if (_categoriaRepo == null)
                {
                    _categoriaRepo = new CategoriaRepository(_context);
                }
                return _categoriaRepo;
            }
        }

        // essa abordagem acima é conhecida como: Lazy Loading significa que a instância do repositório só é criada quando é realmente necessária

        // O objetivo do método Commit é salvar todas as alterações feitas no contexto do banco de dados
        public async Task CommitAsync()
        {
           await _context.SaveChangesAsync(); //persiste as alterações no banco de dados
        }

        //Método Dispose para liberar recursos
        public void Dispose() 
        { 
            _context.Dispose();
        }
    }
}
