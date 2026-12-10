using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO.Ports;

namespace _3axis_laser_V1
{
    class ArduinoCtrl
    {
        SerialPort arduino;

        public void Open_arduino(string arduinoPort)
        {
            arduino = new SerialPort(arduinoPort);
            arduino.Open();
        }
        public void Close_arduino()
        {
            arduino.Close();
        }

        public void HSend_arduino()
        {
            arduino.WriteLine("s");
        }
        public void LSend_arduino()
        {
            arduino.WriteLine("d");
        }
    }
}
