using ControleGasto.Data;
using ControleGasto.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGasto.Services
{
    public class GastoService
    {
        private readonly AppDbContext _context;

        public GastoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Gasto>> ListarTodos()
        {
            return await _context.Gastos.ToListAsync();
        }

        public async Task<Gasto?> ObterPorIdAsync(int id)
        {
            return await _context.Gastos.FindAsync(id);
        }

        public async Task<Gasto> CriarAsync(Gasto gasto)
        {
            await _context.Gastos.AddAsync(gasto);
            await _context.SaveChangesAsync();

            return gasto;
        }

        public async Task<Gasto?> AtualizarAsync(int id, Gasto gastoAtualizado)
        {
            var gasto = await _context.Gastos.FindAsync(id);

            if (gasto is null)
                return null;

            gasto.Valor = gastoAtualizado.Valor;
            gasto.Descricao = gastoAtualizado.Descricao;

            await _context.SaveChangesAsync();

            return gasto;
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var gasto = await _context.Gastos.FindAsync(id);

            if (gasto is null)
                return false;

            _context.Gastos.Remove(gasto);

            await _context.SaveChangesAsync();

            return true;
        }
        // daqui pra baixo é metodo de somar gasto

        public async Task<object> ObterResumoAsync()
        {
            var total = await _context.Gastos.SumAsync(x => x.Valor);
            var quantidade = await _context.Gastos.CountAsync();

            var media = quantidade == 0 ? 0 : total / quantidade;

            return new
            {
                total,
                quantidade,
                media
            };
        }

    }
}
