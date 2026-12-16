using System;
using Xunit;
using akvelon;

namespace akvelon.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        [Fact]
        public void Example_FromTask_ReturnsCount9()
        {
            string input =
                "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";

            var result = _detector.getOverlappings(input);

            Assert.Equal(9, result.Count);
            Assert.Contains("FizzBuzz", result.strOutput);
        }

        [Fact]
        public void NullInput_ReturnsEmptyResult()
        {
            var result = _detector.getOverlappings(null);

            Assert.Equal(0, result.Count);
        }
    }
}