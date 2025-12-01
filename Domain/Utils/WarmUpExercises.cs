namespace LibDomain.Utils
{
    public static class WarmUpExercises
    {
        /// <summary>
        /// Checks if a book ID is a power of 2
        /// </summary>
        /// <param name="id">some int book id</param>
        /// <returns></returns>
        public static bool IsPowerOfTwo(int id)
        {
            if (id <= 0) return false;
            return (id & (id - 1)) == 0;
        }

        /// <summary>
        /// Reverse a book title
        /// </summary>
        /// <param name="title">the title of the book</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static string ReverseTitle(string title)
        {
            if (title == null) throw new ArgumentNullException(nameof(title));
            var chars = title.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        /// <summary>
        /// Generate book title replicas
        /// </summary>
        /// <param name="title"></param>
        /// <param name="count">count of the replicas</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static string RepeatTitle(string title, int count)
        {
            if (title == null) throw new ArgumentNullException(nameof(title));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            return string.Concat(Enumerable.Repeat(title, count));
        }

        /// <summary>
        /// List odd-numbered book IDs 0..100
        /// </summary>
        /// <returns></returns>
        public static IReadOnlyList<int> GetOddBookIds0to100()
        {
            return Enumerable.Range(0, 101)
                .Where(i => i % 2 == 1)
                .ToList();
        }
    }
}
