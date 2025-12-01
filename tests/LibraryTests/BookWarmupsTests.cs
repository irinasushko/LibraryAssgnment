namespace LibraryTests
{
    public class BookWarmupsTests
    {
        [Theory]
        [InlineData(1, true)]
        [InlineData(2, true)]
        [InlineData(3, false)]
        [InlineData(4, true)]
        [InlineData(0, false)]
        public void IsPowerOfTwo_Works(int value, bool expected)
        {
            var result = LibDomain.Utils.WarmUpExercises.IsPowerOfTwo(value);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ReverseTitle_Works()
        {
            var result = LibDomain.Utils.WarmUpExercises.ReverseTitle("Moby Dick");
            Assert.Equal("kciD yboM", result);
        }

        [Fact]
        public void RepeatTitle_Works()
        {
            var result = LibDomain.Utils.WarmUpExercises.RepeatTitle("Read", 3);
            Assert.Equal("ReadReadRead", result);
        }

        [Fact]
        public void GetOddBookIds0to100_ReturnsOnlyOdds()
        {
            var odds = LibDomain.Utils.WarmUpExercises.GetOddBookIds0to100();
            Assert.Equal(50, odds.Count);
            Assert.All(odds, id => Assert.True(id % 2 == 1));
        }
    }
}
