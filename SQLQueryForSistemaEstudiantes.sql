create database SistemaEstudiantes;
go

use SistemaEstudiantes;
go

create table Estudiantes (
	Id int primary key identity(1,1),
	Nombre nvarchar(50) not null,
	Apellido nvarchar(50) not null,
	Email nvarchar (100)
);
go

create table Materias (
	IdMateria int primary key identity(1,1),
	NombreMateria nvarchar(50) not null,
	Creditos int not null
);
go

create table Salones (
	IdSalon int primary key identity(1,1),
	NombreSalon nvarchar(50) not null,
	Capacidad int not null
);
go

create table Turnos (
	IdTurno int primary key identity(1,1),
	Descripcion nvarchar(50) not null
);
go

create table Inscripciones (
	IdInscripcion int primary key identity(1,1),
	Id int,
	IdMateria int,
	IdSalon int,
	IdTurno int,
	foreign key (Id) references Estudiantes(Id),
	foreign key (IdMateria) references Materias(IdMateria),
	foreign key (IdSalon) references Salones(IdSalon),
	foreign key (IdTurno) references Turnos(IdTurno)
);
go

insert into Estudiantes (Nombre, Apellido, Email) 
values ('María', 'Gómez', 'maria.gomez@colegio.edu'),
		('Juan', 'Pérez', 'juan.perez@colegio.edu');
go

insert into Materias (NombreMateria, Creditos) 
values ('Matemáticas', 5),
		('Historia', 4);
go

insert into Salones (NombreSalon, Capacidad) 
values ('Aula 101', 30),
		('Aula 102', 30);
go

insert into Turnos (Descripcion) 
values ('Matutino'),
		('Vespertino');
go

insert into Inscripciones (Id, IdMateria, IdSalon, IdTurno) 
values ( 1, 1, 1, 1),
		( 2, 2, 2, 2);
go

select * from Estudiantes;
select * from Materias;
select * from Salones;
select * from Turnos;
select * from Inscripciones;