namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Maths.Add(5, 3);
            Maths.Subtract(10, 4);
            Maths.Multiply(2, 6);
            Maths.Divide(8, 2);
            Maths.Power(2, 3);
            Maths.Average(new double[] { 1, 2, 3, 4, 5 });
            Maths.ShowOperationCount();
        }
    }
}
