using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Password_Manager.Library;
using Password_Manager.Models;

namespace Password_Manager.ViewModel
{
    public class PasswordsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<PasswordModel> _passwords;
        public ObservableCollection<PasswordModel> Passwords
        {
            get => _passwords;
            set
            {
                _passwords = value;
                OnPropertyChanged(nameof(Passwords));
                OnPropertyChanged(nameof(PasswordCount));
            }
        }

        private ObservableCollection<PasswordModel> _filteredPasswords;
        public ObservableCollection<PasswordModel> FilteredPasswords
        {
            get => _filteredPasswords;
            set
            {
                _filteredPasswords = value;
                OnPropertyChanged(nameof(FilteredPasswords));
                OnPropertyChanged(nameof(FilteredPasswordCount));
            }
        }

        public int PasswordCount => Passwords?.Count ?? 0;

        public int FilteredPasswordCount => FilteredPasswords?.Count ?? 0;

        public PasswordsViewModel()
        {
            Passwords = new ObservableCollection<PasswordModel>();
            FilteredPasswords = new ObservableCollection<PasswordModel>();
        }

        public void FilterPasswords(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                FilteredPasswords = new ObservableCollection<PasswordModel>(Passwords);
            }
            else
            {
                var filtered = Passwords
                    .Where(p =>
                        p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                        || p.Username.Contains(query, StringComparison.OrdinalIgnoreCase)
                        || p.Url.Contains(query, StringComparison.OrdinalIgnoreCase)
                    )
                    .ToList();

                FilteredPasswords = new ObservableCollection<PasswordModel>(filtered);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task LoadPasswordsFromDatabaseAsync()
        {
            var database = Database.Connect();
            var passwordsCollection = database.GetCollection<PasswordModel>("Password");
            var passwords = await passwordsCollection.Find(_ => true).ToListAsync();

            Passwords = new ObservableCollection<PasswordModel>(passwords);
        }
    }
}
