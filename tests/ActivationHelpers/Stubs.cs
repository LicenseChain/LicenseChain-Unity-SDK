namespace UnityEngine
{
    public static class SystemInfo
    {
        public static string deviceUniqueIdentifier => "activation-helper-check";
    }

    public static class Application
    {
        public static RuntimePlatform platform => RuntimePlatform.LinuxEditor;
    }

    public enum RuntimePlatform
    {
        LinuxEditor
    }
}

namespace LicenseChain.Unity
{
    public class LicenseChainConfig
    {
        public string ApiKey = "";
        public string BaseUrl = "https://api.licensechain.app/v1";
        public int Timeout = 30000;
        public string UserAgent = "LicenseChain-Unity-SDK/1.0.0";
    }
}
