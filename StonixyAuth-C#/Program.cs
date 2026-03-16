using System;
using System.Windows.Forms;

namespace Stonixy
{
    static class Program
    {
        // GET THESE FROM YOUR DASHBOARD SETTINGS
        const string LOCAL_VERSION = "1.0";
        const string API_BASE = "https://stonixyauth.qzz.io";
        const string APP_ID = "YOUR_APPLICATION_ID";
        const string APP_SECRET = "YOUR_APPLICATION_SECRET";
        const string APP_NAME = "YOUR_APPLICATION_NAME";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // 1. INITIALIZE SDK
            AuthClient.Init(API_BASE, APP_ID, APP_SECRET, APP_NAME);
            
            // 2. VERSION CHECK AT STARTUP
            var appDetails = AuthClient.App.CheckApp().GetAwaiter().GetResult();
            
            if (!appDetails.success || appDetails.app.version != LOCAL_VERSION)
            {
                string serverVer = appDetails.app?.version ?? "Unknown";
                string error = !string.IsNullOrEmpty(appDetails.error) ? $"\nError: {appDetails.error}" : "";
                
                MessageBox.Show($"Version mismatch or connection failed!\n\nLocal: {LOCAL_VERSION}\nServer: {serverVer}{error}\n\nThe application will now exit.", 
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit application
            }
            
            Application.Run(new SAuthLoginForm());
        }
    }
}
