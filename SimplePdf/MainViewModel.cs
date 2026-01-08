using SimpleWpf.Extensions.Command;
using SimpleWpf.ViewModel;

namespace SimplePdf
{
    public class MainViewModel : ViewModelBase
    {
        public SimpleCommand OpenCommand { get; set; }

        public MainViewModel()
        {
            this.OpenCommand = new SimpleCommand(() => OpenImpl());
        }

        private void OpenImpl()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();

            if (dialog.ShowDialog() == true)
            {
            }
        }
    }
}
