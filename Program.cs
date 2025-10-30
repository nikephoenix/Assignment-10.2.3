/*Write a program in C# Sharp to find a string that starts and ends with a specific character.
Test Data :
The cities are : 'ROME','LONDON','NAIROBI','CALIFORNIA','ZURICH','NEW DELHI','AMSTERDAM','ABU DHABI','PARIS'
Input starting character for the string : A
Input ending character for the string : M
Expected Output :
The city starting with A and ending with M is : AMSTERDAM*/

using System;
using System.Linq;

public class FindCityWithLinq
{
    public static void Main()
    {
        string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };

        Console.Write("Input starting character for the string: ");
        string startingCharacter = Console.ReadLine().ToUpper();

        Console.Write("Input ending character for the string: ");
        string endingCharacter = Console.ReadLine().ToUpper();

        string foundCity = cities
            .FirstOrDefault(city => city.StartsWith(startingCharacter) && city.EndsWith(endingCharacter));

        if (foundCity != null)
        {
            Console.WriteLine($"The city starting with {startingCharacter} and ending with {endingCharacter} is: {foundCity}");
        }
        else
        {
            Console.WriteLine($"No city found starting with {startingCharacter} and ending with {endingCharacter}.");
        }


    }
}