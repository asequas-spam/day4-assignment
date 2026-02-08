namespace Lib.NumericFunctions
{
    public static class NumericExtensions
    {
        // 1) Add n arguments
        public static int Add(params int[] nums)
        {
            int sum = 0;
            foreach (var n in nums) sum += n;
            return sum;
        }

        // 2) Subtract (left to right)
        public static int Subtract(params int[] nums)
        {
            if (nums == null || nums.Length == 0) return 0;
            int result = nums[0];
            for (int i = 1; i < nums.Length; i++) result -= nums[i];
            return result;
        }

        // 3) Multiply
        public static int Multiply(params int[] nums)
        {
            if (nums == null || nums.Length == 0) return 0;
            int result = 1;
            foreach (var n in nums) result *= n;
            return result;
        }

        // 4) Divide (float)
        public static float Divide(this float a, float b)
        {
            if (b == 0) throw new DivideByZeroException("Cannot divide by zero.");
            return a / b;
        }

        // 5) Find Max
        public static int FindMax(params int[] nums)
        {
            if (nums == null || nums.Length == 0) throw new ArgumentException("No numbers provided.");
            int max = nums[0];
            foreach (var n in nums) if (n > max) max = n;
            return max;
        }

        // 6) Find Min
        public static int FindMin(params int[] nums)
        {
            if (nums == null || nums.Length == 0) throw new ArgumentException("No numbers provided.");
            int min = nums[0];
            foreach (var n in nums) if (n < min) min = n;
            return min;
        }

        // 7) Even
        public static bool IsEven(this int n) => n % 2 == 0;

        // 8) Odd
        public static bool IsOdd(this int n) => n % 2 != 0;

        // 9) Prime
        public static bool IsPrime(this int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;

            return true;
        }

        // --- “After this, functions are extension methods” (range/table/reverse) ---

        // 1) Display even numbers within range
        public static void DisplayEvens(this int start, int end)
        {
            if (start > end) return;
            for (int i = start; i <= end; i++)
                if (i.IsEven()) Console.Write(i + " ");
            Console.WriteLine();
        }

        // 2) Display odd numbers within range
        public static void DisplayOdds(this int start, int end)
        {
            if (start > end) return;
            for (int i = start; i <= end; i++)
                if (i.IsOdd()) Console.Write(i + " ");
            Console.WriteLine();
        }

        // 3) Display prime numbers within range
        public static void DisplayPrimes(this int start, int end)
        {
            if (start > end) return;
            for (int i = start; i <= end; i++)
                if (i.IsPrime()) Console.Write(i + " ");
            Console.WriteLine();
        }

        // 4) Table of entered number
        public static void DisplayTable(this int n, int upto = 10)
        {
            for (int i = 1; i <= upto; i++)
                Console.WriteLine($"{n} x {i} = {n * i}");
        }

        // 5) Tables from 1 to 10 for all numbers within range
        public static void DisplayTables1To10(this int start, int end)
        {
            if (start > end) return;
            for (int n = start; n <= end; n++)
            {
                Console.WriteLine($"\nTable of {n} (1 to 10):");
                n.DisplayTable(10);
            }
        }

        // 6) Tables from a given range (tableStart to tableEnd) for all numbers within range
        public static void DisplayTablesRange(this int start, int end, int tableStart, int tableEnd)
        {
            if (start > end) return;
            if (tableStart > tableEnd) (tableStart, tableEnd) = (tableEnd, tableStart);

            for (int n = start; n <= end; n++)
            {
                Console.WriteLine($"\nTable of {n} ({tableStart} to {tableEnd}):");
                for (int i = tableStart; i <= tableEnd; i++)
                    Console.WriteLine($"{n} x {i} = {n * i}");
            }
        }

        // 7) Reverse a number
        public static int ReverseNumber(this int n)
        {
            int num = Math.Abs(n);
            int rev = 0;

            while (num > 0)
            {
                int digit = num % 10;
                rev = rev * 10 + digit;
                num /= 10;
            }

            return n < 0 ? -rev : rev;
        }
    }
}
