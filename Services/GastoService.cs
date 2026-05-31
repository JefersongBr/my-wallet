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
            gasto.Data = DateTime.Now;

            gasto.Valor = Math.Round(gasto.Valor, 2);

            await _context.Gastos.AddAsync(gasto);
            await _context.SaveChangesAsync();

            return gasto;
        }

        public async Task<Gasto?> AtualizarAsync(int id, Gasto gastoAtualizado)
        {
            var gasto = await _context.Gastos.FindAsync(id);

            if (gasto is null)
                return null;

            gasto.Valor = Math.Round(gastoAtualizado.Valor, 2);
            gasto.Descricao = gastoAtualizado.Descricao;
            gasto.Categoria = gastoAtualizado.Categoria;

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

        public async Task<object> ObterResumoAsync()
        {
            var total = await _context.Gastos.SumAsync(x => x.Valor);
            var quantidade = await _context.Gastos.CountAsync();

            var media = quantidade == 0 ? 0 : total / quantidade;

            return new
            {
                total = Math.Round(total, 2),
                quantidade,
                media = Math.Round(media, 2)
            };
        }

        public async Task<object> ObterResumoDoMesAsync()
        {
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var gastos = await _context.Gastos
                .Where(g => g.Data >= inicioMes)
                .ToListAsync();

            return gastos
                .GroupBy(g => g.Categoria ?? "Outros")
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Sum(x => x.Valor), 2)
                );
        }

        public async Task<object> ObterResumoPorCategoriaAsync()
        {
            var gastos = await _context.Gastos.ToListAsync();

            return gastos
                .GroupBy(g => g.Categoria ?? "Outros")
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Sum(x => x.Valor), 2)
                );
        }
    }
}