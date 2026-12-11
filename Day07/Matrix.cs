namespace Aoc.Day07;

public struct Matrix {
    private readonly double[,] data;
    public int Rows { get; }
    public int Cols { get; }

    public Matrix(int rows, int cols) {
        Rows = rows;
        Cols = cols;
        data = new double[rows, cols];
    }

    public Matrix(double[,] data) {
        Rows = data.GetLength(0);
        Cols = data.GetLength(1);
        this.data = (double[,])data.Clone();
    }

    public readonly double this[int r, int c] {
        get => data[r, c];
        set => data[r, c] = value;
    }

    public readonly void SwapRows(int a, int b) {
        for (int c = 0; c < Cols; c++)
            (data[a, c], data[b, c]) = (data[b, c], data[a, c]);
    }

    public readonly void ScaleRow(int row, double factor) {
        for (int c = 0; c < Cols; c++)
            data[row, c] *= factor;
    }

    public readonly void AddRows(int target, int source, double factor = 1) {
        for (int c = 0; c < Cols; c++)
            data[target, c] += data[source, c] * factor;
    }

    public Action<int, string, int> AddTerm { get; set; } = (_, _, _) =>
        throw new InvalidOperationException("AddTerm is not defined.");

    public readonly void Print(int augmentedCols = 0) {
        for (int r = 0; r < Rows; r++) {
            Console.Write("[ ");
            for (int c = 0; c < Cols; c++) {
                if (augmentedCols > 0 && c == Cols - augmentedCols)
                    Console.Write(" | ");
                Console.Write($"{data[r, c]} ");
            }
            Console.WriteLine(" ]");
        }
    }
}
