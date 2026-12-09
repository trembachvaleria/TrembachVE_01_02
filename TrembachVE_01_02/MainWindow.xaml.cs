using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace TrembachVE_01_02
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = txtName.Text;
                double clock = double.Parse(txtClock.Text);
                double ram = double.Parse(txtRam.Text);

                Computer baseObj = new Computer(name, clock, ram);

                Computer derivedObj = new PersonalComputer(name, clock, ram, double.Parse(txtP.Text));

                txtOutput.Text = "Базовый класс" + Environment.NewLine + baseObj.GetInfo() + Environment.NewLine + Environment.NewLine + "Класс-потомок" + Environment.NewLine + derivedObj.GetInfo();
            }
            catch (FormatException)
            {
                MessageBox.Show("Числовые поля заполнены неверно!", "Ошибка");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}
