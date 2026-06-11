using AutoMapper;
using Lab1_G2.Dominio.Entidades;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.DTO
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Cliente, TCliente>().ReverseMap();
            CreateMap<Pedido, TPedido>().ReverseMap();
            CreateMap<SegUsuario, TUsuario>().ReverseMap();
            CreateMap<Categorium, TCategoria>().ReverseMap();
            CreateMap<Producto, TProducto>().ReverseMap();
            CreateMap<DetallesPedido, TDetallesPedido>().ReverseMap();
            CreateMap<SegPantalla, TSegPantalla>().ReverseMap();
            CreateMap<SegPerfil, TSegPerfil>().ReverseMap();
            CreateMap<SegPerfilXpantalla, TSegPerfilXpantalla>().ReverseMap();
            CreateMap<TipoCedula, TTipoCedula>().ReverseMap();
        }
    }
}
