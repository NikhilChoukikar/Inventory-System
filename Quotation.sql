Create table Item(ItemId int primary key identity(1,1),ItemCode varchar(20), ItemName varchar(20),Quantity int, Rate money);

Insert into Item values ('MDK01','Modular Kitchen',10,1000);
Insert into Item values ('SOFA02','SOFA',10,250000);
Select * from Item;
Drop table Item;


Create Table Issue(IssueId int primary key identity(1,1),ItemId int,ItemCode varchar(20), ItemName varchar(20), Quantity int, Rate int, DiscountPercentage decimal, IsInstallationapplied bit,InstallationChargePercentage decimal, IsDesignApplied bit, DesignChargePercentage decimal,
foreign key (ItemId) references Item(ItemId));
Insert into Issue values(1,'MDK01','Modular Kitchen',5,1500,10,1,5,1,5);
Delete from Issue where IssueId = 6;
Select * from Issue


Drop table Issue

Create table Quotation(QuotationId int primary key identity(1,1),ItemId int,ItemCode varchar(20), ItemName varchar(20),Quantity int, 
Rate decimal, Amount decimal,DiscountedAmount int,TaxRate int, Tax int,TotalProduct int,InstallationServiceCharges decimal,AmountInstallation decimal,
TaxRateInstallation decimal,TaxInstallation int,TotalInstallation decimal,
DesignServiceCharges decimal,AmountDesign decimal,TaxRateDesign decimal,TaxDesign int,TotalDesign decimal,Total decimal,
foreign key (QuotationId) references Issue(IssueId));

insert into Quotation values( 1,'MDK01','Modular Kitchen',5,1500,7500,10,750,6750,10,750,5,38,712,10,750,5,38,712,8174);
Select * from Quotation

Drop table Quotation


Alter Table Quotation
Add Column DiscountedAmount int;

Alter Table Quotation
Add Column Rate decimal int;
