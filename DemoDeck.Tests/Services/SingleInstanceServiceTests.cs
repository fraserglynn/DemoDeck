using DemoDeck.Services;

namespace DemoDeck.Tests.Services
{
    public class SingleInstanceServiceTests
    {
        private readonly string _name = $"DemoDeck.Tests.{Guid.NewGuid():N}";

        [Fact]
        public void TryStart_AllowsOneCopyAndTellsItAboutOthers()
        {
            using (SingleInstanceService first = new SingleInstanceService(_name))
            using (SingleInstanceService second = new SingleInstanceService(_name))
            using (AutoResetEvent openedAgain = new AutoResetEvent(false))
            {
                first.OpenedAgain += (_, _) => openedAgain.Set();

                Assert.True(first.TryStart(0));
                Assert.False(second.TryStart(0));
                Assert.True(openedAgain.WaitOne(5000));

                Assert.False(second.TryStart(0));
                Assert.True(openedAgain.WaitOne(5000));
            }
        }

        [Fact]
        public async Task TryStart_WaitsForACopyThatIsClosing()
        {
            SingleInstanceService first = new SingleInstanceService(_name);
            using (SingleInstanceService second = new SingleInstanceService(_name))
            {
                Assert.True(first.TryStart(0));
                Task<bool> start = Task.Run(() => second.TryStart(5000));
                await Task.Delay(200);
                Assert.False(start.IsCompleted);

                first.Dispose();

                Assert.True(await start);
            }
        }
    }
}
