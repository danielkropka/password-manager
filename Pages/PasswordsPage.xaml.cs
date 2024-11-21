using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MongoDB.Driver;
using Password_Manager.Library;
using Password_Manager.Models;
using Password_Manager.ViewModel;

namespace Password_Manager.Pages
{
    public sealed partial class PasswordsPage : Page
    {
        public PasswordsViewModel ViewModel { get; set; }

        public PasswordsPage()
        {
            this.InitializeComponent();
            ViewModel = new PasswordsViewModel();
            this.DataContext = ViewModel;

            ChangeLoadingState(true);
            LoadPasswordsAsync();
        }

        private void SearchBox_TextChanged(
            AutoSuggestBox sender,
            AutoSuggestBoxTextChangedEventArgs args
        )
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                ViewModel.FilterPasswords(sender.Text);
            }
        }

        private async void LoadPasswordsAsync()
        {
            await ViewModel.LoadPasswordsFromDatabaseAsync();

            if (ViewModel.Passwords.Any())
            {
                ViewModel.FilteredPasswords = new ObservableCollection<PasswordModel>(
                    ViewModel.Passwords
                );
                PasswordListView.SelectedItem = ViewModel.FilteredPasswords.First();
            }

            ChangeLoadingState(false);
        }

        private void ChangeLoadingState(bool visible)
        {
            CurrentPasswordProgressRing.IsActive = visible;
            CurrentPasswordProgressRing.Visibility = visible
                ? Visibility.Visible
                : Visibility.Collapsed;

            PasswordListView.Visibility = visible ? Visibility.Collapsed : Visibility.Visible;
            CurrentPasswordStackPanel.Visibility = visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void PasswordListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PasswordListView.SelectedItem is PasswordModel selectedEntry)
            {
                PasswordTB.Text = Encryption.Decrypt(
                    selectedEntry.Password,
                    selectedEntry.Key,
                    selectedEntry.IV
                );
            }
        }
    }
}
