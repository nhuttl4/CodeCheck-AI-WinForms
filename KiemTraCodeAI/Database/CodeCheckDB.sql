/* =====================================================================
   CodeCheck V3 SQL + Ollama - Thiết kế và tạo CSDL SQL Server, nhập dữ liệu mẫu
   Chạy được nhiều lần (idempotent). Tương thích SQL Server 2017 trở lên.
   Cách dùng:
     - Tự động: ứng dụng tự chạy script này khi khởi động nếu CSDL chưa có.
     - Thủ công: mở file trong SSMS, nhấn Execute (F5).
   Tài khoản mẫu (mật khẩu băm PBKDF2-SHA256, 120.000 vòng, muối 16 byte):
     CodeCheck1 / Demo@123          SinhVien01 / Sinhvien@01
     GiangVien1 / Giangvien@1
   ===================================================================== */

-- @standalone-only
IF DB_ID(N'CodeCheckDB') IS NULL
    CREATE DATABASE CodeCheckDB COLLATE Vietnamese_CI_AS;
GO
-- @standalone-only
USE CodeCheckDB;
GO

/* ---------- 1. BẢNG NGƯỜI DÙNG ---------- */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(20)  COLLATE Latin1_General_100_CI_AS NOT NULL,
    Email        NVARCHAR(100) COLLATE Latin1_General_100_CI_AS NOT NULL,
    Phone        VARCHAR(10)   NOT NULL,
    Salt         BINARY(16)    NOT NULL,
    PasswordHash BINARY(32)    NOT NULL,
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email    UNIQUE (Email),
    CONSTRAINT UQ_Users_Phone    UNIQUE (Phone),
    CONSTRAINT CK_Users_Username CHECK (LEN(Username) BETWEEN 6 AND 20),
    CONSTRAINT CK_Users_Phone    CHECK (Phone LIKE '0[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
);
GO

/* ---------- 2. BẢNG LỊCH SỬ KIỂM TRA MÃ ---------- */
IF OBJECT_ID(N'dbo.CodeAnalyses', N'U') IS NULL
CREATE TABLE dbo.CodeAnalyses
(
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CodeAnalyses PRIMARY KEY,
    UserId     INT           NOT NULL,
    FileName   NVARCHAR(260) NOT NULL,
    Language   NVARCHAR(60)  NOT NULL,
    Engine     NVARCHAR(40)  NOT NULL,
    SourceCode NVARCHAR(MAX) NOT NULL,
    FixedCode  NVARCHAR(MAX) NOT NULL CONSTRAINT DF_CodeAnalyses_Fixed DEFAULT N'',
    IsPartial  BIT           NOT NULL CONSTRAINT DF_CodeAnalyses_Partial DEFAULT 0,
    CheckedAt  DATETIME2(0)  NOT NULL CONSTRAINT DF_CodeAnalyses_CheckedAt DEFAULT SYSDATETIME(),
    CONSTRAINT FK_CodeAnalyses_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CodeAnalyses_User_Time')
    CREATE INDEX IX_CodeAnalyses_User_Time ON dbo.CodeAnalyses (UserId, CheckedAt DESC, Id DESC);
GO

/* ---------- 3. BẢNG CÁC VẤN ĐỀ TÌM THẤY ---------- */
IF OBJECT_ID(N'dbo.AnalysisErrors', N'U') IS NULL
CREATE TABLE dbo.AnalysisErrors
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AnalysisErrors PRIMARY KEY,
    AnalysisId  INT            NOT NULL,
    SortOrder   INT            NOT NULL,
    LineNumber  INT            NOT NULL CONSTRAINT DF_AnalysisErrors_Line DEFAULT 0,
    Message     NVARCHAR(400)  NOT NULL,
    Explanation NVARCHAR(MAX)  NOT NULL,
    Suggestion  NVARCHAR(MAX)  NOT NULL,
    CONSTRAINT FK_AnalysisErrors_Analyses FOREIGN KEY (AnalysisId) REFERENCES dbo.CodeAnalyses(Id) ON DELETE CASCADE
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AnalysisErrors_Analysis')
    CREATE INDEX IX_AnalysisErrors_Analysis ON dbo.AnalysisErrors (AnalysisId, SortOrder);
GO

/* ---------- 4. NHẬT KÝ KIỂM TRA BẰNG AI (không chứa mã nguồn) ---------- */
IF OBJECT_ID(N'dbo.AiRequests', N'U') IS NULL
CREATE TABLE dbo.AiRequests
(
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AiRequests PRIMARY KEY,
    UserId     INT           NOT NULL,
    Model      NVARCHAR(100) NOT NULL,
    Language   NVARCHAR(60)  NOT NULL,
    CharCount  INT           NOT NULL,
    Outcome    NVARCHAR(40)  NOT NULL,  -- Thành công / Lỗi / Hủy
    DurationMs INT           NOT NULL CONSTRAINT DF_AiRequests_Dur DEFAULT 0,
    CreatedAt  DATETIME2(0)  NOT NULL CONSTRAINT DF_AiRequests_CreatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT FK_AiRequests_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO

/* ---------- 4b. BẢNG ĐÁNH DẤU (dữ liệu mẫu chỉ nạp một lần) ---------- */
IF OBJECT_ID(N'dbo.AppMeta', N'U') IS NULL
CREATE TABLE dbo.AppMeta
(
    KeyName   NVARCHAR(50)  NOT NULL CONSTRAINT PK_AppMeta PRIMARY KEY,
    KeyValue  NVARCHAR(200) NOT NULL,
    UpdatedAt DATETIME2(0)  NOT NULL CONSTRAINT DF_AppMeta_UpdatedAt DEFAULT SYSDATETIME()
);
GO

/* ---------- 5. VIEW THỐNG KÊ CHO TRANG CHỦ ---------- */
CREATE OR ALTER VIEW dbo.vw_UserStats AS
SELECT u.Id AS UserId,
       COUNT(a.Id) AS TotalChecks,
       SUM(CASE WHEN a.Engine LIKE N'OpenAI%' OR a.Engine LIKE N'Ollama%' THEN 1 ELSE 0 END) AS AiChecks,
       SUM(CASE WHEN a.Engine NOT LIKE N'OpenAI%' AND a.Engine NOT LIKE N'Ollama%' THEN 1 ELSE 0 END) AS LocalChecks,
       MAX(a.CheckedAt) AS LastChecked
FROM dbo.Users u
LEFT JOIN dbo.CodeAnalyses a ON a.UserId = u.Id
GROUP BY u.Id;
GO

/* ---------- 6. DỮ LIỆU MẪU: NGƯỜI DÙNG ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'CodeCheck1')
    INSERT dbo.Users (Username, Email, Phone, Salt, PasswordHash)
    VALUES (N'CodeCheck1', N'demo@example.com', '0900000001',
            0x832dd1d189b989009774a1e3c90ed5fe,
            0x8490c9b0b68558840b8c22097b6d46bdef6bf8b13255547113afdc9bcd3b81d5);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'SinhVien01')
    INSERT dbo.Users (Username, Email, Phone, Salt, PasswordHash)
    VALUES (N'SinhVien01', N'sinhvien01@example.com', '0900000002',
            0x1d7f0489e4e90f26317c8b53c7488c31,
            0x58ad414cb141cabe300422b2f12523e7bb895e5a48c4c971e5ba3ffc343ad9c0);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'GiangVien1')
    INSERT dbo.Users (Username, Email, Phone, Salt, PasswordHash)
    VALUES (N'GiangVien1', N'giangvien1@example.com', '0900000003',
            0x08056c08fffb2d8edbe272b36f83ab4f,
            0xc1ec27d25eb8f20471acee1ad2313b3b0288bcff7974be94481a095c574f484d);
GO

/* ---------- 7. DỮ LIỆU MẪU: LỊCH SỬ KIỂM TRA ---------- */
DECLARE @uid INT = (SELECT Id FROM dbo.Users WHERE Username = N'CodeCheck1');
DECLARE @cr NCHAR(2) = NCHAR(13) + NCHAR(10);
DECLARE @aid INT;

DECLARE @seeded BIT = CASE WHEN EXISTS (SELECT 1 FROM dbo.AppMeta WHERE KeyName = N'SampleDataSeeded') THEN 1 ELSE 0 END;

IF @seeded = 0 AND @uid IS NOT NULL
BEGIN
    -- Mẫu 1: C++ tìm số lớn nhất, vượt mảng và khởi tạo max = 0
    INSERT dbo.CodeAnalyses (UserId, FileName, Language, Engine, SourceCode, FixedCode, IsPartial, CheckedAt)
    VALUES (@uid, N'timMax.cpp', N'C++', N'Cục bộ',
        N'#include <iostream>' + @cr + N'int timMax(int a[], int n) {' + @cr +
        N'    int max = 0;' + @cr + N'    for (int i = 0; i <= n; i++) {' + @cr +
        N'        if (a[i] > max) max = a[i];' + @cr + N'    }' + @cr + N'    return max;' + @cr + N'}' + @cr +
        N'int main() {' + @cr + N'    int a[] = {-5, -2, -9, -1};' + @cr + N'    std::cout << timMax(a, 4);' + @cr + N'}',
        N'#include <iostream>' + @cr + N'int timMax(int a[], int n) {' + @cr +
        N'    int max = n > 0 ? a[0] : 0;' + @cr + N'    for (int i = 0; i < n; i++) {' + @cr +
        N'        if (a[i] > max) max = a[i];' + @cr + N'    }' + @cr + N'    return max;' + @cr + N'}' + @cr +
        N'int main() {' + @cr + N'    int a[] = {-5, -2, -9, -1};' + @cr + N'    std::cout << timMax(a, 4);' + @cr + N'}',
        0, DATEADD(DAY, -3, SYSDATETIME()));
    SET @aid = SCOPE_IDENTITY();
    INSERT dbo.AnalysisErrors (AnalysisId, SortOrder, LineNumber, Message, Explanation, Suggestion) VALUES
      (@aid, 1, 3, N'Kiểm tra giá trị lớn nhất', N'Khởi tạo bằng 0 có thể cho kết quả sai khi mảng toàn số âm.', N'Kiểm tra mảng không rỗng rồi khởi tạo từ phần tử đầu tiên.'),
      (@aid, 2, 4, N'Nguy cơ vượt mảng', N'Nếu n là số phần tử, chỉ số n nằm ngoài mảng.', N'Khi đó dùng i < n.');

    -- Mẫu 2: Python thiếu dấu hai chấm
    INSERT dbo.CodeAnalyses (UserId, FileName, Language, Engine, SourceCode, FixedCode, IsPartial, CheckedAt)
    VALUES (@uid, N'tinhtong.py', N'Python', N'Cục bộ',
        N'def tinh_tong(a, b)' + @cr + N'    return a + b' + @cr + N'print(tinh_tong(2, 3))',
        N'def tinh_tong(a, b):' + @cr + N'    return a + b' + @cr + N'print(tinh_tong(2, 3))',
        0, DATEADD(DAY, -2, SYSDATETIME()));
    SET @aid = SCOPE_IDENTITY();
    INSERT dbo.AnalysisErrors (AnalysisId, SortOrder, LineNumber, Message, Explanation, Suggestion) VALUES
      (@aid, 1, 1, N'Thiếu dấu hai chấm', N'Dòng tiếp theo mở một khối thụt lề.', N'Thêm : ở cuối dòng này.');

    -- Mẫu 3: C# minh họa lịch sử AI, không gọi mô hình khi tạo CSDL
    INSERT dbo.CodeAnalyses (UserId, FileName, Language, Engine, SourceCode, FixedCode, IsPartial, CheckedAt)
    VALUES (@uid, N'GiaiThua.cs', N'C#', N'Ollama (mẫu)',
        N'using System;' + @cr + N'class P {' + @cr + N'    static long GiaiThua(int n) {' + @cr +
        N'        long r = 1;' + @cr + N'        for (int i = 2; i <= n; i++) r *= i;' + @cr + N'        return r;' + @cr + N'    }' + @cr +
        N'    static void Main() => Console.WriteLine(GiaiThua(5));' + @cr + N'}',
        N'', 0, DATEADD(DAY, -1, SYSDATETIME()));
END;

DECLARE @sv INT = (SELECT Id FROM dbo.Users WHERE Username = N'SinhVien01');
IF @seeded = 0 AND @sv IS NOT NULL
BEGIN
    INSERT dbo.CodeAnalyses (UserId, FileName, Language, Engine, SourceCode, FixedCode, IsPartial, CheckedAt)
    VALUES (@sv, N'songuyento.c', N'C', N'Cục bộ',
        N'#include <stdio.h>' + @cr + N'int main() {' + @cr + N'    int n = 7' + @cr + N'    printf("%d", n);' + @cr + N'    return 0;' + @cr + N'}',
        N'#include <stdio.h>' + @cr + N'int main() {' + @cr + N'    int n = 7;' + @cr + N'    printf("%d", n);' + @cr + N'    return 0;' + @cr + N'}',
        0, DATEADD(HOUR, -5, SYSDATETIME()));
    SET @aid = SCOPE_IDENTITY();
    INSERT dbo.AnalysisErrors (AnalysisId, SortOrder, LineNumber, Message, Explanation, Suggestion) VALUES
      (@aid, 1, 3, N'Có thể thiếu ;', N'Lệnh có dấu hiệu chưa kết thúc.', N'Kiểm tra dấu ; ở cuối dòng.');
END;

IF @seeded = 0 AND @uid IS NOT NULL
    INSERT dbo.AiRequests (UserId, Model, Language, CharCount, Outcome, DurationMs, CreatedAt)
    VALUES (@uid, N'qwen2.5-coder:3b', N'C#', 214, N'Dữ liệu mẫu', 2350, DATEADD(DAY, -1, SYSDATETIME()));

IF @seeded = 0
    INSERT dbo.AppMeta (KeyName, KeyValue) VALUES (N'SampleDataSeeded', N'1');
GO

/* ---------- 8. KIỂM TRA NHANH ---------- */
-- SELECT * FROM dbo.Users;
-- SELECT * FROM dbo.vw_UserStats;
-- SELECT a.Id, a.FileName, a.Language, a.Engine, e.LineNumber, e.Message
--   FROM dbo.CodeAnalyses a LEFT JOIN dbo.AnalysisErrors e ON e.AnalysisId = a.Id ORDER BY a.Id, e.SortOrder;
