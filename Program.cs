using System;

class Program
{
    static void Main(string[] args)
    {
        // Definição das matrizes
        double[,] A = new double[,] { { 1, 2 }, { 3, 4 } };
        double[,] B = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
        double[,] C = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

        // Exemplo de uso das funções
        Console.WriteLine("Matrix A:");
        Matrix_Print(A);

        Console.WriteLine("Matrix B:");
        Matrix_Print(B);

        Console.WriteLine("Matrix C:");
        Matrix_Print(C);

        Console.WriteLine("A * 2:");
        Matrix_Print(Matrix_Scalar_Mult(A, 2));

        Console.WriteLine("A + A:");
        Matrix_Print(Matrix_Add(A, A));

        Console.WriteLine("A * B:");
        Matrix_Print(Matrix_Mult(A, B));

        Console.WriteLine("Determinant of A:");
        Console.WriteLine(Matrix_Determinant_2x2(A));

        Console.WriteLine("Determinant of C:");
        Console.WriteLine(Matrix_Determinant_3x3(C));

        Console.WriteLine("Transpose of B:");
        Matrix_Print(Matrix_Transpose(B));
    }

    static void Matrix_Print(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    static double[,] Matrix_Scalar_Mult(double[,] matrix, double scalar)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[,] result = new double[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = matrix[i, j] * scalar;
            }
        }
        return result;
    }

    static double[,] Matrix_Add(double[,] matrix1, double[,] matrix2)
    {
        int rows = matrix1.GetLength(0);
        int cols = matrix1.GetLength(1);
        double[,] result = new double[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = matrix1[i, j] + matrix2[i, j];
            }
        }
        return result;
    }

    static double[,] Matrix_Mult(double[,] matrix1, double[,] matrix2)
    {
        int rows1 = matrix1.GetLength(0);
        int cols1 = matrix1.GetLength(1);
        int cols2 = matrix2.GetLength(1);

        double[,] result = new double[rows1, cols2];

        for (int i = 0; i < rows1; i++)
        {
            for (int j = 0; j < cols2; j++)
            {
                for (int k = 0; k < cols1; k++)
                {
                    result[i, j] += matrix1[i, k] * matrix2[k, j];
                }
            }
        }
        return result;
    }

    static double Matrix_Determinant_2x2(double[,] matrix)
    {
        return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
    }

    static double Matrix_Determinant_3x3(double[,] matrix)
    {
        return matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1]) -
               matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0]) +
               matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);
    }

    static double[,] Matrix_Transpose(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[,] result = new double[cols, rows];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[j, i] = matrix[i, j];
            }
        }
        return result;
    }
static bool Matrix_IsDiagonal(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        if (rows != cols)
            return false; // Apenas matrizes quadradas podem ser diagonais

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (i != j && matrix[i, j] != 0)
                    return false; // Elemento fora da diagonal principal não é zero
            }
        }
        return true;
    }
}

