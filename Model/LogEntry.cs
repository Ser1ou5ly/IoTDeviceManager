using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceManagement.Model
{
    public class LogEntry
    {
        public DateTime TimeStamp { get; set; }
        public string Action {  get; set; }
        public String Message {  get; set; }
    }
}
