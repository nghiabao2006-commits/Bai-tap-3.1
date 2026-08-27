using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhap so thu nhat a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap so thu hai b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap phep toan (+, -, *, /, %): ");
        char op = char.Parse(Console.ReadLine());

        try
        {
            double result = op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => b == 0
                    ? throw new DivideByZeroException()
                    : a / b,
                '%' => b == 0
                    ? throw new DivideByZeroException()
                    : a % b,
                _ => throw new InvalidOperationException("Phep toan khong hop le!")
            };

            Console.WriteLine($"Ket qua: {result:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Loi. Khong the chia cho 0!");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Loi: {ex.Message}");
        }
    }
}
