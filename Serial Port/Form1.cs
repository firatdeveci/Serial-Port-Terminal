using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System;
using System.IO.Ports;
using System.IO;
using System.Text.RegularExpressions;

namespace Serial_Port
{
    public partial class Form1 : Form
    {
        string title = "Serial Port Terminal V1.5 - FiratDeveci.com";
        int before = 0, current = 0;
        int FlagDateTime = 0, NewLine = 0;
        Int32[] boud_rate = new Int32[22] {600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 56000, 57600, 115200, 125000, 128000, 230400, 256000, 460800, 512000, 921600, 1000000, 2000000, 2500000, 5000000};

        string text;
        bool isClosing = false;

        public Form1()
        {
            InitializeComponent();                              // Komponentler yükleniyor
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);

            #region SerialPortInitialize

            comboBox2.Text = "9600";
            comboBox3.Text = "None";
            comboBox4.Text = "8";

            serialPort1.BaudRate = 9600;
            serialPort1.Parity = Parity.None;
            serialPort1.Handshake = Handshake.None;
            serialPort1.StopBits = StopBits.One;
            serialPort1.DataBits = Convert.ToInt16(comboBox4.Text);

            foreach (string s in SerialPort.GetPortNames().OrderBy(GetPortNumber))
            {
                comboBox1.Items.Add(s);
            }

            for (int i = 0; i < 22; i++)
            {
                comboBox2.Items.Add(Convert.ToString(boud_rate[i]));
            }

            foreach (string s in Enum.GetNames(typeof(Parity)))
            {
                comboBox3.Items.Add(s);
            }

            for (int i = 5; i < 9; i++)
            {
                comboBox4.Items.Add(Convert.ToString(i));
            }

            #endregion

            button2.Enabled = false;
            timer1.Enabled = true;                              // timer
            groupBox6.Enabled = false;
        }

        void DisConnected()
        {
            serialPort1.Close();
            button1.Enabled = true;
            button2.Enabled = false;

            comboBox1.Enabled = true;
            comboBox2.Enabled = true;
            comboBox3.Enabled = true;
            comboBox4.Enabled = true;

            groupBox1.Enabled = true;
            groupBox2.Enabled = true;

            groupBox6.Enabled = false;
            groupBox8.Enabled = false;

            groupBox7.Enabled = false;
            groupBox9.Enabled = false;

            groupBox3.Enabled = false;
            groupBox4.Enabled = false;

            timer1.Enabled = true;
            timer2.Enabled = false;
            timer3.Enabled = false;
            timer4.Enabled = false;
            timer5.Enabled = false;
            timer6.Enabled = false;
            timer7.Enabled = false;

            this.Text = title;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                timer1.Enabled = false;

                if (radioButton1.Checked == true)
                    serialPort1.StopBits = StopBits.One;
                else if (radioButton2.Checked == true)
                    serialPort1.StopBits = StopBits.Two;
                else if (radioButton5.Checked == true)
                    serialPort1.StopBits = StopBits.OnePointFive;

                if (radioButton3.Checked == true)
                    serialPort1.Handshake = Handshake.None;
                else
                    serialPort1.Handshake = Handshake.XOnXOff;

                serialPort1.Open();

                comboBox1.Enabled = false;
                comboBox2.Enabled = false;
                comboBox3.Enabled = false;
                comboBox4.Enabled = false;
                groupBox1.Enabled = false;
                groupBox2.Enabled = false;
                button1.Enabled = false;
                button2.Enabled = true;
                groupBox6.Enabled = true;                
                groupBox8.Enabled = true;
                groupBox7.Enabled = true;
                groupBox9.Enabled = true;

                groupBox3.Enabled = true;
                groupBox4.Enabled = true;

                if (checkBox1.Checked == true)
                    timer2.Enabled = true;
                else
                    timer2.Enabled = false;

                if (checkBox2.Checked == true)
                    timer3.Enabled = true;
                else
                    timer3.Enabled = false;

                if (checkBox3.Checked == true)
                    timer4.Enabled = true;
                else
                    timer4.Enabled = false;

                if (checkBox4.Checked == true)
                    timer5.Enabled = true;
                else
                    timer5.Enabled = false;

                if (checkBox5.Checked == true)
                    timer6.Enabled = true;
                else
                    timer6.Enabled = false;

                if (checkBox6.Checked == true)
                    timer7.Enabled = true;
                else
                    timer7.Enabled = false;

                this.Text = title + " - Connected";
            }
            catch (System.Exception)
            {
                MessageBox.Show("An Error Accure");

                DisConnected();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen == true)
                {
                    serialPort1.Close();

                    button1.Enabled = true;
                    button2.Enabled = false;

                    comboBox1.Enabled = true;
                    comboBox2.Enabled = true;
                    comboBox3.Enabled = true;
                    comboBox4.Enabled = true;

                    groupBox1.Enabled = true;
                    groupBox2.Enabled = true;

                    groupBox6.Enabled = false;
                    groupBox8.Enabled = false;

                    groupBox7.Enabled = false;
                    groupBox9.Enabled = false;

                    groupBox3.Enabled = false;
                    groupBox4.Enabled = false;

                    timer1.Enabled = true;
                    timer2.Enabled = false;
                    timer3.Enabled = false;
                    timer4.Enabled = false;
                    timer5.Enabled = false;
                    timer6.Enabled = false;
                    timer7.Enabled = false;

                    this.Text = title;
                }
            }
            catch
            {
                MessageBox.Show("An Error Accure");

                DisConnected();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            serialPort1.PortName = comboBox1.Text;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            serialPort1.BaudRate = Convert.ToInt32(comboBox2.Text);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), comboBox3.Text);
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            serialPort1.DataBits = Convert.ToInt16(comboBox4.Text);
            if (comboBox4.Text == "5")
            {
                radioButton2.Checked = false;
                radioButton1.Checked = true;
            }
            else
            {
                radioButton5.Checked = false;
            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (isClosing || !serialPort1.IsOpen)
            {
                return;
            }

            string receivedText;

            try
            {
                receivedText = serialPort1.ReadExisting();
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (IOException)
            {
                return;
            }
            catch (InvalidOperationException)
            {
                return;
            }

            if (receivedText == string.Empty || isClosing || !IsHandleCreated || IsDisposed)
            {
                return;
            }

            try
            {
                BeginInvoke(new Action<string>(DisplayReceivedText), receivedText);
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void DisplayReceivedText(string receivedText)
        {
            if (isClosing || IsDisposed)
            {
                return;
            }

            text = receivedText;
            DisplayText(this, EventArgs.Empty);
        }

        public string ConvertType(string text, string type)
        {
            List<string> values = new List<string>();

            foreach (char c in text)
            {
                int value = c;

                switch (type)
                {
                    case "hex":
                        values.Add("[0x" + value.ToString("X2") + "]");
                        break;
                    case "binary":
                        values.Add("[" + Convert.ToString(value, 2).PadLeft(8, '0') + "]");
                        break;
                    case "decimal":
                        values.Add("[" + value.ToString("D3") + "]");
                        break;
                }
            }

            return string.Join("  ", values.ToArray());
        }

        private static int GetPortNumber(string portName)
        {
            Match match = Regex.Match(portName, @"\d+");
            if (match.Success)
            {
                return Convert.ToInt32(match.Value);
            }

            return int.MaxValue;
        }

        private void DisplayText(object sender, EventArgs e)
        {
            if (radioButton13.Checked)
            {
                if (NewLine == 1)
                {
                    switch (FlagDateTime)
                    {
                        case 0: textBox3.AppendText(text + "\r\n"); break;
                        case 1: textBox3.AppendText(DateTime.Now.ToString("HH:mm:ss") + "> " + text + "\r\n"); break;
                        case 2: textBox3.AppendText(DateTime.Now.ToString("dd/MM/yyyy") + "> " + text + "\r\n"); break;
                        case 3: textBox3.AppendText(DateTime.Now.ToString("dd/MM/yyyy") + " - " + DateTime.Now.ToString("HH:mm:ss") + "> " + text + "\r\n"); break;
                    }
                }
                else
                {
                    switch (FlagDateTime)
                    {
                        case 0: textBox3.AppendText(text); break;
                        case 1: textBox3.AppendText(DateTime.Now.ToString("HH:mm:ss") + "> " + text); break;
                        case 2: textBox3.AppendText(DateTime.Now.ToString("dd/MM/yyyy") + "> " + text); break;
                        case 3: textBox3.AppendText(DateTime.Now.ToString("dd/MM/yyyy") + " - " + DateTime.Now.ToString("HH:mm:ss") + "> " + text); break;
                    }
                }
            }
            else if (radioButton12.Checked)
            {
                if (NewLine == 1)
                    textBox3.AppendText(ConvertType(text, "hex") + "\r\n");
                else
                    textBox3.AppendText(ConvertType(text, "hex"));
            }
            else if (radioButton11.Checked)
            {
                if (NewLine == 1)
                    textBox3.AppendText(ConvertType(text, "decimal") + "\r\n");
                else
                    textBox3.AppendText(ConvertType(text, "decimal"));
            }
            else
            {
                if (NewLine == 1)
                    textBox3.AppendText(ConvertType(text, "binary") + "\r\n");
                else
                    textBox3.AppendText(ConvertType(text, "binary"));
            }
        }

        int CurrentSerialPortNumber, BeforeSerialPortNumber;

        private void timer1_Tick(object sender, EventArgs e)
        {
            string COM_NAME;

            foreach (string s in SerialPort.GetPortNames())
            {
                CurrentSerialPortNumber++;
            }

            if (CurrentSerialPortNumber != BeforeSerialPortNumber)
            {
                BeforeSerialPortNumber = CurrentSerialPortNumber;
                comboBox1.Items.Clear();
                foreach (string s in SerialPort.GetPortNames().OrderBy(GetPortNumber))
                {
                    COM_NAME = Regex.Match(s, @"COM\d+").Value;

                    //COM_NAME = "";
                    //foreach (char C in s)
                    //{
                    //    if(C=='C' || C=='O' || C=='M' || C=='0' || C=='1' || C=='2' || C=='3' || C=='4' || C=='5' || C=='6' || C=='7' || C=='8' || C=='9')
                    //        COM_NAME = COM_NAME + C;
                    //}

                    comboBox1.Items.Add(COM_NAME);
                }

                if (CurrentSerialPortNumber > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }

            CurrentSerialPortNumber = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen == true)
                {
                    serialPort1.Close();
                }
            }
            catch
            {
                MessageBox.Show("An Error Accure");

                serialPort1.Close();
            }
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            send_message();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (comboBox4.Text == "5")
            {
                radioButton2.Checked = false;
                radioButton1.Checked = true;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (comboBox4.Text != "5")
            {
                radioButton5.Checked = false;
                radioButton1.Checked = true;
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton6.Checked==true)
                serialPort1.DtrEnable = true;
            else
                serialPort1.DtrEnable = false;
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton9.Checked == true)
                serialPort1.RtsEnable = true;
            else
                serialPort1.RtsEnable = false;
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write(Convert.ToString(e.KeyChar));
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("http://www.firatdeveci.com");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
            {
                MessageBox.Show("There is no received data!");
            }
            else
            {
                saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                saveFileDialog1.Filter = "Metin Belgesi (*.txt)|*.txt|Microsoft Office Word (*.doc*)|*.doc|All Files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    FileStream akis = new FileStream(saveFileDialog1.FileName, FileMode.OpenOrCreate, FileAccess.Write);
                    StreamWriter Yazma = new StreamWriter(akis);
                    string degerler = textBox3.Text;
                    Yazma.Write(degerler);
                    Yazma.Close();
                }
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                send_message();
                textBox1.Clear();
            }
        }

        private void send_message()
        {
            try
            {
                if (textBox1.Text != "")
                {
                    if (SendWithEnter == true)
                    {
                        textBox2.AppendText(textBox1.Text + "\r\n");
                        serialPort1.Write(textBox1.Text + "\r\n");
                    }
                    else
                    {
                        textBox2.AppendText(textBox1.Text);
                        serialPort1.Write(textBox1.Text);
                    }
                }
            }
            catch (System.Exception ex)
            {
                serialPort1.Close();

                button1.Enabled = true;
                button2.Enabled = false;

                comboBox1.Enabled = true;
                comboBox2.Enabled = true;
                comboBox3.Enabled = true;
                comboBox4.Enabled = true;

                groupBox1.Enabled = true;
                groupBox2.Enabled = true;

                groupBox6.Enabled = false;
                groupBox8.Enabled = false;

                timer1.Enabled = true;
                timer2.Enabled = false;
                timer3.Enabled = false;
                timer4.Enabled = false;
                timer5.Enabled = false;
                timer6.Enabled = false;
                timer7.Enabled = false;

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
                timer2.Enabled = true;
            else
                timer2.Enabled = false;

            timer2.Interval = Convert.ToInt32(numericUpDown1.Value);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                timer3.Enabled = true;
            else
                timer3.Enabled = false;

            timer3.Interval = Convert.ToInt32(numericUpDown2.Value);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
                timer4.Enabled = true;
            else
                timer4.Enabled = false;

            timer4.Interval = Convert.ToInt32(numericUpDown3.Value);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
                timer5.Enabled = true;
            else
                timer5.Enabled = false;

            timer5.Interval = Convert.ToInt32(numericUpDown4.Value);
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
                timer6.Enabled = true;
            else
                timer6.Enabled = false;

            timer6.Interval = Convert.ToInt32(numericUpDown5.Value);
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked == true)
                timer7.Enabled = true;
            else
                timer7.Enabled = false;

            timer7.Interval = Convert.ToInt32(numericUpDown6.Value);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox4.Text);

                if (textBox4.Text != "")
                    textBox2.AppendText(textBox4.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                serialPort1.Close();

                button1.Enabled = true;
                button2.Enabled = false;

                comboBox1.Enabled = true;
                comboBox2.Enabled = true;
                comboBox3.Enabled = true;
                comboBox4.Enabled = true;

                groupBox1.Enabled = true;
                groupBox2.Enabled = true;

                groupBox6.Enabled = false;
                groupBox8.Enabled = false;

                timer1.Enabled = true;
                timer2.Enabled = false;
                timer3.Enabled = false;
                timer4.Enabled = false;
                timer5.Enabled = false;
                timer6.Enabled = false;
                timer7.Enabled = false;

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox5.Text);

                if (textBox5.Text != "")
                    textBox2.AppendText(textBox5.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                serialPort1.Close();

                button1.Enabled = true;
                button2.Enabled = false;

                comboBox1.Enabled = true;
                comboBox2.Enabled = true;
                comboBox3.Enabled = true;
                comboBox4.Enabled = true;

                groupBox1.Enabled = true;
                groupBox2.Enabled = true;

                groupBox6.Enabled = false;
                groupBox8.Enabled = false;

                timer1.Enabled = true;
                timer2.Enabled = false;
                timer3.Enabled = false;
                timer4.Enabled = false;
                timer5.Enabled = false;
                timer6.Enabled = false;
                timer7.Enabled = false;

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox6.Text);

                if (textBox6.Text != "")
                    textBox2.AppendText(textBox6.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                MessageBox.Show(ex.Message);
            }
        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox7.Text);

                if (textBox7.Text != "")
                    textBox2.AppendText(textBox7.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox8.Text);

                if (textBox8.Text != "")
                    textBox2.AppendText(textBox8.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void timer7_Tick(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox9.Text);

                if (textBox9.Text != "")
                    textBox2.AppendText(textBox9.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                serialPort1.Close();

                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox4.Text);

                if (textBox4.Text != "")
                    textBox2.AppendText(textBox4.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                serialPort1.Close();

                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox5.Text);

                if (textBox5.Text != "")
                    textBox2.AppendText(textBox5.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox6.Text);

                if (textBox6.Text != "")
                    textBox2.AppendText(textBox6.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox7.Text);
                
                if (textBox7.Text != "")
                    textBox2.AppendText(textBox7.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                MessageBox.Show(ex.Message);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox8.Text);

                if (textBox8.Text != "")
                    textBox2.AppendText(textBox8.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                this.Text = title;

                MessageBox.Show(ex.Message);
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write(textBox9.Text);

                if(textBox9.Text!="")
                    textBox2.AppendText(textBox9.Text + "\r\n");
            }
            catch (System.Exception ex)
            {
                DisConnected();

                MessageBox.Show(ex.Message);
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            timer2.Interval = Convert.ToInt32(numericUpDown1.Value);
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            timer3.Interval = Convert.ToInt32(numericUpDown2.Value);
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            timer4.Interval = Convert.ToInt32(numericUpDown3.Value);
        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            timer5.Interval = Convert.ToInt32(numericUpDown4.Value);
        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {
            timer6.Interval = Convert.ToInt32(numericUpDown5.Value);
        }

        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {
            timer7.Interval = Convert.ToInt32(numericUpDown6.Value);
        }

        private void numericUpDown1_KeyUp(object sender, KeyEventArgs e)
        {
            timer2.Interval = Convert.ToInt32(numericUpDown1.Value);
        }

        private void numericUpDown2_KeyUp(object sender, KeyEventArgs e)
        {
            timer3.Interval = Convert.ToInt32(numericUpDown2.Value);
        }

        private void numericUpDown3_KeyUp(object sender, KeyEventArgs e)
        {
            timer4.Interval = Convert.ToInt32(numericUpDown3.Value);
        }

        private void numericUpDown4_KeyUp(object sender, KeyEventArgs e)
        {
            timer5.Interval = Convert.ToInt32(numericUpDown4.Value);
        }

        private void numericUpDown5_KeyUp(object sender, KeyEventArgs e)
        {
            timer6.Interval = Convert.ToInt32(numericUpDown5.Value);
        }

        private void numericUpDown6_KeyUp(object sender, KeyEventArgs e)
        {
            timer7.Interval = Convert.ToInt32(numericUpDown6.Value);
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            serialPort1.Handshake = (Handshake)Enum.Parse(typeof(Handshake), "None");
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox7.Checked == true)
                FlagDateTime |= 0x01;
            else
                FlagDateTime &= 0xFE;

            if (checkBox8.Checked == true)
                FlagDateTime |= 0x02;
            else
                FlagDateTime &= 0xFD;

            if (checkBox9.Checked == true)
                NewLine = 1;
            else
                NewLine = 0;
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox7.Checked == true)
                FlagDateTime |= 0x01;
            else
                FlagDateTime &= 0xFE;

            if (checkBox8.Checked == true)
                FlagDateTime |= 0x02;
            else
                FlagDateTime &= 0xFD;

            if (checkBox9.Checked == true)
                NewLine = 1;
            else
                NewLine = 0;
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox9.Checked == true)
                NewLine = 1;
            else
                NewLine = 0;
        }

        private void radioButton13_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton13.Checked == true)
                checkBox9.Checked = false;

            NewLine = 0;
        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton10.Checked == true)
                checkBox9.Checked = true;

            NewLine = 1;
        }

        bool SendWithEnter;

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox10.Checked == true)
                SendWithEnter = true;
            else
                SendWithEnter = false;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StopAllTimers()
        {
            timer1.Enabled = false;
            timer2.Enabled = false;
            timer3.Enabled = false;
            timer4.Enabled = false;
            timer5.Enabled = false;
            timer6.Enabled = false;
            timer7.Enabled = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            StopAllTimers();

            try
            {
                serialPort1.DataReceived -= serialPort1_DataReceived;
            }
            catch
            {
            }

            try
            {
                if (serialPort1.IsOpen)
                {
                    serialPort1.Close();
                }
            }
            catch
            {
            }
        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton11.Checked == true)
                checkBox9.Checked = true;

            NewLine = 1;
        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton12.Checked == true)
                checkBox9.Checked = true;

            NewLine = 1;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Process.Start("http://www.firatdeveci.com");
        }
    }
}
