namespace CrudClientesPedidosApi.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public int ClienteId { get; set; }
    }
}