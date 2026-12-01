using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace работа_7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Успеваемость";
            label1.Text = "Номер п/п"; label2.Text = "Фамилия И.О.";
            label3.Text = "Средний балл";
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
            button1.Text = "Читать"; button2.Text = "Сохранит";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(@"C:\Temp\student.usp") == false) return;
            var Читатель = new System.IO.BinaryReader(
                System.IO.File.OpenRead(@"C:\Temp\student.usp"));
            try
            {
                var Номер_пп = Читатель.ReadInt32();
                var ФИО = Читатель.ReadString();
                var СредБалл = Читатель.ReadSingle();

                textBox1.Text = Convert.ToString(Номер_пп);
                textBox2.Text = Convert.ToString(ФИО);
                textBox3.Text = Convert.ToString(СредБалл);
            }
            finally { Читатель.Close(); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var Писатель = new System.IO.BinaryWriter(
                System.IO.File.Open(@"C:\Temp\student.usp",
                System.IO.FileMode.Create));
            try
            {
                var Номер_пп = Convert.ToInt32(textBox1.Text);
                var ФИО = Convert.ToString(textBox2.Text);

                textBox3.Text = textBox3.Text.Replace(".", ",");
                var СредБалл = Convert.ToSingle(textBox3.Text);

                Писатель.Write(Номер_пп);
                Писатель.Write(ФИО);
                Писатель.Write(СредБалл);
            }
            finally { Писатель.Close();}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (System.IO.File.Exists(@"C:\Temp\student.usp") == false) return;

            var Читатель = new System.IO.BinaryReader(
                System.IO.File.OpenRead(@"C:\Temp\student.usp"));
            try
            {
                while (true)
                {
                    var Номер_пп = Читатель.ReadInt32();
                    var ФИО = Читатель.ReadString();
                    var СредБалл = Читатель.ReadSingle();
                    listBox1.Items.Add(Номер_пп + "  " + ФИО + "  -  " + СредБалл.ToString("0.00"));
                }
            }
            catch (EndOfStreamException)
            {

            }
            finally { Читатель.Close(); }
        }
    }
}
