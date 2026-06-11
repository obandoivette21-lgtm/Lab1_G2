using System;

namespace Lab1_G2.Dominio.EntidadesTipadas
{
    public class TUsuario
    {
        public string? Usuario { get; set; }
        public string? CedulaUsuario { get; set; }
        public int TipoCedulaId { get; set; }
        public string? Nombre { get; set; }
        public string? Apellidos { get; set; }
        public string? Direccion { get; set; }
        public int CodigoPerfil { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public byte[]? ClaveHash { get; set; }
        public byte[]? ClaveSalt { get; set; }
        public byte Estado { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public byte[]? RowVer { get; set; }

    }
}