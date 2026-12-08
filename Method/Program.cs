namespace Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            //int result = Sum(50, 100);
            //Console.WriteLine(result);

            Console.Write("첫번째 숫자를 입력해 주세요 : ");
            int first = int.Parse(Console.ReadLine());
            Console.Write("두번째 숫자를 입력해 주세요 : ");
            int second = int.Parse(Console.ReadLine());

            Console.WriteLine($"두 숫자의 합은 {Sum(first, second)}");
            Console.WriteLine($"두 숫자의 뺄셈은 {Substract(first, second)}");
            Console.WriteLine($"두 숫자의 곱은 {Multiply(first, second)}");
            Console.WriteLine($"두 숫자의 나눗셈은 {Divide(first, second)}");
            
            if(Sum(int.MaxValue, 1, out int result))
            {
                Console.WriteLine($"두 숫자의 합은 {result}");
            }
            else
            {
                Console.WriteLine($"32비트 정수 안에 담을 수 없는 숫자이기에 합칠 수 없습니다.");
            }


            Swap(ref first, ref second);
            Console.WriteLine($"첫번째 숫자 {first}, 두번째 숫자 {second}");
        }

        public static int Sum(int a, int b)
        {
            return a + b;
        }
        public static bool Sum(int a,  int b, out int result)
        {
            long r = a + b;
            result = (int)r;
            if (r > int.MaxValue || r < int.MinValue)
                return false;
            
            return true;
        }

        public static int Substract(int a, int b)
        {
            return a - b;
        }
        public static bool Substract(int a, int b, out int result)
        {
            long r = a - b;
            result = (int)r;
            if (r > int.MaxValue || r < int.MinValue)
                return false;

            return true;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }
        public static bool Multiply(int a, int b, out int result)
        {
            long r = a * b;
            result = (int)r;
            if (r > int.MaxValue || r < int.MinValue)
                return false;

            return true;
        }

        public static int Divide(int a, int b)
        {
            if (b == 0) return 0;

            return a / b;
        }
        public static bool Divide(int a, int b, out int result)
        {
            result = 0;
            if (b == 0) return false;

            long r = a / b;
            return true;
        }


        public static void Swap(ref int a, ref int b)
        {
            int c = a;
            a = b;
            b = c;
        }
    }
}
