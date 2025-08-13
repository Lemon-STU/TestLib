using HMI.App.Views;
using IWshRuntimeLibrary;
using Localization;
using Mvvm;
using Mvvm.Collections;
using Mvvm.Messaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using ViewModels;

namespace HMI.App
{
    public partial class App : Application
    {
        private Mutex singletonInstance=null;
        public static MainViewModel MainVM=null;
        private void CreateAutoRunShortcut()
        {            
            var targetPath = this.GetType().Assembly.Location;
            var dir=Path.GetDirectoryName(targetPath);
            var fileName=Path.GetFileNameWithoutExtension(targetPath);
            var shortcutPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + $"\\{fileName}.lnk";
            targetPath = Path.Combine(dir, fileName+".exe");
            if (System.IO.File.Exists(shortcutPath))
                return;          
            WshShell shell = new WshShell();
            IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = targetPath;
            shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
            shortcut.Description = "TestStandServer";
            shortcut.IconLocation = targetPath + ",0"; // 使用程序的第一个图标
            shortcut.Save();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            CreateAutoRunShortcut();
            ConfigApp.Default.Load();
            //Mvvm.MessageWindow.ShowDialog("dsafdasfsda","TestMessage");
            Log.Instance.LogPath=ConfigApp.Default.Log.LogDir;
            Log.Instance.EnableDebugLog=ConfigApp.Default.Log.EnableDebugLog;
            Log.Instance.EnableErrorLog = ConfigApp.Default.Log.EnableErrorLog;
            Log.Instance.EnableFetalLog = ConfigApp.Default.Log.EnableFetalLog;
            Log.Instance.EnableWarningLog = ConfigApp.Default.Log.EnableWarningLog;
            MainVM = new MainViewModel();

            base.OnStartup(e);
            #region check if there's multiple instances or not
            singletonInstance = new Mutex(false,this.GetType().Assembly.FullName,out bool createdNew);
            if(!createdNew)
            {
                singletonInstance.Dispose();
                singletonInstance = null;
                Environment.Exit(0);
            }
            #endregion

            #region set default theme
            try
            {
                var resourceDictionary = new ResourceDictionary { Source = new System.Uri($"pack://application:,,,/Resources/Themes/{ConfigApp.Default.AppInfo.DefaultTheme}/Common.xaml") };
                
                Application.Current.Resources.InvalidatesImplicitDataTemplateResources = true;
                Application.Current.Resources.Clear();
                Application.Current.Resources = resourceDictionary;
            }
            catch (Exception ex)
            {
                Log.Instance.Error(ex);
            }
            
            #endregion


            RegisterView();
            RegisterServices();
        }
        /// <summary>
        /// register the views
        /// </summary>
        private void RegisterView()
        {
            var mainVm = MainVM;
            if (mainVm != null)
            {                
                ContainerProvider.Default.Register<HomeView>(ViewKey.HomeViewKey);
                ContainerProvider.Default.Register<SettingView>(ViewKey.SettingViewKey);
                ContainerProvider.Default.Register<HistoryView>(ViewKey.HistoryViewKey);
                ContainerProvider.Default.Register<StatisticView>(ViewKey.StatisticViewKey);
                ContainerProvider.Default.Register<TestStandView>(ViewKey.TestStandViewKey);
                ContainerProvider.Default.Register<DebugView>(ViewKey.DebugViewKey);
                ContainerProvider.Default.Register<PLCView>(ViewKey.PLCViewKey);
                ContainerProvider.Default.Register<ParameterView>(ViewKey.ParameterViewKey);
                ContainerProvider.Default.Register<AboutView>(ViewKey.AboutViewKey);
            }
        }

        /// <summary>
        /// register the app services
        /// </summary>
        private void RegisterServices()
        {
            try
            {
                var language = ConfigApp.Default.AppInfo.Language;
                LanguageManager.Default.ChangeCultureInfo(new System.Globalization.CultureInfo(language));
                MainVM.Reset();
            }
            catch{}            
            //default language is chinese,so for display changed to english
            //LanguageManager.Default.ChangeCultureInfo(new System.Globalization.CultureInfo("en-US"));
            //LanguageManager.Default.ChangeCultureInfo(new System.Globalization.CultureInfo("fr-FR"));
            Dispatcher.UnhandledException += Dispatcher_UnhandledException;
        }
        private void Dispatcher_UnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessengerCenter.Default.Send(MessageToken.LogMessage, $"Err:{e.Exception.Message}");
            Log.Instance.Error(e.Exception);
            e.Handled = true;
        }     
    }
}
