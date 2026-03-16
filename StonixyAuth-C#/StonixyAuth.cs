using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using Newtonsoft.Json;

namespace Stonixy
{
    public class AuthClient
    {
        private static readonly HttpClient client = new HttpClient();
        
        // Static Accessor
        public static AuthClient App { get; private set; }

        public static void Init(string baseUrl, string appId, string appSecret, string appName)
        {
            App = new AuthClient(baseUrl, appId, appSecret, appName);
        }

        private string _baseUrl;
        private string _appId;
        private string _appSecret;
        private string _appName;

        public Dictionary<string, string> Variables { get; private set; } = new Dictionary<string, string>();

        public AuthClient(string baseUrl, string appId, string appSecret, string appName)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _appId = appId;
            _appSecret = appSecret;
            _appName = appName;
        }

        public string GetVariable(string key, string defaultValue = "")
        {
            if (Variables != null && Variables.ContainsKey(key))
                return Variables[key];
            return defaultValue;
        }

        public async Task<AuthResponse> Login(string username, string password)
        {
            try
            {
                var payload = new
                {
                    appId = _appId,
                    appSecret = _appSecret,
                    username = username,
                    password = password,
                    hwid = GetHWID()
                };

                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{_baseUrl}/api/client/login", content);
                var responseString = await response.Content.ReadAsStringAsync();

                var authRes = JsonConvert.DeserializeObject<AuthResponse>(responseString);
                if (authRes.success)
                {
                    this.Variables = authRes.variables ?? new Dictionary<string, string>();
                }
                return authRes;
            }
            catch (Exception ex)
            {
                return new AuthResponse { success = false, error = ex.Message };
            }
        }

        public async Task<AuthResponse> Register(string username, string password, string licenseKey)
        {
            try
            {
                var payload = new
                {
                    appId = _appId,
                    appSecret = _appSecret,
                    username = username,
                    password = password,
                    licenseKey = licenseKey,
                    hwid = GetHWID()
                };

                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{_baseUrl}/api/client/register", content);
                var responseString = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<AuthResponse>(responseString);
            }
            catch (Exception ex)
            {
                return new AuthResponse { success = false, error = ex.Message };
            }
        }

        public async Task<AppDetailsResponse> CheckApp()
        {
            try
            {
                var response = await client.GetAsync($"{_baseUrl}/api/client/check?id={_appId}");
                var responseString = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<AppDetailsResponse>(responseString);
            }
            catch (Exception ex)
            {
                return new AppDetailsResponse { success = false, error = ex.Message };
            }
        }

        public string GetHWID()
        {
            try
            {
                // Use Windows SID (S-1-...) for a reliable and unique HWID
                return System.Security.Principal.WindowsIdentity.GetCurrent().User.Value;
            }
            catch
            {
                return "FALLBACK_HWID";
            }
        }
    }

    public class AuthResponse
    {
        public bool success { get; set; }
        public string token { get; set; }
        public string message { get; set; }
        public string error { get; set; }
        public UserInfo info { get; set; }
        public Dictionary<string, string> variables { get; set; }
    }

    public class UserInfo
    {
        public string username { get; set; }
        public string email { get; set; }
        public DateTime? expires_at { get; set; }
        public string hwid { get; set; }
        public string user_var { get; set; }
        public int level { get; set; } // Keep for compatibility if needed
    }

    public class AppDetailsResponse
    {
        public bool success { get; set; }
        public AppInfo app { get; set; }
        public string message { get; set; }
        public string error { get; set; }
    }

    public class AppInfo
    {
        public string id { get; set; }
        public string name { get; set; }
        public string version { get; set; }
        public bool hwid_lock { get; set; }
        public string status { get; set; }
    }
}
