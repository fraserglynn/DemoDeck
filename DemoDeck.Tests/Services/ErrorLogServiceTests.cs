using DemoDeck.Services;
using System.IO;

namespace DemoDeck.Tests.Services
{
    public class ErrorLogServiceTests : IDisposable
    {
        private readonly string _folder = Directory.CreateTempSubdirectory("DemoDeck.Tests").FullName;
        private readonly string _path;
        private readonly ErrorLogService _errorLog;

        public ErrorLogServiceTests()
        {
            _path = Path.Combine(_folder, "DemoDeck.log");
            _errorLog = new ErrorLogService(_path);
        }

        public void Dispose()
        {
            Directory.Delete(_folder, true);
        }

        [Fact]
        public void Write_AddsToTheLog()
        {
            _errorLog.Write(new IOException("first"));
            _errorLog.Write(new IOException("second"));

            string log = File.ReadAllText(_path);
            Assert.Contains("first", log);
            Assert.Contains("second", log);
        }

        [Fact]
        public void Write_StartsAgainWhenTheLogIsFull()
        {
            File.WriteAllText(_path, new string('x', 1024 * 1024 + 1));

            _errorLog.Write(new IOException("latest"));

            string log = File.ReadAllText(_path);
            Assert.Contains("latest", log);
            Assert.DoesNotContain("xxx", log);
        }

        [Fact]
        public void Write_CarriesOnWhenTheLogCannotBeWritten()
        {
            using (File.Open(_path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                _errorLog.Write(new IOException("lost"));
            }

            Assert.Empty(File.ReadAllText(_path));
        }
    }
}
