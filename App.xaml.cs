using collector_app.Models;
using System.Diagnostics;

namespace collector_app
{
    public partial class App : Application
    {
        public static Collections CollectionsData { get; private set; } = new Collections();

        public static Collections collections => CollectionsData;

        public App()
        {
            InitializeComponent();
            CollectionsData = TextDataStore.Load();

#if DEBUG
            Debug.WriteLine($"Data file: {TextDataStore.DataFilePath}");
#endif
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}