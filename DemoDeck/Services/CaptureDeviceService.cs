using Windows.Devices.Enumeration;

namespace DemoDeck.Services
{
    public class CaptureDeviceService : ICaptureDeviceService
    {
        public Task<List<string>> GetCamerasAsync()
        {
            return GetNamesAsync(DeviceClass.VideoCapture);
        }

        public Task<List<string>> GetMicrophonesAsync()
        {
            return GetNamesAsync(DeviceClass.AudioCapture);
        }

        private static async Task<List<string>> GetNamesAsync(DeviceClass deviceClass)
        {
            DeviceInformationCollection devices = await DeviceInformation.FindAllAsync(deviceClass);
            return devices.Where(d => d.IsEnabled).Select(d => d.Name).Distinct().Order().ToList();
        }
    }
}
