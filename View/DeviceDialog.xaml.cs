using System.Windows;

namespace IoTDeviceManagement
{
    public partial class DeviceDialog : Window
    {
        public string DeviceName { get { return TxtName.Text; } set { TxtName.Text = value; } }
        public string DeviceType { get { return TxtType.Text; } set { TxtType.Text = value; } }

        public DeviceDialog()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}