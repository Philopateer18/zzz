using System.ComponentModel;
using static Adv_Assignment.Utilities;

namespace Adv_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Session 1

            #region Example 01
            // Q1: What is a generic class? Why use generics?
            // string كتابه الكود بيشتغل مع اي نوع بيانات بدل ما تكرار لكل نوع يعني بدل ما تكتب كود انتجار و  للكود  لل
            // (Code Reusability) إعادة استخدام الكود  / Type Safety / Performance /  Casting مش محتاج 


            #endregion

            #region EX02
            //Q2: Write a generic class Container<T> with Add and Get methods.
            //Container<int> intContainer = new Container<int>();
            //intContainer.Add(100);
            //Console.WriteLine(intContainer.Get()); // 100

            //Container<string> stringContainer = new Container<string>();
            //stringContainer.Add("Hello");
            //Console.WriteLine(stringContainer.Get()); // Hello

            #endregion

            #region Ex03
            // Q3:What are multiple type parameters? Write Pair<TKey, TValue>
            //Pair<int, string> pair1 = new Pair<int, string>(1, "Ahmed");
            //Console.WriteLine(pair1); // 1 : Ahmed

            #endregion

            #region EX04
            //int x = 10, y = 20;  //ex1
            //Console.WriteLine($"Before Swap -> X : {x} , Y : {y}");
            //Utilities.Swap(ref x, ref y);
            //Console.WriteLine($"After Swap -> X : {x} , Y : {y}");
            #endregion

            #region EX05
            //int[] numbers = { 3, 4, 5, 1, 8, 4, 8, 2, 3, 5 };
            //Utilities.FindMaxValue(numbers);
            #endregion

            #region EX06
            //  Interface بتستخدم Parameter Type (زي T) بدل نوع ثابت
            // إعادة استخدام الكود مع أنواع مختلفة - تنظيم الكود - 
            #endregion

            #region EX07
            // Value type    لازم يكون   T علشان نحدد إن النوع  Generic  بنحطه علي   (Constraint)هو شرط  الـ 
            //ValueContainer<int> c1 = new ValueContainer<int>(10);
            //c1.Print(); // 10

            //ValueContainer<double> c2 = new ValueContainer<double>(3.14);
            //c2.Print(); // 3.14
            #endregion

            #region EX08
            // Reference type    لازم يكون   T علشان نحدد إن النوع  Generic هو شرط بنحطه علي  الـ 
            //ReferenceContainer<string> c1 = new ReferenceContainer<string>("Hello");
            //c1.Print(); // Hello
            #endregion

            #region EX09

            //Factory<Student> factory = new Factory<Student>();
            //Student s = factory.Create();

            //Console.WriteLine(s.Name);

            #endregion

            #region EX10
            // هو شرط بنحطه على الـ Generic علشان نقول إن النوع T لازم يرث من كلاس معين (Base Class)
            #endregion

            #region Ex11
            // Q11: What is the base class constraint? Write an example.


            //Dog dog = new Dog { Name = "Rex" };

            //AnimalHandler<Dog> handler = new AnimalHandler<Dog>();
            //handler.Show(dog);

            #endregion

            #region EX12
            //     وتكتبهم ورا بعض مفصولين  where  باستخدام   Generic تقدر تضيف أكتر من شرط على ال 
            //Manager<Person> manager = new Manager<Person>();
            //Person p = manager.CreateAndPrint();
            #endregion

            #region EX13
            //  من غير ما تعرف هو إيه. T بترجّع القيمة الافتراضية لأي نوع    
            #endregion

            #region EX 15
            //  (Base Type)  بدل النوع الأساسي   (Derived Type )  معناها إنك تقدر تستخدم نوع مشتق 
            //  (Output) لكن في اتجاه القراءة فقط.
            #endregion

            #region EX16
            // Q16: What is contravariance? Explain the 'in' keyword.
            // نفس الاجابه رقم 15 لكن في الداخل
            #endregion

            #region EX17
            // Q17: What is the difference between covariance and contravariance?
            // Covariance (out) → بيرجع (Output)
            // Contravariance (in) → يستقبل (Input)
            #endregion

            #region EX18
            //Q18: How do static members work in generic types?
            //    خاصة بيها مش بيشاركوا نفس القيمة  static variables   كل واحدة فيهم ليها    
            // GenericClass<int>
            // GenericClass<string>

            #endregion

            #region EX19
            //public class DerivedClass<T> : BaseClass<T>
            // {
            // }

            //public class IntClass : BaseClass<int>
            // {
            // }
            #endregion






            #endregion

            #region Session 3 

            #region Exercise 1: Student Grade Manager

            //List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //Console.WriteLine("Grades: " + string.Join(", ", grades));
            //Console.WriteLine(grades.Count);
            //Console.WriteLine(grades.First());
            //Console.WriteLine(grades.Last());

            //grades.Sort();
            //Console.WriteLine("Sorted: " + string.Join(", ", grades));

            //int firstAbove90 = grades.FirstOrDefault(g => g > 90);
            //Console.WriteLine(firstAbove90);

            //var failing = grades.Where(g => g < 75).ToList();
            //Console.WriteLine("Failing (<75): " + string.Join(", ", failing));


            // 6- Remove failing grades
            //grades.RemoveAll(g => g < 75);
            //Console.WriteLine("After Remove: " + string.Join(", ", grades));

            // 7- Check if any grade equals 100
            //bool has100 = grades.Any(g => g == 100);
            //Console.WriteLine("Has 100: " + has100);

            // 8- Convert to List<string>
            //List<string> gradeStrings = grades
            //    .Select(g => $"Grade: {g}")
            //    .ToList();

            //Console.WriteLine("String List:");
            //foreach (var item in gradeStrings)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Exercise 2: Leaderboard

            //SortedList<int , string> leaderboard = new()
            //{
            //    [500] = "Ahmed",
            //    [200] = "Sara",
            //    [800] = "Ali",
            //    [350] = "Mona"
            //};

            //foreach (var item in leaderboard)
            //{
            //    Console.WriteLine($"{item.Key} : {item.Value}");
            //}

            //Console.WriteLine($"First Keys: {leaderboard.Keys[0]}");
            //Console.WriteLine($"First Values: {leaderboard.Values[0]}");

            //Console.WriteLine(leaderboard.ContainsKey(500));

            //if (leaderboard.TryGetValue(999, out string player))
            //{
            //    Console.WriteLine(player);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            //leaderboard.Remove(200);
            //Console.WriteLine("After Remove:");
            //foreach (var item in leaderboard)
            //{
            //    Console.WriteLine($"{item.Key} : {item.Value}");
            //}


            #endregion


            #region Exercise 3: Phone Book

            //Dictionary<string, string> phoneBook = new()
            //{
            //    ["Ahmed"] = "01011111111",
            //    ["Ali"] = "01022222222",
            //    ["Mariam"] = "01033333333",
            //    ["Omar"] = "01044444444"
            //};

            //foreach (var item in phoneBook)
            //{
            //    Console.WriteLine($"{item.Key} - {item.Value}");
            //}


            //phoneBook["Sara"] = "01055555555"; 
            //phoneBook["Ahmed"] = "018888888888";

            //try
            //{
            //    phoneBook.Add("Ali", "00000000000");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}

            //Console.WriteLine("================================");

            //bool added = phoneBook.TryAdd("Ali", "00000000000");
            //Console.WriteLine($"TryAdd Success? {added}");

            //Console.WriteLine("================================");

            //if (phoneBook.ContainsKey("John"))
            //    Console.WriteLine(phoneBook["John"]);
            //else
            //    Console.WriteLine("John not found");

            //Console.WriteLine("Keys:");
            //Console.WriteLine(string.Join(", ", phoneBook.Keys));

            //Console.WriteLine("Values:");
            //Console.WriteLine(string.Join(", ", phoneBook.Values));








            #endregion


            #region Exercise 4: Unique Email Validator

            //HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");

            ////Console.WriteLine($"Count: {emails.Count}");

            ////foreach (var email in emails)
            ////{
            ////    Console.WriteLine(email);
            ////}

            //HashSet<int> setA = new() { 1, 2, 3, 4, 5 };
            //HashSet<int> setB = new() { 4, 5, 6, 7, 8 };


            //var union = new HashSet<int>(setA);
            //union.UnionWith(setB);
            //Console.WriteLine($"Union: {string.Join(", ", union)}");

            #endregion


            #region Exercise 5: Print Queue Simulator

            //Queue<string> printerQueue = new();

            //printerQueue.Enqueue("Report.pdf");
            //printerQueue.Enqueue("Invoice.pdf");
            //printerQueue.Enqueue("Letter.docx");
            //printerQueue.Enqueue("Resume.pdf");
            //printerQueue.Enqueue("Photo.jpg");

            //Console.WriteLine("Queue:");
            //Console.WriteLine(string.Join(", ", printerQueue));
            //Console.WriteLine($"Count: {printerQueue.Count}");

            //string nextDoc = printerQueue.Peek();
            //Console.WriteLine($"Next to print: {nextDoc}");


            //while (printerQueue.Count > 0)
            //{
            //    string doc = printerQueue.Dequeue();
            //    Console.WriteLine($"Printing: {doc}");
            //}

            //while (printerQueue.Count > 0)
            //{
            //    string doc = printerQueue.Dequeue();
            //    Console.WriteLine($"Printing: {doc}");
            //}

            #endregion


            #region Exercise 6: Browser History (Undo)

            //// 1️⃣ Create Stack
            //Stack<string> history = new();

            //// 2️⃣ Push URLs
            //history.Push("google.com");
            //history.Push("github.com");
            //history.Push("stackoverflow.com");
            //history.Push("youtube.com");
            //history.Push("claude.ai");

            //// 3️⃣ Peek (Current Page)
            //Console.WriteLine($"Current Page: {history.Peek()}");

            //Console.WriteLine("================================");

            //// 4️⃣ Back 3 times (Pop)
            //for (int i = 0; i < 3; i++)
            //{
            //    string leftPage = history.Pop();
            //    Console.WriteLine($"Back from: {leftPage}");
            //}

            //Console.WriteLine("================================");

            //// 5️⃣ Current page after back
            //Console.WriteLine($"Current Page Now: {history.Peek()}");

            //Console.WriteLine("================================");

            //// 6️⃣ Empty the stack
            //while (history.Count > 0)
            //{
            //    history.Pop();
            //}

            //// 7️⃣ TryPop on empty stack
            //bool result = history.TryPop(out string page);

            //Console.WriteLine($"TryPop Success? {result}");
            //Console.WriteLine($"Value: {page}");



            #endregion






            #endregion


        }
    }
}
