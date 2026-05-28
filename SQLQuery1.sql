/*create database ShoeShop;*/

Use ShoeShop;

/*Create Table Roles
(
	Id int PRIMARY KEY IDENTITY(1,1),
	RoleName nvarchar(50)
);

Create Table Users
(
	Id int PRIMARY KEY IDENTITY(1,1),
	FullName nvarchar(100),
	username nvarchar(50),
	password nvarchar(50),
	RoleId int,
	FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);

Create Table PickUpAddresses
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Address nvarchar(100)
);

Create Table ProductType
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Type nvarchar(50)
);

Create Table Suppliers
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Name nvarchar(50)
);

Create Table Manufactures
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Name nvarchar(50)
);

Create Table Categories
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Name nvarchar(50)
);

Create Table Products
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Articul nvarchar(50),
	ProductTypeId int,
	Price decimal(10,2),
	SupplierId int,
	ManufacturId int,
	CategoryId int,
	Discount int,
	ProductCount int,
	Measurement nvarchar(10),
	Description nvarchar(100),
	Photo nvarchar(50),
	FOREIGN KEY (ProductTypeId) REFERENCES ProductType(Id),
	FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id),
	FOREIGN KEY (ManufacturId) REFERENCES Manufactures(Id),
	FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
);

Create Table Statuses
(
	Id int PRIMARY KEY IDENTITY(1,1),
	Status nvarchar(50)
);

Create table ProductsInOrders
(
	Id int PRIMARY KEY IDENTITY(1,1),
	FirstArticulId int,
	FirstQuantity int,
	SecondArticulId int,
	SecondQuantity int,
	FOREIGN KEY (FirstArticulId) REFERENCES Products(Id),
	FOREIGN KEY (SecondArticulId) REFERENCES Products(Id)
);

Create Table Orders
(
	Id int PRIMARY KEY IDENTITY(1,1),
	ProductsInOrderId int,
	DateOrder date,
	DeliveryOrder date,
	PickUpAddressId int,
	UserId int,
	BuyerCode int,
	OrderStatusId int
	FOREIGN KEY (ProductsInOrderId) REFERENCES ProductsInOrders(Id),
	FOREIGN KEY (PickUpAddressId) REFERENCES PickUpAddresses(Id),
	FOREIGN KEY (UserId) REFERENCES Users(Id),
	FOREIGN KEY (OrderStatusId) REFERENCES Statuses(Id)
);
*/