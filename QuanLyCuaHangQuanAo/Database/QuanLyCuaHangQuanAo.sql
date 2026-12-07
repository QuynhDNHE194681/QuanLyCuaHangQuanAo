/* =====================================================================
   PROJECT : QUẢN LÝ CỬA HÀNG QUẦN ÁO
   FILE    : CreateDatabase.sql
   MÔ TẢ   : Script tạo CSDL SQL Server, bảng, khóa, ràng buộc và dữ liệu mẫu
   ===================================================================== */

IF DB_ID('QuanLyCuaHangQuanAo') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyCuaHangQuanAo SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCuaHangQuanAo;
END
GO

CREATE DATABASE QuanLyCuaHangQuanAo;
GO

USE QuanLyCuaHangQuanAo;
GO

/* ---------------------------------------------------------------------
   1. NGƯỜI DÙNG / PHÂN QUYỀN
   --------------------------------------------------------------------- */
CREATE TABLE Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    Username        NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(256) NOT NULL,
    FullName        NVARCHAR(100) NOT NULL,
    Role            NVARCHAR(20)  NOT NULL DEFAULT N'NhanVien', -- Admin / QuanLy / NhanVien
    Phone           NVARCHAR(20)  NULL,
    Email           NVARCHAR(100) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedDate     DATETIME NOT NULL DEFAULT GETDATE()
);
GO

/* ---------------------------------------------------------------------
   2. DANH MỤC SẢN PHẨM
   --------------------------------------------------------------------- */
CREATE TABLE Categories (
    CategoryId      INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName    NVARCHAR(100) NOT NULL,
    Description     NVARCHAR(255) NULL,
    IsActive        BIT NOT NULL DEFAULT 1
);
GO

/* ---------------------------------------------------------------------
   3. NHÀ CUNG CẤP
   --------------------------------------------------------------------- */
CREATE TABLE Suppliers (
    SupplierId      INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName    NVARCHAR(150) NOT NULL,
    Phone           NVARCHAR(20)  NULL,
    Email           NVARCHAR(100) NULL,
    Address         NVARCHAR(255) NULL,
    IsActive        BIT NOT NULL DEFAULT 1
);
GO

/* ---------------------------------------------------------------------
   4. KHÁCH HÀNG
   --------------------------------------------------------------------- */
CREATE TABLE Customers (
    CustomerId      INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(100) NOT NULL,
    Phone           NVARCHAR(20)  NULL,
    Email           NVARCHAR(100) NULL,
    Address         NVARCHAR(255) NULL,
    MemberPoint     INT NOT NULL DEFAULT 0,
    CreatedDate     DATETIME NOT NULL DEFAULT GETDATE()
);
GO

/* ---------------------------------------------------------------------
   5. SẢN PHẨM (áo, quần, váy... - thông tin gốc, chưa phân biến thể)
   --------------------------------------------------------------------- */
CREATE TABLE Products (
    ProductId       INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode     NVARCHAR(30)  NOT NULL UNIQUE,
    ProductName     NVARCHAR(150) NOT NULL,
    CategoryId      INT NOT NULL,
    SupplierId      INT NULL,
    ImportPrice     DECIMAL(18,0) NOT NULL DEFAULT 0,
    SalePrice       DECIMAL(18,0) NOT NULL DEFAULT 0,
    Description     NVARCHAR(500) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedDate     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),
    CONSTRAINT FK_Products_Suppliers  FOREIGN KEY (SupplierId) REFERENCES Suppliers(SupplierId)
);
GO

/* ---------------------------------------------------------------------
   6. BIẾN THỂ SẢN PHẨM (Size / Màu / Tồn kho) - mỗi SP có nhiều biến thể
   --------------------------------------------------------------------- */
CREATE TABLE ProductVariants (
    VariantId       INT IDENTITY(1,1) PRIMARY KEY,
    ProductId       INT NOT NULL,
    Size            NVARCHAR(10) NOT NULL,   -- S, M, L, XL, 39, 40...
    Color           NVARCHAR(30) NOT NULL,
    Quantity        INT NOT NULL DEFAULT 0,
    Barcode         NVARCHAR(50) NULL,
    CONSTRAINT FK_Variants_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE,
    CONSTRAINT UQ_Variant UNIQUE (ProductId, Size, Color)
);
GO

/* ---------------------------------------------------------------------
   7. PHIẾU NHẬP HÀNG
   --------------------------------------------------------------------- */
CREATE TABLE ImportReceipts (
    ImportId        INT IDENTITY(1,1) PRIMARY KEY,
    SupplierId      INT NOT NULL,
    UserId          INT NOT NULL,
    ImportDate      DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18,0) NOT NULL DEFAULT 0,
    Note            NVARCHAR(255) NULL,
    CONSTRAINT FK_Import_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers(SupplierId),
    CONSTRAINT FK_Import_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE ImportDetails (
    ImportDetailId  INT IDENTITY(1,1) PRIMARY KEY,
    ImportId        INT NOT NULL,
    VariantId       INT NOT NULL,
    Quantity        INT NOT NULL,
    UnitPrice       DECIMAL(18,0) NOT NULL,
    CONSTRAINT FK_ImportDetail_Import FOREIGN KEY (ImportId) REFERENCES ImportReceipts(ImportId) ON DELETE CASCADE,
    CONSTRAINT FK_ImportDetail_Variant FOREIGN KEY (VariantId) REFERENCES ProductVariants(VariantId)
);
GO

/* ---------------------------------------------------------------------
   8. HÓA ĐƠN BÁN HÀNG (ORDER)
   --------------------------------------------------------------------- */
CREATE TABLE Orders (
    OrderId         INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId      INT NULL,
    UserId          INT NOT NULL,
    OrderDate       DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18,0) NOT NULL DEFAULT 0,
    DiscountAmount  DECIMAL(18,0) NOT NULL DEFAULT 0,
    Status          NVARCHAR(20) NOT NULL DEFAULT N'HoanThanh', -- ChoXuLy/HoanThanh/DaHuy
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE OrderDetails (
    OrderDetailId   INT IDENTITY(1,1) PRIMARY KEY,
    OrderId         INT NOT NULL,
    VariantId       INT NOT NULL,
    Quantity        INT NOT NULL,
    UnitPrice       DECIMAL(18,0) NOT NULL,
    CONSTRAINT FK_OrderDetail_Order FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderDetail_Variant FOREIGN KEY (VariantId) REFERENCES ProductVariants(VariantId)
);
GO

/* =====================================================================
   DỮ LIỆU MẪU (dữ liệu thực tế, đủ để chạy demo ngay sau khi cài đặt)
   ===================================================================== */

/* ---------- 1. Người dùng (5) ---------- */
INSERT INTO Users (Username, PasswordHash, FullName, Role, Phone, Email) VALUES
(N'admin',      N'admin123', N'Nguyễn Minh Quân',  N'Admin',   N'0900000000', N'admin@fashionstore.vn'),
(N'quanly1',    N'123456',   N'Trịnh Thu Hà',      N'QuanLy',  N'0905123456', N'ha.tq@fashionstore.vn'),
(N'nhanvien1',  N'123456',   N'Nguyễn Văn An',     N'NhanVien',N'0911111111', N'an.nv@fashionstore.vn'),
(N'nhanvien2',  N'123456',   N'Phạm Thị Bích',     N'NhanVien',N'0912222222', N'bich.pt@fashionstore.vn'),
(N'nhanvien3',  N'123456',   N'Lê Hoàng Nam',      N'NhanVien',N'0913333333', N'nam.lh@fashionstore.vn');
GO

/* ---------- 2. Danh mục sản phẩm (8) ---------- */
INSERT INTO Categories (CategoryName, Description) VALUES
(N'Áo thun',        N'Các loại áo thun nam/nữ'),
(N'Áo sơ mi',        N'Áo sơ mi công sở, dạo phố'),
(N'Quần jean',       N'Quần jean nam/nữ các loại'),
(N'Quần tây',        N'Quần tây công sở nam/nữ'),
(N'Váy đầm',         N'Váy, đầm nữ dự tiệc, công sở'),
(N'Chân váy',        N'Chân váy nữ các kiểu'),
(N'Áo khoác',        N'Áo khoác, hoodie, áo dù'),
(N'Đồ thể thao',     N'Trang phục thể thao, tập gym');
GO

/* ---------- 3. Nhà cung cấp (4) ---------- */
INSERT INTO Suppliers (SupplierName, Phone, Email, Address) VALUES
(N'Công ty May Việt Tiến',              N'02838654321', N'lienhe@viettien.vn',  N'07 Lê Minh Xuân, Q. Tân Bình, TP.HCM'),
(N'Xưởng May Thời Trang ABC',           N'02866554433', N'abc@fashion.vn',      N'123 Nguyễn Trãi, Q. Thanh Xuân, Hà Nội'),
(N'Công ty TNHH Dệt May Thái Bình',     N'02273823456', N'contact@tbtex.vn',    N'45 Trần Hưng Đạo, TP. Thái Bình'),
(N'Nhà Phân Phối Sportwear VN',         N'02839112233', N'sales@sportwearvn.vn',N'88 Cộng Hòa, Q. Tân Bình, TP.HCM');
GO

/* ---------- 4. Khách hàng (10) ---------- */
INSERT INTO Customers (FullName, Phone, Email, Address, MemberPoint) VALUES
(N'Trần Thị Bích',    N'0933333333', N'b.tran@gmail.com',    N'Quận 1, TP.HCM',    120),
(N'Lê Văn Cường',     N'0944444444', N'c.le@gmail.com',      N'Quận 3, TP.HCM',    45),
(N'Phạm Thị Duyên',   N'0955555555', N'duyen.pham@gmail.com',N'Quận Bình Thạnh, TP.HCM', 210),
(N'Nguyễn Văn Em',    N'0966666666', N'em.nguyen@gmail.com', N'Quận Gò Vấp, TP.HCM', 0),
(N'Hoàng Thị Phương', N'0977777777', N'phuong.hoang@gmail.com', N'Quận Hai Bà Trưng, Hà Nội', 75),
(N'Đỗ Văn Giang',     N'0988888888', N'giang.do@gmail.com',  N'Quận Cầu Giấy, Hà Nội', 30),
(N'Vũ Thị Huyền',     N'0999999999', N'huyen.vu@gmail.com',  N'Quận Ninh Kiều, Cần Thơ', 150),
(N'Bùi Văn Inh',      N'0922222222', N'inh.bui@gmail.com',   N'TP. Thủ Đức, TP.HCM', 15),
(N'Ngô Thị Kim',      N'0933111222', N'kim.ngo@gmail.com',   N'Quận Hải Châu, Đà Nẵng', 60),
(N'Đặng Văn Long',    N'0944111222', N'long.dang@gmail.com', N'Quận Long Biên, Hà Nội', 5);
GO

/* ---------- 5. Sản phẩm (20) ---------- */
INSERT INTO Products (ProductCode, ProductName, CategoryId, SupplierId, ImportPrice, SalePrice, Description) VALUES
(N'AT001', N'Áo thun cổ tròn Basic',      1, 1, 80000,  150000, N'Áo thun cotton 100%'),
(N'AT002', N'Áo thun in họa tiết',        1, 1, 90000,  170000, N'Áo thun cotton in hình cá tính'),
(N'AT003', N'Áo thun polo nam',           1, 3, 110000, 210000, N'Polo cá sấu, vải cá mập'),
(N'SM001', N'Áo sơ mi trắng công sở',     2, 1, 120000, 250000, N'Sơ mi vải kate'),
(N'SM002', N'Áo sơ mi caro nam',          2, 1, 130000, 260000, N'Sơ mi caro dạo phố'),
(N'SM003', N'Áo sơ mi lụa nữ',            2, 3, 150000, 320000, N'Chất liệu lụa cao cấp'),
(N'QJ001', N'Quần jean slimfit nam',      3, 2, 200000, 380000, N'Jean co giãn nhẹ'),
(N'QJ002', N'Quần jean skinny nữ',        3, 2, 190000, 360000, N'Ống đứng, tôn dáng'),
(N'QT001', N'Quần tây công sở nam',       4, 1, 170000, 340000, N'Vải kaki cao cấp'),
(N'QT002', N'Quần tây ống suông nữ',      4, 1, 160000, 320000, N'Form suông thanh lịch'),
(N'VD001', N'Váy đầm dự tiệc',            5, 2, 250000, 550000, N'Đầm dạ hội sang trọng'),
(N'VD002', N'Váy đầm công sở',            5, 2, 180000, 380000, N'Thanh lịch, thoải mái'),
(N'VD003', N'Váy maxi hoa nhí',           5, 3, 200000, 420000, N'Vải voan hoa nhí'),
(N'CV001', N'Chân váy xếp ly',            6, 3, 120000, 260000, N'Chân váy xếp ly nữ tính'),
(N'CV002', N'Chân váy jean',              6, 2, 130000, 270000, N'Jean form A năng động'),
(N'AK001', N'Áo khoác hoodie unisex',     7, 1, 180000, 320000, N'Hoodie nỉ bông'),
(N'AK002', N'Áo khoác dù 2 lớp',          7, 1, 220000, 420000, N'Chống nước nhẹ, giữ ấm'),
(N'AK003', N'Áo khoác denim',             7, 2, 210000, 400000, N'Denim phối cá tính'),
(N'TT001', N'Bộ đồ thể thao nam',         8, 4, 160000, 300000, N'Thấm hút mồ hôi tốt'),
(N'TT002', N'Áo tập gym nữ',              8, 4, 90000,  180000, N'Vải co giãn 4 chiều');
GO

/* ---------- 6. Biến thể sản phẩm (45) ---------- */
INSERT INTO ProductVariants (ProductId, Size, Color, Quantity) VALUES
(1,  N'S',  N'Trắng',      20), (1,  N'M',  N'Trắng',      30), (1,  N'L',  N'Đen',        25),  -- v1-v3
(2,  N'S',  N'Đen',        18), (2,  N'M',  N'Đen',        22), (2,  N'L',  N'Trắng',      15),  -- v4-v6
(3,  N'M',  N'Xanh Navy',  20), (3,  N'L',  N'Xanh Navy',  16),                                   -- v7-v8
(4,  N'M',  N'Trắng',      15), (4,  N'L',  N'Trắng',      10),                                   -- v9-v10
(5,  N'M',  N'Xanh',       14), (5,  N'L',  N'Xanh',       12),                                   -- v11-v12
(6,  N'S',  N'Hồng',       10), (6,  N'M',  N'Hồng',       14),                                   -- v13-v14
(7,  N'29', N'Xanh',       12), (7,  N'30', N'Xanh',       18), (7,  N'31', N'Xanh',       10),   -- v15-v17
(8,  N'26', N'Xanh',       15), (8,  N'27', N'Xanh',       20),                                   -- v18-v19
(9,  N'30', N'Đen',        12), (9,  N'31', N'Đen',        14), (9,  N'32', N'Đen',        10),   -- v20-v22
(10, N'S',  N'Đen',        10), (10, N'M',  N'Đen',        16),                                   -- v23-v24
(11, N'S',  N'Đỏ',         8),  (11, N'M',  N'Đen',        10),                                   -- v25-v26
(12, N'S',  N'Xanh Navy',  12), (12, N'M',  N'Xanh Navy',  14),                                   -- v27-v28
(13, N'S',  N'Vàng',       10), (13, N'M',  N'Vàng',       12),                                   -- v29-v30
(14, N'S',  N'Đen',        14), (14, N'M',  N'Đen',        16),                                   -- v31-v32
(15, N'26', N'Xanh',       10), (15, N'27', N'Xanh',       12),                                   -- v33-v34
(16, N'M',  N'Xám',        14), (16, N'L',  N'Xám',        16), (16, N'XL', N'Xám',        8),    -- v35-v37
(17, N'M',  N'Đen',        12), (17, N'L',  N'Đen',        14),                                   -- v38-v39
(18, N'M',  N'Xanh',       10), (18, N'L',  N'Xanh',       12),                                   -- v40-v41
(19, N'M',  N'Đen',        20), (19, N'L',  N'Đen',        18),                                   -- v42-v43
(20, N'S',  N'Hồng',       16), (20, N'M',  N'Hồng',       18);                                   -- v44-v45
GO

/* ---------- 7. Phiếu nhập hàng (6) + chi tiết nhập ---------- */
INSERT INTO ImportReceipts (SupplierId, UserId, ImportDate, TotalAmount, Note) VALUES
(1, 1, '2026-02-10', 12200000, N'Nhập hàng đầu năm - áo thun, sơ mi, hoodie'),
(2, 3, '2026-03-05', 17650000, N'Nhập jean và đầm dự tiệc'),
(3, 1, '2026-04-12', 5750000,  N'Nhập polo và sơ mi lụa'),
(4, 4, '2026-05-08', 7500000,  N'Nhập đồ thể thao'),
(1, 3, '2026-06-15', 5400000,  N'Bổ sung tồn kho áo thun in hình, hoodie'),
(2, 1, '2026-07-02', 6700000,  N'Bổ sung jean và váy công sở');
GO

INSERT INTO ImportDetails (ImportId, VariantId, Quantity, UnitPrice) VALUES
(1, 1,  40, 80000),  (1, 9,  30, 120000), (1, 35, 30, 180000),
(2, 15, 30, 200000), (2, 18, 35, 190000), (2, 25, 20, 250000),
(3, 7,  25, 110000), (3, 13, 20, 150000),
(4, 42, 30, 160000), (4, 44, 30, 90000),
(5, 4,  20, 90000),  (5, 36, 20, 180000),
(6, 16, 20, 200000), (6, 27, 15, 180000);
GO

/* ---------- 8. Hóa đơn bán hàng (15) + chi tiết bán ---------- */
INSERT INTO Orders (CustomerId, UserId, OrderDate, TotalAmount, DiscountAmount, Status) VALUES
(1,    3, '2026-01-15', 550000,  0,     N'HoanThanh'),
(2,    4, '2026-01-20', 360000,  20000, N'HoanThanh'),
(NULL, 3, '2026-02-02', 510000,  0,     N'HoanThanh'),
(3,    5, '2026-02-14', 910000,  50000, N'HoanThanh'),
(4,    4, '2026-03-01', 720000,  0,     N'HoanThanh'),
(NULL, 3, '2026-03-10', 380000,  0,     N'HoanThanh'),
(5,    5, '2026-03-25', 420000,  0,     N'DaHuy'),
(6,    3, '2026-04-05', 700000,  30000, N'HoanThanh'),
(7,    4, '2026-04-18', 480000,  0,     N'HoanThanh'),
(NULL, 5, '2026-05-02', 400000,  0,     N'HoanThanh'),
(8,    3, '2026-05-20', 420000,  0,     N'ChoXuLy'),
(9,    4, '2026-06-03', 890000,  40000, N'HoanThanh'),
(10,   5, '2026-06-15', 550000,  0,     N'HoanThanh'),
(NULL, 3, '2026-07-01', 940000,  0,     N'HoanThanh'),
(1,    4, '2026-07-10', 460000,  10000, N'HoanThanh');
GO

INSERT INTO OrderDetails (OrderId, VariantId, Quantity, UnitPrice) VALUES
(1,  1,  2, 150000), (1,  9,  1, 250000),
(2,  18, 1, 360000),
(3,  4,  3, 170000),
(4,  25, 1, 550000), (4,  44, 2, 180000),
(5,  35, 1, 320000), (5,  40, 1, 400000),
(6,  15, 1, 380000),
(7,  7,  2, 210000),
(8,  27, 1, 380000), (8,  13, 1, 320000),
(9,  42, 1, 300000), (9,  44, 1, 180000),
(10, 9,  1, 250000), (10, 1,  1, 150000),
(11, 38, 1, 420000),
(12, 18, 2, 360000), (12, 4,  1, 170000),
(13, 25, 1, 550000),
(14, 35, 2, 320000), (14, 42, 1, 300000),
(15, 7,  1, 210000), (15, 9,  1, 250000);
GO

/* ---------- 9. Bổ sung thêm đơn hàng ở nhiều mốc thời gian hơn (20) ---------- */
INSERT INTO Orders (CustomerId, UserId, OrderDate, TotalAmount, DiscountAmount, Status) VALUES
(2,    3, '2025-10-12', 510000, 0,     N'HoanThanh'),
(NULL, 4, '2025-11-08', 600000, 0,     N'HoanThanh'),
(5,    5, '2025-11-22', 670000, 20000, N'HoanThanh'),
(7,    3, '2025-12-05', 380000, 0,     N'HoanThanh'),
(NULL, 4, '2025-12-20', 550000, 0,     N'HoanThanh'),
(3,    5, '2025-12-28', 500000, 0,     N'HoanThanh'),
(9,    3, '2026-01-05', 420000, 0,     N'HoanThanh'),
(NULL, 4, '2026-01-28', 420000, 0,     N'DaHuy'),
(4,    5, '2026-02-08', 470000, 0,     N'HoanThanh'),
(6,    3, '2026-02-22', 340000, 0,     N'HoanThanh'),
(10,   4, '2026-03-15', 560000, 30000, N'HoanThanh'),
(NULL, 5, '2026-04-10', 400000, 0,     N'HoanThanh'),
(8,    3, '2026-04-25', 610000, 0,     N'ChoXuLy'),
(2,    4, '2026-05-08', 260000, 0,     N'HoanThanh'),
(1,    5, '2026-05-28', 730000, 50000, N'HoanThanh'),
(NULL, 3, '2026-06-08', 300000, 0,     N'HoanThanh'),
(5,    4, '2026-06-22', 630000, 0,     N'HoanThanh'),
(7,    5, '2026-07-05', 320000, 0,     N'HoanThanh'),
(3,    3, '2026-07-15', 590000, 0,     N'HoanThanh'),
(NULL, 4, '2026-07-20', 360000, 0,     N'ChoXuLy');
GO

INSERT INTO OrderDetails (OrderId, VariantId, Quantity, UnitPrice) VALUES
(16, 1,  1, 150000), (16, 18, 1, 360000),
(17, 42, 2, 300000),
(18, 29, 1, 420000), (18, 9,  1, 250000),
(19, 15, 1, 380000),
(20, 25, 1, 550000),
(21, 35, 1, 320000), (21, 44, 1, 180000),
(22, 7,  2, 210000),
(23, 38, 1, 420000),
(24, 13, 1, 320000), (24, 1,  1, 150000),
(25, 20, 1, 340000),
(26, 27, 1, 380000), (26, 44, 1, 180000),
(27, 40, 1, 400000),
(28, 9,  1, 250000), (28, 18, 1, 360000),
(29, 31, 1, 260000),
(30, 25, 1, 550000), (30, 44, 1, 180000),
(31, 42, 1, 300000),
(32, 15, 1, 380000), (32, 9,  1, 250000),
(33, 35, 1, 320000),
(34, 7,  1, 210000), (34, 27, 1, 380000),
(35, 18, 1, 360000);
GO

PRINT N'Tạo cơ sở dữ liệu QuanLyCuaHangQuanAo thành công.';
GO