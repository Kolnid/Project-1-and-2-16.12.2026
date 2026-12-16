using System.Resources;

namespace MyProject1
{
    public abstract class Math
    {
        public double Sum(double[] numbers)
        {
            double result = 0;
            foreach (var elm in numbers)
            {
                result += elm;
            }
            return result;
        }

        public double Max(double[] numbers) 
        {
            var result = numbers[0];
            foreach (var elm in numbers)
            {
                if (elm>result)
                    result = elm;
            }
            return result;
        }

        public double Min(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
            {
                if (elm < result)
                    result = elm;
            }
            return result;
        }

        public double Factorial(double number) 
        {
            double result = 1;
            for(var i = number; i > 1;i--)
            {
                result*= i;
            }
            return result;
        }

    }

    
}