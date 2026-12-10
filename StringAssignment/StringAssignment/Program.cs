using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        // Concatenate three strings
        string str1 = "My dog loves to drink water as soon as she wakes.";
        string str2 = "She loves to walk for excercise once she is done drinking.";
        string str3 = "My dog's  name is Luna.";

        string concatenated = str1 + " " + str2 + " " + str3;
        Console.WriteLine("Concatenated strings:");
        Console.WriteLine(concatenated);
        Console.WriteLine();

        // Convert a string to uppercase
        string original = "I love taking my family on camping trips";
        string uppercase = original.ToUpper();
        Console.WriteLine("Original string:");
        Console.WriteLine(original);
        Console.WriteLine("Uppercase string:");
        Console.WriteLine(uppercase);
        Console.WriteLine();

        // Create a StringBuilder and build a paragraph sentence by sentence
        StringBuilder paragraphBuilder = new StringBuilder();
        string[] sentences =
        {
            "The sun disappeared into the clouds.",
            "birds began to fly away and take cover from the coming storm.",
            "The wind began to roar through the trees.",
            "The rain began to fall."
        };

        foreach (string sentence in sentences)
        {
            paragraphBuilder.Append(sentence).Append(" ");
        }
        
        string finalParagraph = paragraphBuilder.ToString();
        Console.WriteLine("Paragraph built with StringBuilder:");
        Console.WriteLine(finalParagraph);

    }
}
