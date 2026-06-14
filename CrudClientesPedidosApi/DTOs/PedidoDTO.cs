namespace CrudClientesPedidosApi.DTOs
{
    public class PedidoDTO
    {
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public int ClienteId { get; set; }
    }
}