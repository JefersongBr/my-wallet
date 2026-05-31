using System.Text.RegularExpressions;
using ControleGasto.DTOs;

namespace ControleGasto.Services
{
    public class InterpretadorService
    {
        public GastoInterpretadoDto Interpretar(string texto)
        {
            texto = texto.ToLower();

            var resultado = new GastoInterpretadoDto();

            var match = Regex.Match(texto, @"\d+");

            if (match.Success)
            {
                resultado.Valor = decimal.Parse(match.Value);
            }

            resultado.Descricao = texto
                .Replace("gastei", "")
                .Replace("paguei", "")
                .Replace("comprei", "")
                .Replace("reais", "")
                .Replace("real", "")
                .Replace(match.Value, "")
                .Trim();

            resultado.Categoria = IdentificarCategoria(texto);

            return resultado;
        }


        private string IdentificarCategoria(string texto)
        {
            if (texto.Contains("almoço") ||
                texto.Contains("janta") ||
                texto.Contains("pizza") ||
                texto.Contains("lanche") ||
                texto.Contains("mercado"))
                return "Alimentação";

            if (texto.Contains("uber") ||
                texto.Contains("gasolina") ||
                texto.Contains("combustível") ||
                texto.Contains("ônibus"))
                return "Transporte";

            if (texto.Contains("cinema") ||
                texto.Contains("jogo") ||
                texto.Contains("filme"))
                return "Lazer";

            if (texto.Contains("conta") ||
                texto.Contains("luz") ||
                texto.Contains("água") ||
                texto.Contains("internet"))
                return "Contas";

            return "Outros";
        }
    }
}
