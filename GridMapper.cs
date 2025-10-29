using System;
using System.Collections.Generic;
using HalconDotNet;
using System.Text;

public static class GridMapper
{
    public static int[,] MapHTuplePointsToGrid_byPixel(HTuple hv_Row, HTuple hv_Column, int imageWidth, int imageHeight, int cols, int rows)
    {
        int[,] gridMatrix = new int[rows, cols];

        double cellWidth = (double)imageWidth / cols;
        double cellHeight = (double)imageHeight / rows;

        for (int i = 0; i < hv_Row.Length; i++)
        {
            double row = hv_Row[i].D;   // HTuple 转 double
            double col = hv_Column[i].D;

            int gridRow = (int)(row / cellHeight);
            int gridCol = (int)(col / cellWidth);

            // 防止越界
            if (gridRow >= 0 && gridRow < rows && gridCol >= 0 && gridCol < cols)
                gridMatrix[gridRow, gridCol] = 1;
        }

        return gridMatrix;
    }
    public static string BrailleToChar(string bits)
    {
        if (string.IsNullOrEmpty(bits) || bits.Length != 6)
            throw new ArgumentException("输入必须是长度为6的01字符串");

        int code = 0;
        if (bits[0] == '1') code |= 0x01; // 点1 (1,1)
        if (bits[1] == '1') code |= 0x02; // 点2 (2,1)
        if (bits[2] == '1') code |= 0x04; // 点3 (3,1)
        if (bits[3] == '1') code |= 0x08; // 点4 (1,2)
        if (bits[4] == '1') code |= 0x10; // 点5 (2,2)
        if (bits[5] == '1') code |= 0x20; // 点6 (3,2)

        // Unicode 盲文区起始值
        int unicode = 0x2800 + code;
        return char.ConvertFromUtf32(unicode);
    }
    public static string BrailleLinesToString(List<string> blocks)
    {
        var result = new System.Text.StringBuilder();
        foreach (var line in blocks)
        {
            result.Append(BrailleToChar(line));
        }
        return result.ToString();
    }
    public static int[,] MapHTuplePointsToGrid(
        HTuple hv_Row, HTuple hv_Column,
        int cols, int rows,
        bool countMode = false) // true: 统计数量, false: 标记1
    {
        int[,] gridMatrix = new int[rows, cols];

        // 找到行、列的最大值
        double maxRow = hv_Row.TupleMax().D;
        double maxCol = hv_Column.TupleMax().D;

        double cellHeight = maxRow / rows;
        double cellWidth = maxCol / cols;

        for (int i = 0; i < hv_Row.Length; i++)
        {
            double row = hv_Row[i].D;
            double col = hv_Column[i].D;

            int gridRow = Math.Min((int)(row / cellHeight), rows - 1);
            int gridCol = Math.Min((int)(col / cellWidth), cols - 1);

            if (gridRow >= 0 && gridRow < rows && gridCol >= 0 && gridCol < cols)
            {
                if (countMode)
                    gridMatrix[gridRow, gridCol] += 1;
                else
                    gridMatrix[gridRow, gridCol] = 1;
            }
        }

        return gridMatrix;
    }

    // 把 HTuple 点映射成 rows x cols 的格子矩阵，格子值为点索引 (i+1)，无点为 0
    public static int[,] MapHTuplePointsToGridWithIndex(HTuple hv_Row, HTuple hv_Column,
                                                        int imageWidth = 2448, int imageHeight = 2048,
                                                        int cols = 15, int rows = 12)
    {
        int[,] gridMatrix = new int[rows, cols];

        double cellWidth = (double)imageWidth / cols;
        double cellHeight = (double)imageHeight / rows;

        for (int i = 0; i < hv_Row.Length; i++)
        {
            double row = hv_Row[i].D;
            double col = hv_Column[i].D;

            int gridRow = (int)(row / cellHeight);
            int gridCol = (int)(col / cellWidth);

            // 修正越界（把位于最右/最下边的点归到最后一个格子）
            if (gridRow < 0) gridRow = 0;
            if (gridCol < 0) gridCol = 0;
            if (gridRow >= rows) gridRow = rows - 1;
            if (gridCol >= cols) gridCol = cols - 1;

            // 若已有索引，可覆盖或保留，这里采用“写入第一个/最后一个点索引覆盖”的简单策略
            gridMatrix[gridRow, gridCol] = i + 1; // 索引从 1 开始
        }

        return gridMatrix;
    }

    public static List<string> SplitMatrixToStrings(int[,] matrix)
    {
        int rows = matrix.GetLength(0); // 12
        int cols = matrix.GetLength(1); // 15
        int blockRows = 3; // 每块行数
        int blockCols = 2; // 每块列数

        List<string> result = new List<string>();

        // 按小块划分
        for (int br = 0; br < rows; br += blockRows)
        {
            for (int bc = 0; bc < cols; bc += blockCols)
            {
                string s = "";

                // 遍历块内的元素（列优先）
                for (int c = 0; c < blockCols; c++)
                {
                    for (int r = 0; r < blockRows; r++)
                    {
                        int row = br + r;
                        int col = bc + c;

                        if (row < rows && col < cols)
                            s += matrix[row, col].ToString();
                        else
                            s += "0"; // 超界补0
                    }
                }

                result.Add(s);
            }
        }

        return result;
    }




    // 控制台美观打印矩阵（可用于 grid 或 block）
    public static void PrintGrid(int[,] grid)
    {
        int r = grid.GetLength(0);
        int c = grid.GetLength(1);
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
            {
                Console.Write(grid[i, j].ToString().PadLeft(4));
            }
            Console.WriteLine();
        }
    }
}
