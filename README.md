# IoT Device Manager

A simplie Windows WPF desktop app that simulates basic IoT device management using MVVM pattern.

## a) Setup & Build Instructions
### **Prerequisites**
- .NET SDK **10.0 or higher**
- **Visual Studio 2026** (or later) with the **WPF Desktop Development** workload
- Operating System: **Windows 10 / 11**
1.  **Clone the Repository**:
    ```bash
    git clone [https://github.com/Ser1ou5ly/IoTDeviceManager.git](https://github.com/Ser1ou5ly/IoTDeviceManager.git)
    ```
2.  **Open Project**: Launch Visual Studio and open the `IoTDeviceManagement.sln` file.
3.  **Restore Packages**: Visual Studio should automatically restore necessary NuGet packages. If not, right-click the Solution and select **Restore NuGet Packages**.
4.  **Build and Run**: Set the startup project to `IoTDeviceManagement` and press **F5** or click the **Start** button to compile and launch the application.

## b) Summary of Completed Items
- **WPF Application Development**: Developed a desktop application using the **Windows Presentation Foundation (WPF)** framework.
- **MVVM Architectural Structure**: Utilised the **Model-View-ViewModel (MVVM)** pattern to ensure a clean separation of concerns, improving code maintainability and testability.
- **Real-time Dashboard**: Displays a live list of devices with auto-updating values.
- **Device Management**: Fully functional **Add**, **Update**, and **Delete** operations for managing device metadata.
- **Live Simulation**: Integrated `DeviceSimulatorService` that emulates real-time status changes and data fluctuations using a 3-second timer.
- **Status Control**: Capability to manually toggle device connectivity (Online/Offline) to test system behavior.
- **System Activity Logging**: A dedicated log panel that records all user actions and system events with high-precision timestamps.
- **Error Handling**: Logic to manage simulated "Connectivity Failures" and display appropriate visual states.



## c) Tools & Libraries Used

| Category | Tool / Technology | Purpose |
| :--- | :--- | :--- |
| **Framework** | .NET (WPF) | Used for building the desktop graphical user interface. |
| **Architecture** | MVVM Pattern | Ensures a clean separation between business logic and the UI. |
| **Language** | C# | Primary language for business logic and background services. |
| **Simulation** | `Random` | Emulates real-time telemetry and connectivity states using timer-based events. |
| **Data Binding** | `ObservableCollection` | Provides real-time, automatic UI updates when device data changes. |
| **Logic Control** | `RelayCommand` | Implements `Icommands` to handle user actions without blocking the UI. |
| **Threading** | `Dispatcher` | Safely updates UI elements from the background simulation thread. |
| **Styling** | XAML Styles | Custom templates and effects for a modern industrial dashboard look. |
| **IDE** | Visual Studio 2026 | Development and debugging. |
