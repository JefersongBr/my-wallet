using ControleGasto.Data;
using ControleGasto.DTOs;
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
        private readonly InterpretadorService _interpretador;
        private readonly GastoService _gastoService;

        public GastosController(GastoService gastoService, InterpretadorService interpretador)
        {
            _gastoService = gastoService;
            _interpretador = interpretador;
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
            {
                return NotFound($"id = {id} não encontrado!");
            }
            return Ok(gasto);
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Gasto gasto)
        {
            var resultado = await _gastoService.CriarAsync(gasto);

            if(resultado is null)
            {
                return BadRequest("Dados inválidos");
            }

            return Ok(resultado);
            
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, Gasto gasto)
        {
            var atualizado = await _gastoService.AtualizarAsync(id, gasto);

            if (atualizado is null)
            {
                return NotFound($"id = {id} não encontrado!");
            }

            return Ok(atualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var removido = await _gastoService.DeletarAsync(id);

            if (!removido)
            {
                return NotFound($"id = {id} não encontrado!");
            }
            return NoContent();
        }
        // daqui pra baixo é rota de somar gasto

        [HttpGet("resumo")]
        public async Task<IActionResult> ObterResumo()
        {
            var resumo = await _gastoService.ObterResumoAsync();
            return Ok(resumo);
        }

        [HttpGet("resumo/mes")]
        public async Task<IActionResult> ResumoMes()
            => Ok(await _gastoService.ObterResumoDoMesAsync());

        [HttpGet("resumo/categorias")]
        public async Task<IActionResult> ObterResumoPorCategoria()
        {
            var resultado = await _gastoService.ObterResumoPorCategoriaAsync();
            return Ok(resultado);
        }

        // aqui é a rota inteligente(futura IA)

        [HttpPost("mensagem")]
        public async Task<IActionResult> Mensagem([FromBody] MensagemDto dto)
        {
            var interpretado = _interpretador.Interpretar(dto.Texto);

            var gasto = new Gasto
            {
                Valor = interpretado.Valor,
                Descricao = interpretado.Descricao,
                Categoria = interpretado.Categoria
            };

            await _gastoService.CriarAsync(gasto);

            return Ok(gasto);
        }

       
    }
    
}
