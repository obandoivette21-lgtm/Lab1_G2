using System;

namespace Lab1_G2.Dominio.EntidadesTipadas
{
    public class TPedido
    {
        public int PedidoId { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaPedido { get; set; }
        public string? Moneda { get; set; }
        public decimal? Total { get; set; }
        public DateTime CreadoEn { get; set; }
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        public string? ActualizadoPor { get; set; }
        public byte[]? RowVer { get; set; }

    }
}