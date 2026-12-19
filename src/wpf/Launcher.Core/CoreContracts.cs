namespace unlockfps_nc.Service
{
    public interface IUserFeedback
    {
        void ShowError(string message);
        void ShowInfo(string message);
    }

    public static class CoreLog
    {
        public static Action<string>? ErrorSink { get; set; }

        public static void Error(string message)
        {
            ErrorSink?.Invoke(message);
        }
    }
}
