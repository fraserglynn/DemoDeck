using DemoDeck.Services;

namespace DemoDeck.Tests.Services
{
    public class TestCaptureDeviceService : ICaptureDeviceService
    {
        public List<string> Cameras { get; } = new List<string>();
        public List<string> Microphones { get; } = new List<string>();

        public Task<List<string>> GetCamerasAsync()
        {
            return Task.FromResult(Cameras.ToList());
        }

        public Task<List<string>> GetMicrophonesAsync()
        {
            return Task.FromResult(Microphones.ToList());
        }
    }
}
