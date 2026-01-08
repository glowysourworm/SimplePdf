using System.Windows;
using System.Windows.Controls;

using Syncfusion.Windows.PdfViewer;

namespace SimplePdf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenMI_Click(object sender, RoutedEventArgs e)
        {
            OpenPDF();
        }

        private void OpenPDF()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();

            if (dialog.ShowDialog() == true)
            {
                var control = new PdfViewerControl();

                control.Load(dialog.FileName);

                Grid.SetRow(control, 1);

                this.LayoutRoot.Children.Add(control);
            }
        }
    }
}