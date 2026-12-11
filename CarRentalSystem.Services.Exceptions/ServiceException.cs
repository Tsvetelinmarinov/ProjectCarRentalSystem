namespace CarRentalSystem.Services.Exceptions
{
    /// <summary>
    /// Represents exception that is thrown by the service layer.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public class ServiceException(string? message = null) : Exception(message)
    {
        /// <summary>
        /// Throws a service exception with the specified error message.
        /// </summary>
        /// <param name="errorMessage">The error message to include in the exception.</param>
        /// <exception cref="ServiceException">
        ///  Always thrown. The exception message is <paramref name="errorMessage"/> when provided; otherwise, "Something
        ///  went wrong!".
        /// </exception>
        public static void Throw(string errorMessage)
            => throw new ServiceException(errorMessage ?? "Something went wrong!");
    }
}