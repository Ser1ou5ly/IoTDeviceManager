using IoTDeviceManagement.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceManagement.Model
{
    public class Device : BaseViewModel
    {
        public string _name;
        public string _status;
        public string _type;
        public double _latestValue;
        public DateTime? _lastUpdated;

        public string Name
        {
            get => _name;
            set {  _name = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        public double LatestValue
        {
            get => _latestValue;
            set { _latestValue = value; OnPropertyChanged(); }
        }

        public DateTime? LastUpdated
        {
            get => _lastUpdated;
            set { _lastUpdated = value; OnPropertyChanged(); }
        }
    }
}
