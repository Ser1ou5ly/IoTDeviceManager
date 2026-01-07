using IoTDeviceManagement.Model;
using System.Collections.ObjectModel;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IoTDeviceManagement.Services
{
    public class DeviceSimulatorService
    {
        private readonly Timer _timer;
        private readonly ObservableCollection<Device> _devices;
        private readonly Action<string, string> _logAction;
        private readonly Random _random = new Random();

        public DeviceSimulatorService(ObservableCollection<Device> devices, Action<string, string> logAction)
        {
            _devices = devices;
            _logAction = logAction;

            _timer = new Timer(3000);
            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = true;
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            foreach (var device in _devices.Where(d => d.Status == "Online"))
            {
                try
                {
                    double newValue = StimulateDeviceCommunication(device);

                    device.LatestValue = newValue;
                    device.LastUpdated = DateTime.Now;
                    _logAction("Update", $"Device: {device.Name} updated: \nValue = '{device.LatestValue}'");
                }
                catch (TimeoutException ex)
                {
                    device.Status = "Offline";
                    _logAction("Error", $"Connection Timeout for {device.Name}: \n{ex.Message}");
                }
                catch (Exception ex)
                {
                    device.Status = "Offline";
                    _logAction("Error", $"Critical Failure communicating with {device.Name}: \n{ex.Message}");
                }
            }
        }

        private double StimulateDeviceCommunication(Device device)
        {
            // Stimulate 10% random failure 
            if (_random.Next(0,10) > 8)
            {
                throw new TimeoutException("Device did not respond within time");
            }
            
            return Math.Round(_random.NextDouble() * 100, 2);
        }
    }
}
