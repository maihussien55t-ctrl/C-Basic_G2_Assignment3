using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C_Basic_G2_Assignment3
{
    /*/*2-	Explain the difference between passing (Reference type parameters) by value 
       * and by reference then write a suitable c# example.*/
    class Person
    {
        public string Name;
    }
    internal class Program
    {
        /*1-	Explain the difference between passing (Value type parameters) by value and by reference then write a suitable c# example.*/
        //الشرح
        /*الفرق بين التمرير بالقيمة والتمرير بالمرجع:
        1. التمرير بالقيمة (By Value):
البرنامج بياخد نسخة من المتغير

أي تغيير يحصل جوا الدالة ما يأثرش على الأصل.

مثال:
زي لما تدي واحد صورة من مفتاحك، لو كسر الصورة... مفتاحك الأصلي مش حصله حاجة.

2. التمرير بالمرجع (By Reference):
البرنامج بياخد المتغير نفسه.

أي تغيير يحصل جوا الدالة يأثر على الأصل.

مثال:
زي لما تدي واحد المفتاح الحقيقي، لو كسره... المفتاح اتكسر خلاص!*/
         public static void TheChange(int x)
         {
             x = 100;
         }*/
        //////////////////
        public static void TheChange(ref int x)
        {
            x = 200;
        }
        /*//////////////////////////*/
        static void ModifyByValue(Person p)
        {
            p.Name = "Ali"; // يغير محتوى الكائن
            p = new Person(); // يُنشئ كائن جديد ويغير المرجع داخلياً فقط
            p.Name = "Sara"; // هذا التغيير لن يظهر خارج الدالة
        }
        static void ModifyByReference(ref Person p)
        {
            p.Name = "Omar"; // يغير محتوى الكائن
            p = new Person(); // يغير المرجع نفسه (يشير إلى كائن جديد)
            p.Name = "Laila"; // هذا التغيير يظهر خارج الدالة
        }*/
        /* *3-	Write a c# Function that accept 4 parameters from user
              * and return result of summation and subtracting of two numbers*/
       public static void SumSub(int x, int y, out int sum, out int sub)
         {
             sum = x + y; 
             sub = x - y; 
         }
        /*4-	Write a program in C# Sharp to create a function to calculate
         * the sum of the individual digits of a given number.*/
         public static int SumOfDigits(int number)
          {
              int sum = 0;
              while (number != 0)
              {
                  sum += number % 10;  // أخذ الرقم الأخير
                  number /= 10;        // إزالة الرقم الأخير
              }
              return sum;
          }
        /*5-	Create a function named "IsPrime", which receives an integer number and 
         * returns true if it is prime, or false if it is not:*/
         public static bool IsPrime(int number)
         {
             if (number <= 1)
                 return false;

             for (int i = 2; i < number; i++) // جرب القسمة على كل الأرقام من 2 لـ number-1
             {
                 if (number % i == 0)
                     return false;
             }
             return true;
        /* 6-	Create a function named MinMaxArray, to return the minimum and maximum values 
        stored in an array, using reference parameters*/
          public static void MinMaxArray(int[] arrs, ref int TheMin, ref int TheMax)
          {

              TheMin = arrs[0];
              TheMax = arrs[0];


              for (int i = 1; i < arrs.Length; i++)
              {
                  if (arrs[i] < TheMin)
                      TheMin = arrs[i];

                  if (arrs[i] > TheMax)
                      TheMax = arrs[i];
              }
          }
        /*7-	Create an iterative (non-recursive) function to calculate the factorial 
         * of the number specified as parameter*/
         public static int Factorial(int number)
         {
             int result = 1;

             for (int i = 1; i <= number; i++)
             {
                 result *= i; // result = result * i
             }

             return result;
         }
        /*8-	Create a function named "ChangeChar" to modify a letter
         * in a certain position (0 based) of a string, replacing it with a different letter*/
         public static string ChangeChar(string input, int position, char newChar)
         {
             // نحول النص لمصفوفة حروف
             char[] chars = input.ToCharArray();

             // لو البوزيشن صحيح
             if (position >= 0 && position < chars.Length)
             {
                 chars[position] = newChar; // نعدل الحرف
             }

             // نرجع النص بعد التعديل
             return new string(chars);
         }
       



        static void Main(string[] args)
             {
             int num = 50;//الأصل بتاعي
             TheChange(num);
             Console.WriteLine(num);//50

            int num = 500;
            TheChange(ref num);
            Console.WriteLine(num);
            /*/////////////////////////////////*/
            Console.WriteLine("قبل ModifyByValue: " + person1.Name);
            ModifyByValue(person1);
            Console.WriteLine("بعد ModifyByValue: " + person1.Name); // Ali

            Person person2 = new Person();
            person2.Name = "Hassan";

            Console.WriteLine("قبل ModifyByReference: " + person2.Name);
            ModifyByReference(ref person2);
            Console.WriteLine("بعد ModifyByReference: " + person2.Name); // Laila*/
            /*//الشرح
            ولاً: ما الفرق بين النوع المرجعي والنوع القيمي؟
            الأنواع المرجعية (Reference Types) مثل: class, object, string, arrays
            → يتم تخزين المرجع (المؤشر إلى المكان في الذاكرة) في المتغير، وليس القيمة نفسها.

            الأنواع القيمية (Value Types) مثل: int, double, bool, struct
            → يتم تخزين القيمة مباشرة في المتغير.

            ✴️ تمرير نوع مرجعي "بالقيمة" (By Value)
            عند تمرير كائن (Reference Type) بالقيمة، فإن المرجع نفسه يُنسخ.
            أي أنك لا تنسخ الكائن، بل تنسخ المؤشر إليه.
            لكن لو غيّرت المحتوى داخل الكائن، فسينعكس التغيير. أما لو حاولت تغيير المرجع نفسه (أي جعله يشير إلى كائن جديد)، فلن يؤثر ذلك خارج الدالة.

            ✴️ تمرير نوع مرجعي "بالمرجع" (By Reference)
            عند التمرير باستخدام ref أو out، يتم تمرير نفس المرجع، وليس نسخة منه.
            بالتالي، يمكنك تغيير محتوى الكائن، وأيضًا تغيير المرجع نفسه ليشير إلى كائن جديد.
            /////////////////////////////////////////////////////////*/
            Console.Write("ادخل الرقم الأول: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("ادخل الرقم الثاني: ");
            int b = int.Parse(Console.ReadLine());

            // استدعاء الدالة وتمرير المتغيرين الإضافيين out
            SumSub(a, b, out int resultSum, out int resultSub);

            Console.WriteLine("ناتج الجمع = " + resultSum);
            Console.WriteLine("ناتج الطرح = " + resultSub);

             Console.Write("Enter a number: ");
             int.TryParse(Console.ReadLine(), out int input);

             int result = SumOfDigits(input);
             Console.WriteLine("The sum of the digits is: " + result);
             Console.Write("enter number: ");
             int.TryParse(Console.ReadLine(), out int num);

             bool result = IsPrime(num);

             if (result)
                 Console.WriteLine(num + " هو عدد أولي");
             else
                 Console.WriteLine(num + " ليس عدد أولي");
         }
             int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };

              int result1 = 0;
              int result2 = 0; 

              // استدعاء الدالة
              MinMaxArray(numbers, ref result1, ref result2);

              Console.WriteLine("Minimum = " + result1);
              Console.WriteLine("Maximum = " + result2);*/
             Console.Write("Enter a number: ");
             int.TryParse(Console.ReadLine(), out int num);

             int fact = Factorial(num);

             Console.WriteLine($"{num}! = {fact}");
             Console.Write("Enter a word: ");
              string text = Console.ReadLine();

              Console.Write("Enter position to change (0-based): ");
              int.TryParse(Console.ReadLine(), out int pos);

              Console.Write("Enter new character: ");
              char newChar = Console.ReadKey().KeyChar;

              Console.WriteLine();

              string result = ChangeChar(text, pos, newChar);

              Console.WriteLine("Modified string: " + result);*/
            /*9- Write a program in C# Sharp to find the sum of all elements of the array.*/
              int[] numbers = { 1, 2, 3, 4, 5 };

            int sum = 0;

            // نلف على كل العناصر ونجمعها
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i]; // sum = sum + numbers[i]
            }

            Console.WriteLine("Sum of array elements = " + sum);
            /*10- Write a program in C# Sharp to merge two arrays of the same size 
             * sorted in ascending order.*/
            int[] arr1 = { 1, 3, 5, 7 };
            int[] arr2 = { 2, 4, 6, 8 };

            // مصفوفة جديدة حجمها مجموع الاثنين
            int[] merged = new int[arr1.Length + arr2.Length];

            // ننسخ arr1
            for (int i = 0; i < arr1.Length; i++)
            {
                merged[i] = arr1[i];
            }

            // ننسخ arr2 بعد arr1
            for (int i = 0; i < arr2.Length; i++)
            {
                merged[arr1.Length + i] = arr2[i];
            }

            // نرتب المصفوفة
            Array.Sort(merged);

            // نطبع الناتج
            Console.WriteLine("Merged and Sorted Array:");
            foreach (int num in merged)
            {
                Console.Write(num + " ");
            }
            /*11- Write a program in C# Sharp to count the frequency of each element of an array.*/
            int[] arr = { 1, 2, 2, 3 };

            Console.WriteLine("Frequency of each element:");

            for (int i = 0; i < arr.Length; i++)
            {
                int count = 0;

                // نعد كام مرة الرقم ده موجود في المصفوفة كلها
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                        count++;
                }

                Console.WriteLine(arr[i] + " occurs " + count + " times");
            }
            /*12- Write a program in C# Sharp to find maximum and minimum element in an array*/

            int[] numbers = { 5, 3, 9, 1, 7 };

            int min = numbers[0];
            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                    min = numbers[i];

                if (numbers[i] > max)
                    max = numbers[i];
            }

            Console.WriteLine("Minimum element = " + min);
            Console.WriteLine("Maximum element = " + max);
            /*13- Write a program in C# Sharp to find the second largest element in an array.*/

            int[] numbers = { 5, 9, 3, 7, 9, 1 };

            int max = numbers[0];
            int secondMax = int.MinValue;

            
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                    max = numbers[i];
            }

            // نلاقي أكبر رقم أقل من max
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > secondMax && numbers[i] < max)
                    secondMax = numbers[i];
            }

            Console.WriteLine("Second largest element = " + secondMax);
            /*15- Given a list of space separated words, reverse the order of the words.

                Input: this is a test		Output: test a is this
                Input: all your base		Output: base your all
                Input: Word			Output: Word
                Note : 
                Check the Split Function (Member in String Class) Output will be a Single Console.WriteLine Statement
                */
            Console.Write("Enter a sentence: ");
            string input = Console.ReadLine();

            // نفصل الكلمات بمسافة
            string[] words = input.Split(' ');

            // نقلب ترتيب الكلمات
            Array.Reverse(words);

            // نرجعهم لجملة واحدة
            Console.WriteLine(string.Join(" ", words));
            /**/
            Console.Write("Enter number of rows: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Enter number of columns: ");
            int cols = int.Parse(Console.ReadLine());

            int[,] array1 = new int[rows, cols];
            int[,] array2 = new int[rows, cols];

            // إدخال القيم للمصفوفة الأولى
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Enter element [{i},{j}]: ");
                    array1[i, j] = int.Parse(Console.ReadLine());
                }
            }

            // نسخ القيم للمصفوفة الثانية
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array2[i, j] = array1[i, j];
                }
            }

            // طباعة المصفوفة الثانية
            Console.WriteLine("\nSecond array:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(array2[i, j] + "\t");
                }
                Console.WriteLine();
            }

            /**/
            int[] arr = { 1, 2, 3, 4, 5 };

            Console.WriteLine("Array in reverse order:");

            // نلف من آخر عنصر لأول
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }






        }
    }
}
