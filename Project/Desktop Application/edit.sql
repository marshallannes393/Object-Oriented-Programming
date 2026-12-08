USE GroceryStoreDB;
GO

DROP TABLE IF EXISTS Items;
GO

CREATE TABLE Items (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Category VARCHAR(50) NOT NULL,
    Name VARCHAR(50) NOT NULL,
    Price INT NOT NULL
);

INSERT INTO Items (Category, Name, Price) VALUES
('electronics', 'mouse', 500),
('electronics', 'mouse', 500),
('electronics', 'laptop', 120000),
('electronics', 'keyboard', 3500),
('accessories', 'bag', 6000);