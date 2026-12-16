using System;
using System.Collections.Generic;
using System.Text;

namespace akvelon
{
    /// <summary>
    /// Represents the result of FizzBuzz processing.
    /// </summary>
    public class OverlappingResult
    {
        /// <summary>
        /// Output string with replaced words.
        /// </summary>
        public string? strOutput { get; set; }

        /// <summary>
        /// Number of coincidences (Fizz, Buzz, FizzBuzz).
        /// </summary>
        public int Count { get; set; }
    }
}
