using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace wpfCommand
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.CommandBindings.Add(new CommandBinding(ApplicationCommands.New, CmdNew_Executed));
            this.CommandBindings.Add(new CommandBinding(ApplicationCommands.Save, CmdSave_Executed, CmdSave_CanExecute));

            this.CommandBindings.Add(new CommandBinding(MyCommands.InsertTime, CmdInsertTime_Executed));
        }

        private void CmdInsertTime_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            edNote.Text += DateTime.Now.ToString("HH:mm:ss");
        }

        private void CmdSave_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = edNote.Text != "";
        }

        private void CmdSave_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            //MessageBox.Show("Сохранить");
            //сохранение файла
            SaveFileDialog dialog = new();
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (dialog.ShowDialog() == true)
                File.WriteAllText(dialog.FileName, edNote.Text);
        }

        private void CmdNew_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            edNote.Clear();
        }

        private void Close_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }

        private void InsertHello_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            edNote.Text += "Hello";
        }
    }

    public class MyCommands
    {
        public static RoutedCommand InsertTime { get; set; } = new(nameof(InsertTime), typeof(MainWindow));
        public static RoutedCommand InsertHello { get; set; } = new(nameof(InsertHello), typeof(MainWindow));


    }
}
