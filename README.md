# StonixyAuth C# WinForms Example

A professional, asynchronous authentication implementation for .NET Windows Forms applications. This example demonstrates how to integrate license verification, version checking, and secure user sessions using the StonixyAuth API.

## ✨ Features
- **Async/Await Infrastructure**: Non-blocking UI operations for a smooth user experience.
- **Designer Optimized**: Follows standard Windows Forms patterns with separate `.cs` and `.Designer.cs` files, fully compatible with the Visual Studio Visual Designer.
- **Security First**: HWID locking, secure session management, and version enforcement.
- **Dynamic Dashboard**: Access server-side variables and user metadata post-login.

## 🚀 Getting Started

### Prerequisites
- .NET Framework 4.7.2+ or .NET 6.0+
- Visual Studio 2019/2022

### Installation
1. Open the project in Visual Studio.
2. Install the **Newtonsoft.Json** NuGet package:
   ```bash
   dotnet add package Newtonsoft.Json
   ```
   *Or via NuGet Manager: Right-click Project > Manage NuGet Packages > Search "Newtonsoft.Json" > Install.*

### Configuration
Open `Program.cs` and update the constants with your application details from the Stonixy Dashboard:

```csharp
const string API_BASE = "https://stonixyauth.qzz.io";
const string APP_ID = "YOUR_ID"; // Found in Settings
const string APP_SECRET = "YOUR_SECRET"; // Found in Settings
const string APP_NAME = "YOUR_NAME";
```

## 📁 Project Structure

- **`Program.cs`**: The application entry point. Handles SDK initialization and the startup version check.
- **`StonixyAuth.cs`**: The core SDK logic. Contains networking, JSON parsing models, and the `AuthClient` singleton.
- **`SAuthLoginForm.cs`**: The main login interface.
- **`SAuthRegisterForm.cs`**: Secondary form for new account creation.
- **`SAuthMainDashboard.cs`**: The post-authentication view showing user details and server variables.

## 🛠 Usage Snippets

### Core Initialization
```csharp
AuthClient.Init(BASE_URL, APP_ID, SECRET, NAME);
```

### Basic Login
```csharp
var result = await AuthClient.App.Login(username, password);
if (result.success) {
    // Navigate to dashboard
}
```

### Fetching Server Variables
```csharp
// Variables are automatically loaded during login
foreach (var variable in result.variables) {
    Console.WriteLine($"{variable.Key}: {variable.Value}");
}
```

## ⚖️ License
This SDK is provided as-is for integration with the StonixyAuth platform. Feel free to modify the UI components to match your application's branding.
