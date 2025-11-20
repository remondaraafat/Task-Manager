
SELECT *
FROM TaskItems
WHERE IsCompleted = 1
  AND MONTH(CreatedAt) = MONTH(GETDATE())
  AND YEAR(CreatedAt) = YEAR(GETDATE());
