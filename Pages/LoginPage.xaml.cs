using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Security.Credentials.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Password_Manager.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class LoginPage : Page
    {
        public LoginPage()
        {
            this.InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var result = await UserConsentVerifier.RequestVerificationAsync(
                "Ze wzglêdów bezpieczeñstwa, musimy zweryfikowaæ Twoj¹ to¿samoœæ."
            );

            if (result == UserConsentVerificationResult.Verified)
            {
                Frame.Navigate(typeof(NavigationPage));
            }
        }
    }
}
