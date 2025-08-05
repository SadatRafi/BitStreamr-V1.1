using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;
using System.IO.Ports;

namespace BitStreamr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private ManagementEventWatcher deviceWatcher;
        private void InitializeDeviceWatcher()
        {
            // Define the query to listen for device changes
            WqlEventQuery query = new WqlEventQuery("SELECT * FROM __InstanceOperationEvent WITHIN 1 WHERE TargetInstance ISA 'Win32_PnPEntity'");

            // Create and configure the ManagementEventWatcher
            deviceWatcher = new ManagementEventWatcher(query);
            deviceWatcher.EventArrived += DeviceWatcher_EventArrived;
            deviceWatcher.Start();
        }

        private void DeviceWatcher_EventArrived(object sender, EventArrivedEventArgs e)
        {
            // Refresh the COM port list when a device is added or removed
            Invoke(new MethodInvoker(RefreshAvailablePorts));
        }

        private void RefreshAvailablePorts()
        {
            comboBoxSearchPort.Items.Clear();

            //Search all available COM Ports
            string[] portNames = SerialPort.GetPortNames();

            //Check each string in portNames Array
            foreach (string port in portNames)
            {
                //Add the COM Port names in the comboBoxSearchPort
                comboBoxSearchPort.Items.Add(port);  //Port is a local variable
            }

            //Check the total number of available COM port
            if (comboBoxSearchPort.Items.Count > 0)
            {
                //Select the first item by default
                comboBoxSearchPort.SelectedIndex = 0;
                this.ActiveControl = null;
            }
            else
            {
                comboBoxSearchPort.Text = "No Port Found";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxBaudRate.SelectedIndex = 0;
            RefreshAvailablePorts();
            InitializeDeviceWatcher();
        }

        private void buttonConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (buttonConnect.Text == "Connect")
                {
                    //First Check if serial port 1 is already open
                    if (serialPort1.IsOpen)
                    {
                        //Close serial port 1 if it is open
                        serialPort1.Close();
                    }
                    if (comboBoxBaudRate.SelectedItem == null || comboBoxSearchPort.SelectedItem == null)
                    {
                        MessageBox.Show("Select Valid PORT name and Baud Rate", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    serialPort1.PortName = comboBoxSearchPort.SelectedItem.ToString();
                    serialPort1.BaudRate = int.Parse(comboBoxBaudRate.SelectedItem.ToString());
                    serialPort1.Open();
                    MessageBox.Show($"Connected to {serialPort1.PortName} at {serialPort1.BaudRate} baud rate.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    buttonConnect.Text = "Disconnect";
                    comboBoxBaudRate.Enabled = false;
                    comboBoxSearchPort.Enabled = false;
                }
                else if (buttonConnect.Text == "Disconnect")
                {
                    serialPort1.Close();
                    MessageBox.Show($"{serialPort1.PortName} Disconnected !!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    buttonConnect.Text = "Connect";
                    comboBoxBaudRate.Enabled = true;
                    comboBoxSearchPort.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
