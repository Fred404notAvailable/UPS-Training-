using System;
using System.Linq; // Required for LINQ's .Count() method

static class StringExtensions
{
    public static int CountSentences(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        string[] sentences = text.Split(
            new char[] { '.', '?', '!' }, 
            StringSplitOptions.RemoveEmptyEntries
        );

        return sentences.Length;
    }
    public static int CountVowels(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        string vowels = "aeiouAEIOU";
        return text.Count(c => vowels.Contains(c));
    }
}

class Program
{
    static void Main()
    {
        string name = @"The walls look plastic and the whole room is round. Starkwhite light comes from ceiling- mounted LED lights.
There are two more hammock-like beds mounted to the walls,
each with their own patient. We are arranged in a triangle and the
roof- mounted Arms of Harassment are in the center of the ceiling.
I guess they take care of all three of us. I can’t see much of my
compatriots— they’ve sunken into their bedding like I had.
There’s no door. Just a ladder on the wall leading to  a hatch? It’s
round and has a wheel-handle in the center. Yeah, it’s got to be some
kind of hatch. Like on a submarine. Maybe the three of us have a contagious disease? Maybe this is an airtight quarantine room? There are
small vents here and there on the wall and I feel a little airflow. It
could be a controlled environment.";

        int sentenceCount = name.CountSentences();
        int vowelCount = name.CountVowels(); 

        Console.WriteLine("Sentence Count: " + sentenceCount);
        Console.WriteLine("Vowel Count: " + vowelCount);
    }
} 