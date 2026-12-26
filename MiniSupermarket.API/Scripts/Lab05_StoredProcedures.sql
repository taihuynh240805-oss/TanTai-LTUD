-- =========================================================================
-- Họ tên sinh viên: Huỳnh Tấn Tài
-- Mã sinh viên: 2124110167 - Lớp: CCQ2411E
-- Đề tài: Bách hóa Mini Hồng Phát - Quản lý Kho & Thanh toán Điện tử
-- Mô tả: Bộ 3 Stored Procedures thống kê Báo cáo Doanh thu & Hàng bán chạy (Buổi 5 - Tiết 3)
-- =========================================================================

USE TanTai_HongPhatMiniDb;
GO

-- 1. THỦ TỤC CHÍNH (TIẾT 3): Thống kê tổng hợp doanh thu theo nhân viên thu ngân
IF OBJECT_ID('sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByCashier;
GO

CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. BÀI TẬP MỞ RỘNG 3.1: Báo cáo doanh thu theo khoảng ngày (@FromDate, @ToDate)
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
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. BÀI TẬP MỞ RỘNG 3.2: Thống kê Top 5 sản phẩm bán chạy nhất cửa hàng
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
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO

-- Kiểm tra kết quả trực tiếp trên SSMS:
EXEC sp_GetRevenueByCashier;
EXEC sp_GetTop5SellingProducts;
GO
