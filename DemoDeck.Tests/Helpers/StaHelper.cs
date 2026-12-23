using System.Runtime.ExceptionServices;

namespace DemoDeck.Tests.Helpers
{
    public static class StaHelper
    {
        public static void Run(Action action)
        {
            Exception? failure = null;
            Thread thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception exception)
                {
                    failure = exception;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            if (failure != null)
            {
                ExceptionDispatchInfo.Throw(failure);
            }
        }
    }
}
