using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Collections.Generic;
using VMS.CA.Scripting;
using PortalQAPro.Views;
using PortalQAPro.ViewModels;
using OxyPlot.Wpf;

namespace VMS.DV.PD.Scripting
{

    public class Script
    {

        public Script()
        {
        }

        public void Execute(ScriptContext context /*, System.Windows.Window window*/)
        {
            // TODO : Add here your code that is called when the script is launched from Portal Dosimetry
            OxyPlot.Wpf.PlotView dummy = new OxyPlot.Wpf.PlotView();
            var mainView = new MainView();
            var mainViewModel = new MainViewModel(context);
            mainView.DataContext = mainViewModel;
            mainView.ShowDialog();
        }

    }

}