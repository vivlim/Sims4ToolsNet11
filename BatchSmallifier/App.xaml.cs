using ReactiveUI.Builder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace BatchSmallifier
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IReactiveUIInstance? reactiveUIInstance;
        protected override void OnStartup(StartupEventArgs e)
        {
            this.reactiveUIInstance = RxAppBuilder.CreateReactiveUIBuilder()
                .WithWpf()
                .BuildApp();
            base.OnStartup(e);
        }
    }
}
