using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.IO;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main()
    {

        #region Q1
        //A) The code repeatedly concatenates strings which creates a new string in memory each time
        //    because strings in C# are immutable and this results in 5000 new string objects
        //    causing high memory allocation and slow performance.

        //B)
        StringBuilder productIds = new StringBuilder();
        for (int i = 1; i <= 5000; i++)
        {
            productIds.Append("PROD-").Append(i).Append(", ");
        }

        string productList = productIds.ToString();


        //C)
        var watch1= System.Diagnostics.Stopwatch.StartNew();
        string productLists = "";
        for (int i = 1; i <= 5000; i++)
        {
            productList += "PROD-" + i + ", ";
        }
        watch1.Stop();

        var watch2= System.Diagnostics.Stopwatch.StartNew();
        StringBuilder sb = new StringBuilder();
        for (int i = 1; i <= 5000; i++)
        {
            sb.Append("PROD-").Append(i).Append(", ");
        }
        string result = sb.ToString();
        watch2.Stop();



        #endregion


        #region Q2

        int age = 3;
        int day = 4;
        string student = "yes";

        int Price = 0;
        if (age < 5) Price = 0;
        else if (age <= 12) Price = 30;
        else if (age <= 59) Price = 50;
        else Price= 25;

        int total = Price;

        if (Price > 0 && (day == 6 || day == 7))
        {
            total += 10;
        }

        if (student == "yes")
        {
            total = (int)(total * 0.8);
        }

        Console.WriteLine($"Final price: {total}");

        #endregion


        #region Q3
        //A)
        string fileExtension =".pdf";
        string fileType;

        switch (fileExtension)
        {
            case ".pdf":
                fileType= "PDF Document";
                break;

            case ".docx" or ".doc":
                fileType= "Word Document";
                break;

            case ".xlsx" or ".xls":
                fileType= "Excel Spreadsheet";
                break;

            case ".jpg" or ".png" or ".gif":
                fileType = "Image file";
                break;

            default:
                fileType = "Unknown file type";
                break;
        }

        //B)
        //string fileExtension = ".pdf";

        //string fileType = fileExtension switch
        //{
        //    ".pdf" => "PDF Document",

        //    ".docx" or ".doc" => "Word Document",

        //    ".xlsx" or ".xls" => "Excel Spreadsheet",

        //    ".jpg" or ".png" or ".gif" => "Image file",

        //    _ => "Unknown file type"
        //};

        Console.WriteLine(fileType);


        #endregion


        #region Q4
        int temperature = 35;
        string weatherAdvice;

        weatherAdvice = temperature < 0 ? "Freezing! Stay indoors." :
                        temperature < 15 ? "Cold. Wear a jacket." :
                        temperature < 25 ? "Pleasant weather." :
                        temperature < 35 ? "Warm. Stay hydrated." :
                        "Hot! Avoid sun exposure.";

        //B)
        //Use if-else:When we have many conditions and for complex logic
        //Use ternary: For simple yes or no choice and for short one line decisions
        #endregion


        #region Q5
        int maxAttempts = 5;
        int attempts = 0;
        bool isValid = false;

        do
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();
            attempts++;

            bool hasMinLength = password.Length >= 8;
            bool hasUppercase = false;
            bool hasDigit = false;
            bool hasNoSpaces = true;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    hasUppercase = true;
                if (char.IsDigit(c))
                    hasDigit = true;
                if (c == ' ')
                    hasNoSpaces = false;
            }

            isValid = hasMinLength && hasUppercase && hasDigit && hasNoSpaces;

            if (!isValid)
            {
                Console.WriteLine("Invalid password!");
                if (!hasMinLength)
                    Console.WriteLine("Minimum 8 characters required");
                if (!hasUppercase)
                    Console.WriteLine("At least one uppercase letter required");
                if (!hasDigit)
                    Console.WriteLine("At least one digit required");
                if (!hasNoSpaces)
                    Console.WriteLine("No spaces allowed");

                Console.WriteLine($"Attempts remaining: {maxAttempts - attempts}");

                if (attempts >= maxAttempts)
                {
                    Console.WriteLine("Account locked , Too many failed attempts.");
                    return;
                }
            }
        } while (!isValid);

        Console.WriteLine("\nPassword accepted!");

        #endregion


        #region Q6

        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

        // (a)
        foreach (int score in scores)
        {
            if (score < 50)
            {
                Console.Write(score + " ");
            }
        }
        Console.WriteLine("\n");

        // (b)
        bool found = false;
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] > 90)
            {
                found = true;
                break;
            }
        }
        if (!found)
        {
            Console.WriteLine("No score above 90 found.");
        }
        Console.WriteLine();

        // (c) 
        int sum = 0;
        int validCount = 0;

        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] >= 40)
            {
                sum += scores[i];
                validCount++;
            }
        }

        if (validCount > 0)
        {
            double average = (double)sum / validCount;
            Console.WriteLine($"Sum: {sum}, Valid scores: {validCount}");
            Console.WriteLine($"Class average: {average}");
        }
        else
        {
            Console.WriteLine("No valid scores to calculate average.");
        }
        Console.WriteLine();

        // (d)
        int countA = 0, countB = 0, countC = 0, countD = 0, countF = 0;

        foreach (int score in scores)
        {
            if (score >= 90 && score <= 100)
                countA++;
            else if (score >= 80 && score <= 89)
                countB++;
            else if (score >= 70 && score <= 79)
                countC++;
            else if (score >= 60 && score <= 69)
                countD++;
            else if (score < 60)
                countF++;
        }

        Console.WriteLine($"A (90-100):  {countA}");
        Console.WriteLine($"B (80-89):   {countB}");
        Console.WriteLine($"C (70-79):   {countC}");
        Console.WriteLine($"D (60-69):   {countD}");
        Console.WriteLine($"F (Below 60): {countF}");
    }
    #endregion

}