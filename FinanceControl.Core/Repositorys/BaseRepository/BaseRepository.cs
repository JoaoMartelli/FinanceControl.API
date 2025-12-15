using FinanceControl.Core.Repositorys.Context;

namespace FinanceControl.Core.Repositorys.BaseRepository
{
    public abstract class BaseRepositorio
    {
        protected readonly FinanceControlContext _contexto;

        protected BaseRepositorio(FinanceControlContext contexto)
        {
            _contexto = contexto;
        }
    }
}
