using BatchSmallifier.ViewModels;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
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

namespace BatchSmallifier
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
    {
        public MainWindow()
        {
            InitializeComponent();
            this.ViewModel = new MainWindowViewModel(
                CrudeDI.Dependencies.Messages,
                CrudeDI.Dependencies.DirectoryProcessor,
                new SynchronizationContextScheduler(
                    new System.Windows.Threading.DispatcherSynchronizationContext(this.Dispatcher),
                    alwaysPost: true));

            this.WhenActivated(add =>
            {
                add(this.OneWayBind(
                    this.ViewModel,
                    viewModel => viewModel.DimensionSelections,
                    view => view.DimensionSelectionComboBox.ItemsSource));
                add(this.Bind(
                    this.ViewModel,
                    viewModel => viewModel.SelectedDimensions,
                    view => view.DimensionSelectionComboBox.SelectedItem));

                // Hook up pick file handler.
                add(this.ViewModel.PickFile.RegisterHandler(this.PickDirectoryHandler));
            });
        }

        private void PickDirectoryHandler(
            IInteractionContext<RxVoid, string?> context)
        {
            var dialog = new Ookii.Dialogs.Wpf.VistaFolderBrowserDialog
            {
                Description = "Pick a directory to scan",
                UseDescriptionForTitle = true
            };

            context.SetOutput(
                dialog.ShowDialog(this) == true
                    ? dialog.SelectedPath
                    : null);
        }

        private void PickFileHandler(IInteractionContext<RxVoid, string?> context)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();

            if (dialog.ShowDialog(this) == true)
            {
                context.SetOutput(dialog.FileName);
            }
            else
            {
                context.SetOutput(null);
            }
        }
    }
}
