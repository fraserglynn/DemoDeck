namespace DemoDeck.Services
{
    /// <summary>
    /// Finds the cameras and microphones connected to this computer.
    /// </summary>
    public interface ICaptureDeviceService
    {
        /// <summary>
        /// Gets the name of each camera.
        /// </summary>
        Task<List<string>> GetCamerasAsync();

        /// <summary>
        /// Gets the name of each microphone.
        /// </summary>
        Task<List<string>> GetMicrophonesAsync();
    }
}
