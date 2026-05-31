using ControleGasto.Data;
using ControleGasto.Models;
using ControleGasto.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControleGasto.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class GastosController : ControllerBase
    {
        private readonly GastoService _gastoService;

        public GastosController(GastoService gastoService)
        {
            _gastoService = gastoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Gasto>>> Get()
        {
            return await _gastoService.ListarTodos();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var gasto = await _gastoService.ObterPorIdAsync(id);

            if (gasto is null)
                return NotFound();

            return Ok(gasto);
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Gasto gasto)
        {
            var resultado = await _gastoService.CriarAsync(gasto);

            return Ok(resultado);
            
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, Gasto gasto)
        {
            var atualizado = await _gastoService.AtualizarAsync(id, gasto);

            if (atualizado is null)
                return NotFound();

            return Ok(atualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var removido = await _gastoService.DeletarAsync(id);

            if (!removido)
                return NotFound();

            return NoContent();
        }
    }
}
