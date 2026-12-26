namespace DemoDeck.Services
{
    /// <summary>
    /// Keeps a record of unexpected errors.
    /// </summary>
    public interface IErrorLogService
    {
        /// <summary>
        /// Adds an error to the log.
        /// </summary>
        void Write(Exception exception);
    }
}
