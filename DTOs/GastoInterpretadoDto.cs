namespace ControleGasto.DTOs
{
    public class GastoInterpretadoDto
    {
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = "";
        public string Categoria { get; set; } = "";
    }
}
