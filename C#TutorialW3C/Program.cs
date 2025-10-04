
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;
using System.Runtime.Intrinsics.X86;
using Microsoft.VisualBasic;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Runtime.ConstrainedExecution;
using static System.Net.Mime.MediaTypeNames;
using System.Net.NetworkInformation;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");

        // C# Output
        // To output values or print text in C#, you can use the WriteLine() method:
        Console.WriteLine("================== C# Output ==================");
        Console.WriteLine("Hello World!");
        Console.WriteLine("I am Learning C#");
        Console.WriteLine("It is awesome!");

        // C# Comments
        Console.WriteLine("================== C# Comments ==================");

        // Single-line Comments

        /* Single - line comments start with two forward slashes(//).

           Any text between // and the end of the line is ignored by C# (will not be executed).

           This example uses a single-line comment before a line of code:
        */

        // This is a comment
        Console.WriteLine("Hello World!");

        // Multi-line Comments

        /*
        Multi-line comments start with "/*" and ends with "* /"

        Any text between "/*" and "* /" will be ignored by C#.

        This example uses a multi-line comment (a comment block) to explain the code:
       */

        /* The code below will print the words Hello World
        to the screen, and it is amazing */
        Console.WriteLine("Hello World!");


        // C# Variables
        Console.WriteLine("================== C# Variables ==================");

        /* In C#, there are different types of variables (defined with different keywords), for example:

            int - stores integers (whole numbers), without decimals, such as 123 or -123
            double - stores floating point numbers, with decimals, such as 19.99 or -19.99
            char - stores single characters, such as 'a' or 'B'. Char values are surrounded by single quotes
            string - stores text, such as "Hello World". String values are surrounded by double quotes
            bool - stores values with two states: true or false
        */

        // Declaring (Creating) Variables
        // type variableName = value;

        // example :

        string name = "John";
        Console.WriteLine(name);

        int myNum = 15;
        Console.WriteLine(myNum);

        int myNum1;
        myNum1 = 15;
        Console.WriteLine(myNum1);

        int myNum2 = 5;
        double myDoubleNum = 5.99D;
        char myLetter = 'D';
        bool myBool = true;
        string myText = "Hello";

        Console.WriteLine(myNum2);
        Console.WriteLine(myDoubleNum);
        Console.WriteLine(myLetter);
        Console.WriteLine(myBool);
        Console.WriteLine(myText);


        // C# Constants
        Console.WriteLine("================== C# Constants ==================");

        //This will declare the variable as "constant", which means unchangeable and read-only:
        const int myNum3 = 15;
        //myNum3 = 20; // error
        Console.WriteLine(myNum3);


        // C# Display Variables
        Console.WriteLine("================== C# Display Variables ==================");

        // The WriteLine() method is often used to display variable values to the console window. To combine both text and a variable, use the +character:

        string nameDisplay = "John";
        Console.WriteLine("Hello " + nameDisplay);

        string firstName = "John ";
        string lastName = "Doe";
        string fullName = firstName + lastName;
        Console.WriteLine(fullName);


        // For numeric values, the + character works as a mathematical operator (notice that we use int (integer) variables here):
        int x = 5;
        int y = 6;
        Console.WriteLine(x + y); // Print the value of x + y

        // C# Multiple Variables
        Console.WriteLine("================== C# Multiple Variables ==================");

        // To declare more than one variable of the same type, use a comma-separated list:

        int x1 = 5, y1 = 6, z1 = 50;
        Console.WriteLine(x1 + y1 + z1);

        // You can also assign the same value to multiple variables in one line:

        int x2, y2, z2;
        x2 = y2 = z2 = 50;
        Console.WriteLine(x2 + y2 + z2);

        // C# Identifiers
        Console.WriteLine("================== C# Identifiers ==================");
        // It is recommended to use descriptive names in order to create understandable and maintainable code:

        // Good
        int minutesPerHour = 60;
        Console.WriteLine(minutesPerHour);

        // OK, but not so easy to understand what m actually is
        int m = 60;
        Console.WriteLine(m);

        /* The general rules for naming variables are:

            Names can contain letters, digits and the underscore character (_)
            Names must begin with a letter or underscore
            Names should start with a lowercase letter, and cannot contain whitespace
            Names are case-sensitive ("myVar" and "myvar" are different variables)
            Reserved words (like C# keywords, such as int or double) cannot be used as names
        */


        // C# Data Types
        Console.WriteLine("================== C# Data Types ==================");

        // As explained in the variables chapter, a variable in C# must be a specified data type:

        int myNum4 = 5;               // Integer (whole number)
        double myDoubleNum4 = 5.99D;  // Floating point number
        char myLetter4 = 'D';         // Character
        bool myBool4 = true;          // Boolean
        string myText4 = "Hello";     // String

        Console.WriteLine(myNum4);
        Console.WriteLine(myDoubleNum4);
        Console.WriteLine(myLetter4);
        Console.WriteLine(myBool4);
        Console.WriteLine(myText4);


        /*
        Data Type   Size Description
            int     4 bytes Stores whole numbers from - 2,147,483,648 to 2,147,483,647
            long    8 bytes Stores whole numbers from - 9,223,372,036,854,775,808 to 9,223,372,036,854,775,807
            float   4 bytes Stores fractional numbers. Sufficient for storing 6 to 7 decimal digits
            double  8 bytes Stores fractional numbers.Sufficient for storing 15 decimal digits
            bool    1 byte  Stores true or false values
            char    2 bytes Stores a single character / letter, surrounded by single quotes
            string  2 bytes per character   Stores a sequence of characters, surrounded by double quotes
        */

        // C# Type Casting
        Console.WriteLine("================== C# Type Casting ==================");

        /* In C#, there are two types of casting:
         
            * Implicit Casting (automatically) - converting a smaller type to a larger type size
              char -> int -> long -> float -> double

            * Explicit Casting (manually) - converting a larger type to a smaller size type
              double -> float -> long -> int -> char
         */

        // Implicit casting is done automatically when passing a smaller size type to a larger size type:

        int myInt = 9;
        double myDouble = myInt;       // Automatic casting: int to double

        Console.WriteLine(myInt);      // Outputs 9
        Console.WriteLine(myDouble);   // Outputs 9


        // Explicit casting must be done manually by placing the type in parentheses in front of the value:

        double myDouble1 = 9.78;
        int myInt1 = (int)myDouble;    // Manual casting: double to int

        Console.WriteLine(myDouble1);   // Outputs 9.78
        Console.WriteLine(myInt1);      // Outputs 9

        /* 
        Type Conversion Methods

            It is also possible to convert data types explicitly by using built-in methods, 
            such as Convert.ToBoolean, Convert.ToDouble, Convert.ToString, 
            Convert.ToInt32 (int) and Convert.ToInt64 (long):
        */

        int myInt2 = 10;
        double myDouble2 = 5.25;
        bool myBool2 = true;

        Console.WriteLine(Convert.ToString(myInt2));    // convert int to string
        Console.WriteLine(Convert.ToDouble(myInt2));    // convert int to double
        Console.WriteLine(Convert.ToInt32(myDouble2));  // convert double to int
        Console.WriteLine(Convert.ToString(myBool2));   // convert bool to string

        // C# User Input
        Console.WriteLine("================== C# User Input ==================");

        // Get User Input

        // Type your username and press enter
        Console.WriteLine("Enter username:");

        // Create a string variable and get user input from the keyboard and store it in the variable
        string userName = Console.ReadLine();

        // Print the value of the variable (userName), which will display the input value
        Console.WriteLine("Username is: " + userName);

        // User Input and Numbers

        Console.WriteLine("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Your age is: " + age);


        // C# Operators
        Console.WriteLine("================== C# Operators ==================");

        int sum1 = 100 + 50;        // 150 (100 + 50)
        int sum2 = sum1 + 250;      // 400 (150 + 250)
        int sum3 = sum2 + sum2;     // 800 (400 + 400)

        Console.WriteLine(sum1);
        Console.WriteLine(sum2);
        Console.WriteLine(sum3);

        // Arithmetic Operators

        /* 
           |Operator 	|Name 	        |Description 	                         |Example 	 |
           |------------|---------------|----------------------------------------|-----------|
           |   	 +      | Addition      | Adds together two values               | x + y     |
           |  	 -      | Subtraction   | Subtracts one value from another       | x - y     |
           |   	 *      | Multiplication| Multiplies two values                  | x * y     |
           |     /	    | Division      | Divides one value by another           | x / y     |
           |     %	    | Modulus       | Returns the division remainder         | x % y     |
           |    ++	    | Increment     | Increases the value of a variable by 1 | x++       |
           -----------------------------------------------------------------------------------
        */


        // C# Assignment Operators
        Console.WriteLine("================== C# Assignment Operators ==================");

        int x3 = 10;
        x3 += 5;

        Console.WriteLine(x3);

        // A list of all assignment operators:

        /* 
           | Operator 	| Example 	    | Same As 	    |
           |------------|---------------|---------------|
           |   	 =      | x = 5         | x = 5         |
           |  	 +=     | x += 3        | x = x + 3     |
           |   	 -=     | x -= 3        | x = x - 3     |
           |     *=	    | x *= 3        | x = x * 3     |
           |     /=	    | x /= 3        | x = x / 3     |
           |     %=	    | x %= 3        | x = x % 3     |
           |     &=     | x &= 3        | x = x & 3     |
           |     |=     | x |= 3        | x = x | 3     |
           |     ^=     | x ^= 3        | x = x ^ 3     |
           |     >>=    | x >>= 3       | x = x >> 3    |
           |     <<=    | x <<= 3       | x = x << 3    |
           ----------------------------------------------
        */

        // C# Comparison Operators
        Console.WriteLine("================== C# Comparison Operators ==================");

        // In the following example, we use the greater than operator (>) to find out if 5 is greater than 3:

        int x4 = 5;
        int y4 = 3;
        Console.WriteLine(x4 > y4); // returns True because 5 is greater than 3

        // A list of all comparison operators:

        /* 
           | Operator 	| Name 	                    | Example 	|
           |------------|---------------------------|-----------|
           |   	 ==     | Equal to                  | x == y    |
           |  	 !=     | Not equal                 | x != y    |
           |   	 >      | Greater than              | x > y     |
           |     <	    | Less than                 | x < y     |
           |     >=	    | Greater than or equal to  | x >= y    |
           |     <=	    | Less than or equal to     | x <= y    |
           ------------------------------------------------------
        */

        // C# Logical Operators
        Console.WriteLine("================== C# Logical Operators ==================");

        // As with comparison operators, you can also test for True or False values with logical operators.

        // Logical operators are used to determine the logic between variables or values:

        /* 
           |Operator 	|Name 	        |Description 	                                          |Example 	           |
           |------------|---------------|---------------------------------------------------------|--------------------|
           |   	 &&     | Logical and   | Returns True if both statements are true                | x < 5 &&  x < 10   |
           |  	 ||     | Logical or    | Returns True if one of the statements is true           | x < 5 || x < 4     |
           |   	 !      | Logical not   | Reverse the result, returns False if the result is true | !(x < 5 && x < 10) |
           -------------------------------------------------------------------------------------------------------------
        */

        // C# Math
        Console.WriteLine("================== C# Math ==================");

        // Math.Max(x, y)
        // The Math.Max(x,y) method can be used to find the highest value of x and y:

        Console.WriteLine(Math.Max(5, 10));

        // Math.Min(x,y)
        // The Math.Min(x,y) method can be used to find the lowest value of of x and y:

        Console.WriteLine(Math.Min(5, 10));

        // Math.Sqrt(x)
        // The Math.Sqrt(x) method returns the square root of x:

        Console.WriteLine(Math.Sqrt(64));

        // Math.Abs(x)
        // The Math.Abs(x) method returns the absolute (positive) value of x:

        Console.WriteLine(Math.Abs(-4.7));

        // Math.Round()
        // Math.Round() rounds a number to the nearest whole number:

        Console.WriteLine(Math.Round(9.99));

        // C# Strings
        Console.WriteLine("================== C# Strings ==================");

        // A string variable contains a collection of characters surrounded by double quotes:

        string greeting = "Hello";
        Console.WriteLine(greeting);

        // String Length
        // For example, the length of a string can be found with the Length property:

        string txt = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        Console.WriteLine("The length of the txt string is: " + txt.Length);

        // Other Methods
        /* 
         There are many string methods available, for example ToUpper() and ToLower(), which returns a copy of the string converted to uppercase or lowercase:
        */

        string txt1 = "Hello World";
        Console.WriteLine(txt1.ToUpper());   // Outputs "HELLO WORLD"
        Console.WriteLine(txt1.ToLower());   // Outputs "hello world"

        // C# String Concatenation
        Console.WriteLine("================== C# String Concatenation ==================");

        // The + operator can be used between strings to combine them. This is called concatenation:

        string firstName1 = "John ";
        string lastName1 = "Doe";
        string name1 = firstName1 + lastName1;
        Console.WriteLine(name1);

        // You can also use the string.Concat() method to concatenate two strings:

        string firstName2 = "John ";
        string lastName2 = "Doe";
        string name2 = string.Concat(firstName2, lastName2);
        Console.WriteLine(name2);

        /*
        WARNING!

        C# uses the + operator for both addition and concatenation.

        Remember: Numbers are added. Strings are concatenated. 
         */

        int x5 = 10;
        int y5 = 20;
        int z = x5 + y5;  // z will be 30 (an integer/number)
        Console.WriteLine(z);

        // If you add two strings, the result will be a string concatenation:

        string x6 = "10";
        string y6 = "20";
        string z3 = x6 + y6;  // z3 will be 1020 (a string)
        Console.WriteLine(z3);

        // C# String Interpolation
        Console.WriteLine("================== C# String Interpolation ==================");

        /*
            Another option of string concatenation, is string interpolation, which substitutes values of variables into placeholders in a string. Note that you do not have to worry about spaces, like with concatenation:
         */

        string firstName3 = "John";
        string lastName3 = "Doe";
        string name3 = $"My full name is: {firstName3} {lastName3}";
        Console.WriteLine(name3);

        // C# Access Strings
        Console.WriteLine("================== C# Access Strings ==================");

        /*
            You can access the characters in a string by referring to its index number inside square brackets [].

            This example prints the first character in myString:
         */

        string myString = "Hello";
        Console.WriteLine(myString[0]);  // Outputs "H"

        // Note: String indexes start with 0: [0] is the first character. [1] is the second character, etc.

        // You can also find the index position of a specific character in a string, by using the IndexOf() method:

        string myString1 = "Hello";
        Console.WriteLine(myString1.IndexOf("e"));  // Outputs "1"

        /*
            Another useful method is Substring(), which extracts the characters from a string, starting from the specified character position/index, and returns a new string. 
            This method is often used together with IndexOf() to get the specific character position:
         */

        // Full name
        string name4 = "John Doe";

        // Location of the letter D
        int charPos = name4.IndexOf("D");

        // Get last name
        string lastName4 = name4.Substring(charPos);

        // Print the result
        Console.WriteLine(lastName4);

        // C# Special Characters
        Console.WriteLine("================== C# Special Characters ==================");

        // Because strings must be written within quotes, C# will misunderstand this string, and generate an error:

        // string txt = "We are the so-called "Vikings" from the north."; // Error

        /*
            The solution to avoid this problem, is to use the backslash escape character.

            The backslash (\) escape character turns special characters into string characters: 
         */

        /* 
           | Escape character 	| Result   | Description 	|
           |--------------------|----------|----------------|
           |   	 \'             | '        | Single quote   |
           |  	 \"             | "        | Double quote   |
           |   	 \\             | \        | Backslash      |
           --------------------------------------------------
        */

        // The sequence \"  inserts a double quote in a string:

        string txt2 = "We are the so-called \"Vikings\" from the north.";
        Console.WriteLine(txt2);

        // The sequence \'  inserts a single quote in a string:

        string txt3 = "It\'s alright.";
        Console.WriteLine(txt3);

        // The sequence \\  inserts a single backslash in a string:

        string txt4 = "The character \\ is called backslash.";
        Console.WriteLine(txt4);


        // Other useful escape characters in C# are:
        /* 
            | Code 	| Result   | 
            |------------------|
            |  \n   | New Line | 
            |  \t   | Tab      | 
            |  \b   | Backspace| 
            --------------------
         */

        // C# Booleans
        Console.WriteLine("================== C# Booleans ==================");

        // A boolean type is declared with the bool keyword and can only take the values true or false:

        bool isCSharpFun = true;
        bool isFishTasty = false;
        Console.WriteLine(isCSharpFun);   // Outputs True
        Console.WriteLine(isFishTasty);   // Outputs False


        // Boolean Expression
        // A Boolean expression returns a boolean value: True or False, by comparing values/variables.
        // For example, you can use a comparison operator, such as the greater than (>) operator to find out if an expression (or a variable) is true:

        int x7 = 10;
        int y7 = 9;
        Console.WriteLine(x7 > y7); // returns True, because 10 is higher than 9

        int myAge = 25;
        int votingAge = 18;
        Console.WriteLine(myAge >= votingAge);

        // Or even easier:

        Console.WriteLine(10 > 9); // returns True, because 10 is higher than 9


        int myAge1 = 25;
        int votingAge1 = 18;

        if (myAge1 >= votingAge1)
        {
            Console.WriteLine("Old enough to vote!");
        }
        else
        {
            Console.WriteLine("Not old enough to vote.");
        }

        // C# If ... Else
        Console.WriteLine("================== C# If ... Else ==================");

        /*
         C# Conditions and If Statements

            You already know that C# supports familiar comparison conditions from mathematics, such as:

                - Less than: a < b
                - Less than or equal to: a <= b
                - Greater than: a > b
                - Greater than or equal to: a >= b
                - Equal to a == b
                - Not Equal to: a != b

            You can use these conditions to perform different actions for different decisions.

            C# has the following conditional statements:

                - Use if to specify a block of code to be executed, if a specified condition is true
                - Use else to specify a block of code to be executed, if the same condition is false
                - Use else if to specify a new condition to test, if the first condition is false
                - Use switch to specify many alternative blocks of code to be executed
         */

        // Note that if is in lowercase letters. Uppercase letters (If or IF) will generate an error.

        // In the example below, we test two values to find out if 20 is greater than 18.If the condition is True, print some text:

        if (20 > 18)
        {
            Console.WriteLine("20 is greater than 18");
        }

        // We can also test variables:

        int x8 = 20;
        int y8 = 18;
        if (x8 > y8)
        {
            Console.WriteLine("x8 is greater than y8");
        }


        // C# The else Statement
        Console.WriteLine("================== C# The else Statement ==================");

        // Use the else statement to specify a block of code to be executed if the condition is False.

        int time = 20;
        if (time < 18)
        {
            Console.WriteLine("Good day.");
        }
        else
        {
            Console.WriteLine("Good evening.");
        }
        // Outputs "Good evening."

        // C# The else if Statement
        Console.WriteLine("================== C# The else if Statement ==================");

        // Use the else if statement to specify a new condition if the first condition is False.

        int time1 = 22;
        if (time1 < 10)
        {
            Console.WriteLine("Good morning.");
        }
        else if (time1 < 20)
        {
            Console.WriteLine("Good day.");
        }
        else
        {
            Console.WriteLine("Good evening.");
        }
        // Outputs "Good evening."

        // C# Short Hand If...Else
        Console.WriteLine("================== C# Short Hand If...Else ==================");

        /*
            There is also a short-hand if else, which is known as the ternary operator because it consists of three operands. 
            It can be used to replace multiple lines of code with a single line. It is often used to replace simple if else statements:
         */

        // Syntax
        // variable = (condition) ? expressionTrue :  expressionFalse;

        // Instead of writing:

        int time2 = 20;
        if (time2 < 18)
        {
            Console.WriteLine("Good day.");
        }
        else
        {
            Console.WriteLine("Good evening.");
        }

        // You can simply write:

        int time3 = 20;
        string result = (time3 < 18) ? "Good day." : "Good evening.";
        Console.WriteLine(result);

        // C# Switch
        Console.WriteLine("================== C# Switch ==================");

        // Use the switch statement to select one of many code blocks to be executed.

        // Syntax
        /*
            switch(expression) 
            {
              case x:
                // code block
                break;
              case y:
                // code block
                break;
              default:
                // code block
                break;
            }

          This is how it works:

            The switch expression is evaluated once
            The value of the expression is compared with the values of each case
            If there is a match, the associated block of code is executed
            The break and default keywords will be described later in this chapter

         */

        int day = 4;
        switch (day)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;
        }
        // Outputs "Thursday" (day 4)

        // A break can save a lot of execution time because it "ignores" the execution of all the rest of the code in the switch block.

        // The default keyword is optional and specifies some code to run if there is no case match:

        int day1 = 4;
        switch (day1)
        {
            case 6:
                Console.WriteLine("Today is Saturday.");
                break;
            case 7:
                Console.WriteLine("Today is Sunday.");
                break;
            default:
                Console.WriteLine("Looking forward to the Weekend.");
                break;
        }
        // Outputs "Looking forward to the Weekend."

        // C# While Loop
        Console.WriteLine("================== C# While Loop ==================");

        /*
            Loops

                Loops can execute a block of code as long as a specified condition is reached.

                Loops are handy because they save time, reduce errors, and they make code more readable.

            C# While Loop

                The while loop loops through a block of code as long as a specified condition is True:

            In the example below, the code in the loop will run, over and over again, as long as a variable (i) is less than 5:
         */

        int i = 0;
        while (i < 5)
        {
            Console.WriteLine(i);
            i++;
        }

        // Note: Do not forget to increase the variable used in the condition, otherwise the loop will never end!

        /*
            The Do/While Loop

            The do/while loop is a variant of the while loop. This loop will execute the code block once, before checking if the condition is true, then it will repeat the loop as long as the condition is true.
         */

        int j = 0;
        do
        {
            Console.WriteLine(j);
            j++;
        }
        while (j < 5);

    }
}
