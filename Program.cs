using Demo.Enums;
using Helper;

namespace Demo
{
    class Program
    {
        #region Functions CONT

        #region UDF - Passing By Out

        public static bool GetPrice(string title , out int price)
        {
            if (title == "C#")
            {
                price = 100;
                return true;
            }
            price = 0;
            return false;
        }

        #endregion

        #region UDF - Optional Parameters

        // Parameter Course -> Optional
        public static void Display(string name  , int Grade, string course = "C#")
        {
            Console.WriteLine($"Student Name : {name}\tCourse : {course}");
        }

        #endregion

        #region UDF - Params Keyword

        public static void PrintNames(params string[] names)
        {
            foreach(string name in names)
                Console.WriteLine(name);
        }

        #endregion

        #endregion
        static void Main(string[] args)
        {
            #region Functions CONT

            #region UDF - Passing By Out

            //GetPrice("C#", out int BookPrice);
            //Console.WriteLine(BookPrice);


            #endregion

            #region UDF - Optional Parameters

            //Display("Hossam", "C#");
            //Display("Mai");
            //Display("Sql", "Ahmed");
            ////Display(10, "Ali", "C#");
            //// Named Parameters
            //Display(Grade: 10, course: "Java", name: "Mohamed");

            // Optional Parameter Must Came to The Last Parameters in The Method

            #endregion

            #region UDF - Params Keyword

            // Parameters Must Be The Same Datatype of The Method

            //string[] EmployeeNames = { "Ali", "Mai", "Mohamed", "Aya", "Menna", "Reda", "Ahmed" };


            //PrintNames("Ali" , "Mai" , "Mohamed");
            //Console.WriteLine();
            //PrintNames("Aya" , "Menna" , "Ali");

            //PrintNames(1, 2, 3);

            #endregion

            #endregion

            #region Class Library

            //int a = 5; 
            //int b = 10;

            //MathOperation.Add(a , b);

            #endregion

            #region Access Modifiers

            //AccessModifiers Test = new AccessModifiers();

            ////Test.Id = 10; // Private
            ////Test.Password = 000; // Internal
            ////Test.Email = ""; // Public

            //MathOperation MO = new MathOperation();

            //MO.Id = 1; // Accessible Inside Class MathOperation.Helper ONLY
            //MO.Name = ""; // Accessible Inside Project 'Helper' ONLY
            //MO.Salary = 200; // Public

            #endregion

            #region User Defined Datatypes

            #region Intro
            //Student S1 = new Student();
            //S1.Id = 1;
            //S1.Name = "Ahmed";
            //S1.SSN = "102030"; 
            #endregion

            #region Namespace

            // You Can Write Inside Namespace -> [Class - Struct - Enum - Interface]
            // Access Modifiers Allowed Inside Namespace -> Public , Internal
            // Default Access Modifiers For Members Inside Namespace -> Internal
            // Default Access Modifiers For Namespace -> Cannot Have Access Modifier

            #endregion

            #region Class

            /*
             * You Can Write Inside Class :
             *      - Attributes    - Indexers
             *      - Methods       - CTOR
             *      - NestedTypes   - Constants
             *      - Properties    - Events
             *      
             * What is Access Modifiers You Can Use Inside Class ? All of Them
             *      - Private       - Public
             *      - Internal      - Protected
             *      - Protected Internal    - Private Protected
             *      
             * What is Default Access Modifier For Members Inside Class ?
             *      - Private
             * What is Default Access Modifier For Class Itself ? 
             *      - Internal
             * 
             */



            #endregion

            #region Struct

            /*
             * What U Can Write Inside Struct ? 'Same as Class'
             *      - Attributes    - Indexers
             *      - Methods       - CTOR
             *      - NestedTypes   - Constants
             *      - Properties    - Events
             *      
             * Access Modifiers Allowed Inside Struct ?
             *      - Public    - Internal      - Private
             *      
             * @@@@@@ Struct Cannot Support Inheritance @@@@@@
             * 
             * Default Access Modifiers For Members Inside Struct -> Private
             * Default Access Modifiers For Struct -> internal
             */

            #endregion

            #region Interface - IO

            /*
             * What You Can Write Inside Interface ?
             *      - Method Signature
             *      - Property Signature
             *      - Events
             *      - Default Method [New Feature C# 8.0]
             *      - Static Members [New Feature C# 8.0]
             *      - Abstract Member[New Feature C# 11.0]
             *      
             * Access Modifiers Allowed Inside Interface ?
             *      - Public
             *      - Internal
             *      - Private
             *      - Protected
             *      
             * Default Access Modifiers For Members Inside IO -> Public
             * Default Access Modifiers For IO -> Internal
             * 
             */

            #endregion

            #region Enum

            /*
             * KING
             * 
             * What U Can Write Inside Enum ?
             *      - Named Constants -> Values
             *      
             *      - Enum Cannot Have Access Modifiers For Members
             *      - Default Access Modifiers For Enum Itself -> Internal
             */

            #endregion

            #endregion

            #region Enum Example

            //Student S1 = new Student();

            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.WriteLine("====== Enter Your Data ======");
            //Console.WriteLine("-----------------------------");
            //Console.ResetColor();
            //bool isParsed;

            //int id;
            //do
            //{
            //    Console.Write("Enter Your ID (Numbers Only) : "); 
            //    isParsed = int.TryParse(Console.ReadLine(), out id); 
            //} while (!isParsed);
            //S1.Id = id; // Assign Id For Student

            //Console.Write("Student Name : ");
            //S1.Name = Console.ReadLine() ?? "No Name Found";

            //// Gender
            //Gender StdGender;
            //do
            //{
            //    Console.Write("Gender (1 for Male , 2 for Female) : ");
            //    isParsed = Enum.TryParse<Gender>(Console.ReadLine(), out StdGender);
            //} while (!isParsed || !Enum.IsDefined<Gender>(StdGender));
            //S1.Gender = StdGender;

            //// Grade
            //Grade StdGrade;
            //do
            //{
            //    Console.Write("Grade [A,B,C,D,E,F] : ");
            //    isParsed = Enum.TryParse<Grade>(Console.ReadLine(), out StdGrade);
            //} while (!isParsed || !Enum.IsDefined<Grade>(StdGrade));
            //S1.Grade = StdGrade;

            //Console.Clear();

            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.WriteLine($"Hello {S1.Name} [{S1.Gender}],\nWelcome to Route Academy\nYour Grade in Course C# is {S1.Grade}");




            #endregion
        }
    }
}
