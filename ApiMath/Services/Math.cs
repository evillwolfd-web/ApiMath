namespace I_207
{
    public class Math
    {
        public double Cent(double number1, double number2)
        {
            return number1 * number2 / 100;
        }
        public double Multy(double number1, double number2)
        {
            return number1 * number2;
        }
        public double Div(double number1, double number2)
        {
            if (number2 == 0)
            {
                return 0;
            }
            return number1 / number2;
        }
        public double Sub( double number1, double number2)
        {
            return (number1 - number2);
        }
        public double Addi(double number1, double number2)
        {
            return (number1 + number2);
        }
        public double Sum(double[] arr, double count)
        {
            double sum = 0;
            int i = 0;
            while (i < count)
            {
                sum = sum + arr[i];
                i = i + 1;
            }
            return sum;
        }
        public double Average(double[] arr, double count)
        {
            if (count == 0)
            {
                return 0;
            }
            return Sum(arr, count) / count;
        }
        public double Max(double[] arr, double count)
        {
            double max = arr[0];
            int i = 1;
            while (i < count)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }
                i = i + 1;
            }
            return max;
        }
        public double Min(double[] arr, double count)
        {
            double min = arr[0];
            int i = 1;
            while (i < count)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
                i = i + 1;
            }
            return min;
        }
        public int Fact(int number)
        {
            int fact = 1;
            int i = 2;
            while (i <= number)
            {
                fact = fact * i;
                i = i + 1;
            }
            return fact;
        }
        public double Rema(double number1, double number2)
        {
            return number1 % number2;
        }
        public double WholePath(double number1, double number2)
        {
            return number1 / number2;
        }
        public double ReCent(double part, double cent)
        {
            if (cent == 0)
            {
                Console.WriteLine("Wrong!!! Percent != 0");
                return 0;
            }
            return part * 100 / cent;
        }
}
    }

