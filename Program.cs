namespace PatternC_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== PATTERN MENU ====");
                Console.WriteLine("1. Right-Angled Triangle of Stars");
                Console.WriteLine("2. Inverted Right-Angled Triangle");
                Console.WriteLine("3. Square of Stars");
                Console.WriteLine("4. Number Triangle");
                Console.WriteLine("5. Inverted Number Triangle");
                Console.WriteLine("6. Pyramid");
                Console.WriteLine("7. Inverted Pyramid");
                Console.WriteLine("8. Diamond (Stars)");
                Console.WriteLine("9. Floyd’s Triangle");
                Console.WriteLine("10. Pascal’s Triangle");
                Console.WriteLine("11. Half Pyramid with Numbers Repeated");
                Console.WriteLine("12. Palindrome Number Pyramid");
                Console.WriteLine("13. Continuous Numbers in Pyramid");
                Console.WriteLine("14. 0–1 Triangle");
                Console.WriteLine("15. Sandglass Pattern");
                Console.WriteLine("16. Butterfly Pattern");
                Console.WriteLine("17. Hollow Square");
                Console.WriteLine("18. Hollow Pyramid");
                Console.WriteLine("19. Zig-Zag Pattern");
                Console.WriteLine("20. Diamond with Numbers");
                Console.WriteLine("0. Exit");
                Console.WriteLine("======================");

                Console.Write("Enter the pattern number: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 0) break;

                Console.WriteLine();
                switch (choice)
                {
                    case 1: RightTriangle();
                        break;
                    case 2: InvertedRightTriangle();
                        break;
                    case 3: Square();
                        break;
                    case 4: NumberTriangle();
                        break;
                    case 5: InvertedNumberTriangle();
                        break;
                    case 6: Pyramid();
                        break;
                    case 7: InvertedPyramid();
                        break;
                    case 8: DiamondStars(); 
                        break;
                    case 9: FloydsTriangle();
                        break;
                    case 10: PascalsTriangle(); 
                        break;
                    case 11: HalfPyramidNumbers();
                        break;
                    case 12: PalindromeNumberPyramid();
                        break;
                    case 13: ContinuousNumberPyramid();
                        break;
                    case 14: ZeroOneTriangle();
                        break;
                    case 15: Sandglass(); 
                        break;
                    case 16: Butterfly();
                        break;
                    case 17: HollowSquare();
                        break;
                    case 18: HollowPyramid();
                        break;
                    case 19: ZigZag();
                        break;
                    case 20: DiamondNumbers();
                        break;
                    default: Console.WriteLine("Invalid choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        // 1. Right-Angled Triangle
        static void RightTriangle()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 2. Inverted Right-Angled Triangle
        static void InvertedRightTriangle()
        {
            int n = 5;
            for (int i = n; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 3. Square
        static void Square()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 4. Number Triangle
        static void NumberTriangle()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write(j);
                Console.WriteLine();
            }
        }

        // 5. Inverted Number Triangle
        static void InvertedNumberTriangle()
        {
            int n = 5;
            for (int i = n; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write(j);
                Console.WriteLine();
            }
        }

        // 6. Pyramid
        static void Pyramid()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 7. Inverted Pyramid
        static void InvertedPyramid()
        {
            int n = 5;
            for (int i = n; i >= 1; i--)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 8. Diamond (Stars)
        static void DiamondStars()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                    Console.Write("*");
                Console.WriteLine();
            }
            for (int i = n - 1; i >= 1; i--)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 9. Floyd’s Triangle
        static void FloydsTriangle()
        {
            int n = 5, num = 1;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write(num++ + " ");
                Console.WriteLine();
            }
        }

        // 10. Pascal’s Triangle
        static void PascalsTriangle()
        {
            int n = 5;
            for (int i = 0; i < n; i++)
            {
                int val = 1;
                for (int s = 0; s < n - i - 1; s++)
                    Console.Write(" ");
                for (int j = 0; j <= i; j++)
                {
                    Console.Write(val + " ");
                    val = val * (i - j) / (j + 1);
                }
                Console.WriteLine();
            }
        }

        // 11. Half Pyramid Numbers (Repeated)
        static void HalfPyramidNumbers()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write(i);
                Console.WriteLine();
            }
        }

        // 12. Palindrome Number Pyramid
        static void PalindromeNumberPyramid()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = i; j >= 1; j--)
                    Console.Write(j);
                for (int j = 2; j <= i; j++)
                    Console.Write(j);
                Console.WriteLine();
            }
        }

        // 13. Continuous Numbers Pyramid
        static void ContinuousNumberPyramid()
        {
            int n = 5, num = 1;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write(num++ + " ");
                Console.WriteLine();
            }
        }

        // 14. 0-1 Triangle
        static void ZeroOneTriangle()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write((i + j) % 2 + " ");
                Console.WriteLine();
            }
        }

        // 15. Sandglass
        static void Sandglass()
        {
            int n = 5;
            for (int i = n; i >= 1; i--)
            {
                for (int s = n; s > i; s--)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                    Console.Write("*");
                Console.WriteLine();
            }
            for (int i = 2; i <= n; i++)
            {
                for (int s = n; s > i; s--)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }

        // 16. Butterfly
        static void Butterfly()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++) Console.Write("*");
                for (int s = 1; s <= 2 * (n - i); s++) Console.Write(" ");
                for (int j = 1; j <= i; j++) Console.Write("*");
                Console.WriteLine();
            }
            for (int i = n; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++) Console.Write("*");
                for (int s = 1; s <= 2 * (n - i); s++) Console.Write(" ");
                for (int j = 1; j <= i; j++) Console.Write("*");
                Console.WriteLine();
            }
        }

        // 17. Hollow Square
        static void HollowSquare()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (i == 1 || i == n || j == 1 || j == n)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // 18. Hollow Pyramid
        static void HollowPyramid()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= (2 * i - 1); j++)
                {
                    if (j == 1 || j == (2 * i - 1) || i == n)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // 19. Zig-Zag
        static void ZigZag()
        {
            int n = 9;
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if ((i + j) % 4 == 0 || (i == 2 && j % 4 == 0))
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // 20. Diamond with Numbers
        static void DiamondNumbers()
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= i; j++)
                    Console.Write(j);
                for (int j = i - 1; j >= 1; j--)
                    Console.Write(j);
                Console.WriteLine();
            }
            for (int i = n - 1; i >= 1; i--)
            {
                for (int s = i; s < n; s++)
                    Console.Write(" ");
                for (int j = 1; j <= i; j++)
                    Console.Write(j);
                for (int j = i - 1; j >= 1; j--)
                    Console.Write(j);
                Console.WriteLine();
            }
        }
    }

}