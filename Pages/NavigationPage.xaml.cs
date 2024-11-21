using System;
using System.Windows;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Password_Manager.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class NavigationPage : Page
    {
        private readonly DispatcherTimer inactivityTimer;
        private readonly TimeSpan inactivityLimit = TimeSpan.FromMinutes(5);

        public NavigationPage()
        {
            this.InitializeComponent();
            this.PointerMoved += ResetInactivityTimer;
            this.KeyDown += ResetInactivityTimer;
            this.PointerPressed += ResetInactivityTimer;

            inactivityTimer = new DispatcherTimer { Interval = inactivityLimit };
            inactivityTimer.Tick += OnInactivityTimeout;

            ResetInactivityTimer(null, null);
        }

        private void ResetInactivityTimer(object sender, object e)
        {
            inactivityTimer.Stop();
            inactivityTimer.Start();
        }

        private void OnInactivityTimeout(object sender, object e)
        {
            inactivityTimer.Stop();

            Frame.Navigate(typeof(LoginPage));
        }

        private void Navigation_SelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args
        )
        {
            if (args.SelectedItemContainer == null)
                return;
            var selectedItem = args.SelectedItemContainer.Tag.ToString();

            switch (selectedItem)
            {
                case "passwords":
                    ContentFrame.Navigate(typeof(PasswordsPage));
                    break;
            }
        }
    }
}
