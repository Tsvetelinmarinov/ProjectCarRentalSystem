namespace CarRentalSystem.WebMVC.Exceptions
{
    public class WebMvcException : Exception
    {
        // The error message.
        private readonly string? _error;

        public WebMvcException(string? errorMessage = null) 
        {
            errorMessage ??= "Something went wrong!";
            this._error = errorMessage;
        }

        /// <summary>
        /// Throws a <see cref="WebMvcException"/> with the specified error message.
        /// </summary>
        /// <param name="errorMessage">The message that describes the error.</param>
        /// <exception cref="WebMvcException">Always thrown.</exception>
        public static void Throw(string errorMessage)
            => throw new WebMvcException(errorMessage);
    }
}