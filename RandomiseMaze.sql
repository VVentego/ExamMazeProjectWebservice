DECLARE @MazeName char(8) = 'Maze10x7';

WITH RandomInteriorTiles AS (
    SELECT TOP (10) *
    FROM MazeTiles
    WHERE MazeName = @MazeName
      AND RowIndex > 0
      AND ColumnIndex > 0
      AND RowIndex < (
        SELECT MAX(RowIndex) FROM MazeTiles WHERE MazeName = @MazeName
      )
      AND ColumnIndex < (
        SELECT MAX(ColumnIndex) FROM MazeTiles WHERE MazeName = @MazeName
      )
      AND TileType IN ('T', 'W')
    ORDER BY NEWID()
)
UPDATE RandomInteriorTiles
SET TileType = CASE 
    WHEN TileType = 'T' THEN 'W'
    WHEN TileType = 'W' THEN 'T'
    ELSE TileType
END;