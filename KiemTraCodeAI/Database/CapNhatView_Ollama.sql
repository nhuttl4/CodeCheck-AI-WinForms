-- Tùy chọn cho CSDL cũ. Chọn đúng CSDL của ứng dụng trong SSMS trước khi chạy.
-- Chỉ cập nhật cách phân loại kết quả của view, không sửa bảng hoặc bản ghi.
GO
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
