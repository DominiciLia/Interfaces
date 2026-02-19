Create Database GaleriaFactura

create Table ObrasF
(
Id_Obra int primary key,
TituloObra nvarchar(100),
NombreArtista nvarchar(100),
ApellidoArtista nvarchar(100),
)
Insert into ObrasF (Id_Obra,TituloObra,NombreArtista,ApellidoArtista)
values (1,'La Mujer','Juan', 'Perez')

select * from ObrasF

Create Table Ventas(
NumeroDeFactura int primary Key,
Precio decimal,
Impuesto decimal,
PagoTotal decimal,
FirmaDelVendedor  nvarchar(50),
Fecha date
)


create table propietario(
Id_Propietario int primary key,
NombrePropietario nvarchar(100),
ApellidoPropietario nvarchar(100),
CallePropietario nvarchar(100),
CiudadPropietario nvarchar(100),
EstadoPropietario nvarchar(50),
C_P_Propietario nvarchar(50),
TeléfonoPropietario nvarchar(20),
CódigoDeÁrea_Propietario nvarchar(10),
NúmeroPropietario nvarchar(20),
R_F_C_DelPropietario nvarchar(50)
)

Insert into pr

create table Comprador(
Id_Comprador int primary key,
NombreComprador nvarchar(100),
ApellidoComprador nvarchar(100),
CalleComprador nvarchar(100),
CiudadComprador  nvarchar(100),
EstadoComprador  nvarchar(50),
C_P_Comprador  nvarchar(50),
TeléfonoComprador  nvarchar(20),
CódigoDeÁrea_Comprador  nvarchar(10),
NúmeroComprador  nvarchar(20)
)

select * from Comprador