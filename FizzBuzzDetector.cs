using System;

namespace akvelon
{
    /// <summary>
    /// Detects FizzBuzz occurrences in a string.
    /// </summary>
    public class FizzBuzzDetector
    {
        /// <summary>
        /// Processes input string and returns result with output string and coincidence count.
        /// </summary>
        public OverlappingResult getOverlappings(string input)
        {
            if (input == null)
            {
                return new OverlappingResult();
            }

            // Note: the upper bound (100) is not enforced here because the example
            // from the task description exceeds 100 chars (105 with line breaks).
            if (input.Length < 7)
            {
                return new OverlappingResult();
            }

            string output = "";
            int wordNumber = 0;
            int count = 0;
            int i = 0;

            while (i < input.Length)
            {
                char currentChar = input[i];

                if (IsWordChar(currentChar))
                {
                    string word = "";
                    while (i < input.Length && IsWordChar(input[i]))
                    {
                        word += input[i];
                        i++;
                    }

                    wordNumber++;

                    if (wordNumber % 15 == 0)
                    {
                        output += "FizzBuzz";
                        count++;
                    }
                    else if (wordNumber % 3 == 0)
                    {
                        output += "Fizz";
                        count++;
                    }
                    else if (wordNumber % 5 == 0)
                    {
                        output += "Buzz";
                        count++;
                    }
                    else
                    {
                        output += word;   
                    }
                }
                else
                {
                    output += currentChar; 
                    i++;
                }
            }

            OverlappingResult result = new OverlappingResult();
            result.strOutput = output;
            result.Count = count;
            return result;
        }

        /// <summary>
        /// Checks whether the character is a letter/number.
        /// </summary>
        private bool IsWordChar(char c)
        {
            if (c >= 'a' && c <= 'z') return true;
            if (c >= 'A' && c <= 'Z') return true;
            if (c >= '0' && c <= '9') return true;
            if (c == '\'') return true;
            return false;
        }
    }
}