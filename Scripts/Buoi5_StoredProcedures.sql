USE MiniSupermarketDb;
GO

-- 1. Báo cáo doanh thu theo thu ngân (map bảng Users + Orders)
IF OBJECT_ID('sp_GetRevenueByCashier', 'P') IS NOT NULL
	DROP PROCEDURE sp_GetRevenueByCashier;
GO
CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		u.Username AS CashierUsername,
		COUNT(o.OrderId) AS TotalOrders,
		SUM(o.TotalAmount) AS TotalRevenue,
		SUM(CAST(FLOOR(o.TotalAmount / 10000.0) AS INT)) AS TotalPointsAwarded
	FROM Orders o
	INNER JOIN Users u ON o.UserId = u.UserId
	GROUP BY u.Username
	ORDER BY TotalRevenue DESC;
END
GO

-- 2. Bài tập 3.1: Doanh thu theo khoảng ngày
IF OBJECT_ID('sp_GetRevenueByDateRange', 'P') IS NOT NULL
	DROP PROCEDURE sp_GetRevenueByDateRange;
GO
CREATE PROCEDURE sp_GetRevenueByDateRange
	@FromDate DATETIME,
	@ToDate DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		u.Username AS CashierUsername,
		COUNT(o.OrderId) AS TotalOrders,
		SUM(o.TotalAmount) AS TotalRevenue,
		SUM(CAST(FLOOR(o.TotalAmount / 10000.0) AS INT)) AS TotalPointsAwarded
	FROM Orders o
	INNER JOIN Users u ON o.UserId = u.UserId
	WHERE o.OrderDate >= @FromDate
	  AND o.OrderDate < DATEADD(DAY, 1, CAST(@ToDate AS DATE))
	GROUP BY u.Username
	ORDER BY TotalRevenue DESC;
END
GO

-- 3. Bài tập 3.2: Top 5 sản phẩm bán chạy nhất
IF OBJECT_ID('sp_GetTop5SellingProducts', 'P') IS NOT NULL
	DROP PROCEDURE sp_GetTop5SellingProducts;
GO
CREATE PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP 5
		p.ProductId,
		p.Barcode,
		p.ProductName,
		SUM(d.Quantity) AS TotalQuantitySold,
		SUM(d.SubTotal) AS TotalRevenue
	FROM OrderDetails d
	INNER JOIN Products p ON d.ProductId = p.ProductId
	GROUP BY p.ProductId, p.Barcode, p.ProductName
	ORDER BY TotalQuantitySold DESC;
END
GO

-- Kiểm tra trên SSMS
EXEC sp_GetRevenueByCashier;
EXEC sp_GetTop5SellingProducts;
GO
