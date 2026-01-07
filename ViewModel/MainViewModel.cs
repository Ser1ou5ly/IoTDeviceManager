using IoTDeviceManagement.Command;
using IoTDeviceManagement.Model;
using IoTDeviceManagement.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace IoTDeviceManagement.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        public ObservableCollection<Device> Devices { get; set; }
        public ObservableCollection<LogEntry> Logs { get; set; }

        private string _inputName;
        public string inputName
        {
            get => _inputName;
            set { _inputName = value; OnPropertyChanged(); }
        }

        private string _inputType;
        public string inputType
        {
            get => _inputType;
            set { _inputType = value; OnPropertyChanged(); }
        }

        private Device _selectedDevice;
        public Device? SelectedDevice
        {
            get => _selectedDevice;
            set
            {
                _selectedDevice = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();

                if (_selectedDevice != null)
                {
                    inputName = _selectedDevice.Name;
                    inputType = _selectedDevice.Type;
                }
            }
        }

        public ICommand addDeviceCommand { get; }
        public ICommand deleteDeviceCommand { get; }
        public ICommand toggleStatusCommand { get; }
        public ICommand updateDeviceCommand { get; }

        private readonly DeviceSimulatorService _simulator;

        public MainViewModel()
        {
            Devices = new ObservableCollection<Device>()
            {
                new Device { Name = "Temp Sensor A", Type = "Sensor", Status = "Online", LatestValue = 24.5 },
                new Device { Name = "Pressure Meter B", Type = "Gauge", Status = "Offline", LatestValue = 0}
            };

            Logs = new ObservableCollection<LogEntry>();

            addDeviceCommand = new RelayCommand(executeAddDevice);
            deleteDeviceCommand = new RelayCommand(executeDeleteDevice, canExecuteOnSelected);
            toggleStatusCommand = new RelayCommand(executeToggleStatus, canExecuteOnSelected);
            updateDeviceCommand = new RelayCommand(executeUpdateDevice, canExecuteOnSelected);

            _simulator = new DeviceSimulatorService(Devices, AddLog);
            _simulator.Start();

            AddLog("System", "Application Started");
        }

        private bool canExecuteOnSelected(object parameter)
        {
            return SelectedDevice != null; 
        }

        private void executeAddDevice(object obj)
        {
            DeviceDialog dialog = new DeviceDialog();

            dialog.Owner = Application.Current.MainWindow;

            if (dialog.ShowDialog() == true)
            {
                string name = string.IsNullOrWhiteSpace(dialog.DeviceName) ? $"New Device" : dialog.DeviceName;
                string type = string.IsNullOrWhiteSpace(dialog.DeviceType) ? "Generic" : dialog.DeviceType;

                var newDevice = new Device
                {
                    Name = name,
                    Type = type,
                    Status = "Offline",
                    LatestValue = 0
                };

                Devices.Add(newDevice);
                AddLog("Add", $"Device {name} is created");
            }
        }

        private void executeDeleteDevice(object parameter)
        {
            if (SelectedDevice != null)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Are you sure you want to delete {SelectedDevice.Name}?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var name = SelectedDevice.Name;
                    Devices.Remove(SelectedDevice);
                    AddLog("Delete", $"Device: {name} removed");

                    SelectedDevice = null;
                }
            }
        }


        private void executeToggleStatus(object parameter)
        {
            if (SelectedDevice != null)
            {
                SelectedDevice.Status = SelectedDevice.Status == "Online" ? "Offline" : "Online";
                AddLog("ToggleStatus", $"Device: {SelectedDevice.Name} is now {SelectedDevice.Status}");
            }
        }

        private void executeUpdateDevice(object parameter)
        {
            if (SelectedDevice != null)
            {
                DeviceDialog dialog = new DeviceDialog();
                dialog.Owner = Application.Current.MainWindow;
                dialog.DeviceName = SelectedDevice.Name;
                dialog.DeviceType = SelectedDevice.Type;

                if (dialog.ShowDialog() == true)
                {
                    SelectedDevice.Name = dialog.DeviceName;
                    SelectedDevice.Type = dialog.DeviceType;
                    SelectedDevice.LastUpdated = DateTime.Now;
                    AddLog("Update", $"Device: {SelectedDevice.Name} updated: \nName='{SelectedDevice.Name}', Type='{SelectedDevice.Type}'");
                }                
            }
        }

        private void AddLog(string action, string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Logs.Insert(0, new LogEntry
                {
                    TimeStamp = DateTime.Now,
                    Action = action,
                    Message = message
                });
            });
        }

    }
}
