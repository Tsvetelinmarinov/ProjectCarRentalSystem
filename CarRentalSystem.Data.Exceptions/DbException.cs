namespace CarRentalSystem.Data.Exceptions
{
    /// <summary>
    /// Represents error that occur in Database layer.
    /// </summary>
    /// <param name="error">The error message that explains the exception.</param>
    public class DbException(string? error = null) : Exception(error)
    {
        /// <summary>
        ///  Throws a <see cref="DbException"/> with the specified error message.
        /// </summary>
        /// <param name="errorMessage">The error message, or <c>Something went wrong!</c> when <c>null</c>.</param>
        /// <exception cref="DbException">
        ///  Always thrown with the specified error message or the default message when <paramref name="errorMessage"/>
        ///  is <c>null</c>.
        /// </exception>
        public static void Throw(string errorMessage)
            => throw new DbException(errorMessage ?? "Something went wrong!");
    }
}