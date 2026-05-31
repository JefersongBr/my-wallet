namespace ControleGasto.Models
{
    public class Gasto
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = "";
        public string Categoria { get; set; } = "";
        public DateTime Data { get; set; } = DateTime.Now;
    }
}
