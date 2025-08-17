-- Create database schema
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Weight DECIMAL(18,2) NOT NULL,
    Height DECIMAL(18,2) NOT NULL,
    Width DECIMAL(18,2) NOT NULL,
    Length DECIMAL(18,2) NOT NULL
);

CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Status NVARCHAR(50) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    UpdatedDate DATETIME2 NOT NULL,
    ProductId INT NOT NULL,
    CONSTRAINT FK_Orders_Products FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- Create indexes for better performance
CREATE INDEX IX_Orders_Status ON Orders(Status);
CREATE INDEX IX_Orders_ProductId ON Orders(ProductId);
CREATE INDEX IX_Orders_CreatedDate ON Orders(CreatedDate);

GO

-- Stored procedure for filtered orders retrieval
CREATE PROCEDURE GetFilteredOrders
    @Month INT = NULL,
    @Year INT = NULL,
    @Status NVARCHAR(50) = NULL,
    @ProductId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT o.Id, o.Status, o.CreatedDate, o.UpdatedDate, o.ProductId,
           p.Id, p.Name, p.Description, p.Weight, p.Height, p.Width, p.Length
    FROM Orders o
    INNER JOIN Products p ON o.ProductId = p.Id
    WHERE 
        (@Month IS NULL OR MONTH(o.CreatedDate) = @Month)
        AND (@Year IS NULL OR YEAR(o.CreatedDate) = @Year)
        AND (@Status IS NULL OR o.Status = @Status)
        AND (@ProductId IS NULL OR o.ProductId = @ProductId)
    ORDER BY o.CreatedDate DESC;
END

GO

-- Stored procedure for bulk delete orders
CREATE PROCEDURE BulkDeleteOrders
    @Month INT = NULL,
    @Year INT = NULL,
    @Status NVARCHAR(50) = NULL,
    @ProductId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Orders
    WHERE 
        (@Month IS NULL OR MONTH(CreatedDate) = @Month)
        AND (@Year IS NULL OR YEAR(CreatedDate) = @Year)
        AND (@Status IS NULL OR Status = @Status)
        AND (@ProductId IS NULL OR ProductId = @ProductId);
        
    SELECT @@ROWCOUNT AS DeletedRows;
END

GO

-- Insert sample data
INSERT INTO Products (Name, Description, Weight, Height, Width, Length) VALUES
('Laptop Computer', 'High-performance laptop for business use', 2.5, 2.0, 30.0, 40.0),
('Smartphone', 'Latest model smartphone with advanced features', 0.2, 0.8, 7.0, 15.0),
('Tablet', 'Portable tablet for entertainment and productivity', 0.5, 0.6, 20.0, 25.0),
('Monitor', '27-inch 4K display monitor', 8.0, 40.0, 60.0, 10.0),
('Keyboard', 'Mechanical gaming keyboard with RGB lighting', 1.2, 3.0, 45.0, 15.0);

INSERT INTO Orders (Status, CreatedDate, UpdatedDate, ProductId) VALUES
('NotStarted', '2025-01-15', '2025-01-15', 1),
('Loading', '2025-02-20', '2025-02-21', 2),
('InProgress', '2025-03-10', '2025-03-12', 3),
('Arrived', '2025-04-05', '2025-04-06', 1),
('Unloading', '2025-05-18', '2025-05-19', 4),
('Done', '2025-06-25', '2025-06-26', 5),
('Cancelled', '2025-07-30', '2025-07-30', 2),
('NotStarted', '2025-08-10', '2025-08-10', 3),
('Loading', '2025-08-15', '2025-08-16', 4),
('InProgress', '2025-08-17', '2025-08-17', 1);
