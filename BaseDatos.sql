USE [Lab1_G2]
GO
/****** Object:  Table [dbo].[Categoria]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categoria](
	[CategoriaId] [int] IDENTITY(1,1) NOT NULL,
	[NombreCategoria] [nvarchar](150) NOT NULL,
	[Activo] [bit] NOT NULL,
	[CreadoEn] [datetime2](3) NOT NULL,
	[CreadoPor] [nvarchar](50) NULL,
	[ActualizadoEn] [datetime2](3) NULL,
	[ActualizadoPor] [nvarchar](50) NULL,
	[RowVer] [timestamp] NOT NULL,
 CONSTRAINT [PK_Categoria] PRIMARY KEY CLUSTERED 
(
	[CategoriaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Categoria_Nombre] UNIQUE NONCLUSTERED 
(
	[NombreCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Clientes]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Clientes](
	[ClienteId] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](254) NULL,
	[Telefono] [nvarchar](25) NULL,
	[FechaRegistro] [datetime2](3) NOT NULL,
	[Activo] [bit] NOT NULL,
	[CreadoEn] [datetime2](3) NOT NULL,
	[CreadoPor] [nvarchar](50) NULL,
	[ActualizadoEn] [datetime2](3) NULL,
	[ActualizadoPor] [nvarchar](50) NULL,
	[RowVer] [timestamp] NOT NULL,
	[TipoCedula] [int] NOT NULL,
 CONSTRAINT [PK_Clientes] PRIMARY KEY CLUSTERED 
(
	[ClienteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Clientes_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DetallesPedido]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetallesPedido](
	[DetalleId] [int] IDENTITY(1,1) NOT NULL,
	[PedidoId] [int] NOT NULL,
	[ProductoId] [nvarchar](50) NOT NULL,
	[Cantidad] [int] NOT NULL,
	[PrecioUnitario] [decimal](19, 4) NOT NULL,
	[Descuento] [decimal](19, 4) NOT NULL,
 CONSTRAINT [PK_DetallesPedido] PRIMARY KEY CLUSTERED 
(
	[DetalleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Pedidos]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Pedidos](
	[PedidoId] [int] IDENTITY(1,1) NOT NULL,
	[ClienteId] [int] NOT NULL,
	[FechaPedido] [datetime2](3) NOT NULL,
	[Moneda] [char](3) NOT NULL,
	[Total] [decimal](18, 2) NULL,
	[CreadoEn] [datetime2](3) NOT NULL,
	[CreadoPor] [nvarchar](50) NULL,
	[ActualizadoEn] [datetime2](3) NULL,
	[ActualizadoPor] [nvarchar](50) NULL,
	[RowVer] [timestamp] NOT NULL,
 CONSTRAINT [PK_Pedidos] PRIMARY KEY CLUSTERED 
(
	[PedidoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Productos]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Productos](
	[ProductoId] [nvarchar](50) NOT NULL,
	[Nombre] [nvarchar](150) NOT NULL,
	[Precio] [decimal](19, 4) NOT NULL,
	[Stock] [int] NOT NULL,
	[CategoriaId] [int] NOT NULL,
	[Activo] [bit] NOT NULL,
	[CreadoEn] [datetime2](3) NOT NULL,
	[CreadoPor] [nvarchar](50) NULL,
	[ActualizadoEn] [datetime2](3) NULL,
	[ActualizadoPor] [nvarchar](50) NULL,
	[RowVer] [timestamp] NOT NULL,
 CONSTRAINT [PK_Productos] PRIMARY KEY CLUSTERED 
(
	[ProductoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SEG_Pantallas]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SEG_Pantallas](
	[CodigoPantalla] [int] IDENTITY(1,1) NOT NULL,
	[NombrePantalla] [nvarchar](200) NOT NULL,
	[Posicion] [int] NOT NULL,
 CONSTRAINT [PK_SEG_Pantallas] PRIMARY KEY CLUSTERED 
(
	[CodigoPantalla] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_SEG_Pantallas_Nombre] UNIQUE NONCLUSTERED 
(
	[NombrePantalla] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SEG_Perfil]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SEG_Perfil](
	[CodigoPerfil] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [nvarchar](150) NOT NULL,
 CONSTRAINT [PK_SEG_Perfil] PRIMARY KEY CLUSTERED 
(
	[CodigoPerfil] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_SEG_Perfil_Descripcion] UNIQUE NONCLUSTERED 
(
	[Descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SEG_PerfilXPantalla]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SEG_PerfilXPantalla](
	[PerfilXPantallaId] [int] IDENTITY(1,1) NOT NULL,
	[CodigoPerfil] [int] NOT NULL,
	[CodigoPantalla] [int] NOT NULL,
 CONSTRAINT [PK_SEG_PerfilXPantalla] PRIMARY KEY CLUSTERED 
(
	[PerfilXPantallaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_SEG_PerfilPantalla] UNIQUE NONCLUSTERED 
(
	[CodigoPerfil] ASC,
	[CodigoPantalla] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SEG_Usuario]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SEG_Usuario](
	[Usuario] [nvarchar](50) NOT NULL,
	[CedulaUsuario] [nvarchar](25) NOT NULL,
	[TipoCedulaId] [int] NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[Apellidos] [nvarchar](150) NOT NULL,
	[Direccion] [nvarchar](250) NULL,
	[CodigoPerfil] [int] NOT NULL,
	[Email] [nvarchar](254) NULL,
	[Telefono] [nvarchar](25) NULL,
	[ClaveHash] [varbinary](256) NOT NULL,
	[ClaveSalt] [varbinary](128) NOT NULL,
	[Estado] [tinyint] NOT NULL,
	[FechaActualizacion] [datetime2](3) NOT NULL,
	[RowVer] [timestamp] NOT NULL,
 CONSTRAINT [PK_SEG_Usuario] PRIMARY KEY CLUSTERED 
(
	[Usuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_SEG_Usuario_Cedula] UNIQUE NONCLUSTERED 
(
	[CedulaUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_SEG_Usuario_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TipoCedula]    Script Date: 13/2/2026 17:29:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TipoCedula](
	[TipoCedula] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_TipoCedula] PRIMARY KEY CLUSTERED 
(
	[TipoCedula] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_TipoCedula_Descripcion] UNIQUE NONCLUSTERED 
(
	[Descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Categoria] ADD  CONSTRAINT [DF_Categoria_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Categoria] ADD  CONSTRAINT [DF_Categoria_CreadoEn]  DEFAULT (sysutcdatetime()) FOR [CreadoEn]
GO
ALTER TABLE [dbo].[Clientes] ADD  CONSTRAINT [DF_Clientes_FechaRegistro]  DEFAULT (sysutcdatetime()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[Clientes] ADD  CONSTRAINT [DF_Clientes_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Clientes] ADD  CONSTRAINT [DF_Clientes_CreadoEn]  DEFAULT (sysutcdatetime()) FOR [CreadoEn]
GO
ALTER TABLE [dbo].[DetallesPedido] ADD  CONSTRAINT [DF_Detalles_Descuento]  DEFAULT ((0)) FOR [Descuento]
GO
ALTER TABLE [dbo].[Pedidos] ADD  CONSTRAINT [DF_Pedidos_Fecha]  DEFAULT (sysutcdatetime()) FOR [FechaPedido]
GO
ALTER TABLE [dbo].[Pedidos] ADD  CONSTRAINT [DF_Pedidos_Moneda]  DEFAULT ('CRC') FOR [Moneda]
GO
ALTER TABLE [dbo].[Pedidos] ADD  CONSTRAINT [DF_Pedidos_CreadoEn]  DEFAULT (sysutcdatetime()) FOR [CreadoEn]
GO
ALTER TABLE [dbo].[Productos] ADD  CONSTRAINT [DF_Productos_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Productos] ADD  CONSTRAINT [DF_Productos_CreadoEn]  DEFAULT (sysutcdatetime()) FOR [CreadoEn]
GO
ALTER TABLE [dbo].[SEG_Usuario] ADD  CONSTRAINT [DF_SEG_Usuario_Estado]  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[SEG_Usuario] ADD  CONSTRAINT [DF_SEG_Usuario_FechaAct]  DEFAULT (sysutcdatetime()) FOR [FechaActualizacion]
GO
ALTER TABLE [dbo].[Clientes]  WITH CHECK ADD  CONSTRAINT [FK_Clientes_TipoCedula] FOREIGN KEY([TipoCedula])
REFERENCES [dbo].[TipoCedula] ([TipoCedula])
GO
ALTER TABLE [dbo].[Clientes] CHECK CONSTRAINT [FK_Clientes_TipoCedula]
GO
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD  CONSTRAINT [FK_DetallesPedido_Pedido] FOREIGN KEY([PedidoId])
REFERENCES [dbo].[Pedidos] ([PedidoId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[DetallesPedido] CHECK CONSTRAINT [FK_DetallesPedido_Pedido]
GO
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD  CONSTRAINT [FK_DetallesPedido_Producto] FOREIGN KEY([ProductoId])
REFERENCES [dbo].[Productos] ([ProductoId])
GO
ALTER TABLE [dbo].[DetallesPedido] CHECK CONSTRAINT [FK_DetallesPedido_Producto]
GO
ALTER TABLE [dbo].[Pedidos]  WITH CHECK ADD  CONSTRAINT [FK_Pedidos_Clientes] FOREIGN KEY([ClienteId])
REFERENCES [dbo].[Clientes] ([ClienteId])
GO
ALTER TABLE [dbo].[Pedidos] CHECK CONSTRAINT [FK_Pedidos_Clientes]
GO
ALTER TABLE [dbo].[Productos]  WITH CHECK ADD  CONSTRAINT [FK_Productos_Categoria] FOREIGN KEY([CategoriaId])
REFERENCES [dbo].[Categoria] ([CategoriaId])
GO
ALTER TABLE [dbo].[Productos] CHECK CONSTRAINT [FK_Productos_Categoria]
GO
ALTER TABLE [dbo].[SEG_PerfilXPantalla]  WITH CHECK ADD  CONSTRAINT [FK_SEG_PXP_Pantalla] FOREIGN KEY([CodigoPantalla])
REFERENCES [dbo].[SEG_Pantallas] ([CodigoPantalla])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[SEG_PerfilXPantalla] CHECK CONSTRAINT [FK_SEG_PXP_Pantalla]
GO
ALTER TABLE [dbo].[SEG_PerfilXPantalla]  WITH CHECK ADD  CONSTRAINT [FK_SEG_PXP_Perfil] FOREIGN KEY([CodigoPerfil])
REFERENCES [dbo].[SEG_Perfil] ([CodigoPerfil])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[SEG_PerfilXPantalla] CHECK CONSTRAINT [FK_SEG_PXP_Perfil]
GO
ALTER TABLE [dbo].[SEG_Usuario]  WITH CHECK ADD  CONSTRAINT [FK_SEG_Usuario_Perfil] FOREIGN KEY([CodigoPerfil])
REFERENCES [dbo].[SEG_Perfil] ([CodigoPerfil])
GO
ALTER TABLE [dbo].[SEG_Usuario] CHECK CONSTRAINT [FK_SEG_Usuario_Perfil]
GO
ALTER TABLE [dbo].[SEG_Usuario]  WITH CHECK ADD  CONSTRAINT [FK_SEG_Usuario_TipoCedula] FOREIGN KEY([TipoCedulaId])
REFERENCES [dbo].[TipoCedula] ([TipoCedula])
GO
ALTER TABLE [dbo].[SEG_Usuario] CHECK CONSTRAINT [FK_SEG_Usuario_TipoCedula]
GO
ALTER TABLE [dbo].[Clientes]  WITH CHECK ADD  CONSTRAINT [CK_Clientes_EmailFormato] CHECK  (([Email] IS NULL OR [Email] like '%_@__%.__%'))
GO
ALTER TABLE [dbo].[Clientes] CHECK CONSTRAINT [CK_Clientes_EmailFormato]
GO
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD  CONSTRAINT [CK_Detalles_Cantidad] CHECK  (([Cantidad]>(0)))
GO
ALTER TABLE [dbo].[DetallesPedido] CHECK CONSTRAINT [CK_Detalles_Cantidad]
GO
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD  CONSTRAINT [CK_Detalles_Descuento] CHECK  (([Descuento]>=(0)))
GO
ALTER TABLE [dbo].[DetallesPedido] CHECK CONSTRAINT [CK_Detalles_Descuento]
GO
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD  CONSTRAINT [CK_Detalles_Precio] CHECK  (([PrecioUnitario]>=(0)))
GO
ALTER TABLE [dbo].[DetallesPedido] CHECK CONSTRAINT [CK_Detalles_Precio]
GO
ALTER TABLE [dbo].[Productos]  WITH CHECK ADD  CONSTRAINT [CK_Productos_Precio] CHECK  (([Precio]>=(0)))
GO
ALTER TABLE [dbo].[Productos] CHECK CONSTRAINT [CK_Productos_Precio]
GO
ALTER TABLE [dbo].[Productos]  WITH CHECK ADD  CONSTRAINT [CK_Productos_Stock] CHECK  (([Stock]>=(0)))
GO
ALTER TABLE [dbo].[Productos] CHECK CONSTRAINT [CK_Productos_Stock]
GO
ALTER TABLE [dbo].[SEG_Pantallas]  WITH CHECK ADD  CONSTRAINT [CK_SEG_Pantallas_Pos] CHECK  (([Posicion]>=(0)))
GO
ALTER TABLE [dbo].[SEG_Pantallas] CHECK CONSTRAINT [CK_SEG_Pantallas_Pos]
GO

