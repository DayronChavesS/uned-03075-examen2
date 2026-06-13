USE PizzaGrill_DB
/*
CREATE TABLE Producto
(
	ID int NOT NULL IDENTITY(1,1),
	Descripcion varchar(500) NOT NULL,
	Imagen varchar(500) NOT NULL

	CONSTRAINT PK_Producto 
		PRIMARY KEY (ID)
);

CREATE TABLE Venta
(
	ID int NOT NULL IDENTITY(1,1),
	PrecioVenta int NOT NULL,
	CostoDeProduccion int NOT NULL,
	Ganancia int NOT NULL

	CONSTRAINT PK_Venta
		PRIMARY KEY (ID)

	CONSTRAINT FK_ProductoXVenta
		FOREIGN KEY (ID) 
			REFERENCES Producto(ID)
);
*/
----------------------------------> TESTING <---------------------------------------------

--SELECT * FROM Producto

--SELECT * FROM Producto
--JOIN Venta on Producto.ID = Venta.ID

--DELETE Venta
--DELETE Producto

--DROP TABLE Producto
--DROP TABLE Venta

/*
---------------------------------->CLIENTES PROSPECTOS<----------------------------------

INSERT INTO Producto (Descripcion, Imagen)
VALUES ('AAAAAAAAAAAA', 'AAAAAAAAAAAA')

INSERT INTO Venta (PrecioVenta, CostoDeProduccion, Ganancia)
VALUES (100, 1, 10)

INSERT INTO Producto (Descripcion, Imagen)
VALUES ('BBBBBB', 'BBB')

INSERT INTO Venta (PrecioVenta, CostoDeProduccion, Ganancia)
VALUES (100, 1, 10)

INSERT INTO Producto (Descripcion, Imagen)
VALUES ('CCC', 'CCC')

INSERT INTO Venta (PrecioVenta, CostoDeProduccion, Ganancia)
VALUES (100, 1, 10)
*/