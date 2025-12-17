using mvvm.model;
using mvvm.service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace mvvm.viewmodel
{
    public class UserViewModel : ObservableObject
    {
        private UserM _user;
        public UserM User
        { get { return _user; }
            set { OnPropertyChanged(ref _user, value); }

        }
        public ObservableCollection<UserM> Users { get; private set; }
       
        public void loadUserM(IEnumerable<UserM> users)
        {
            Users = new ObservableCollection<UserM>(users);
            OnPropertyChanged("Users");
        }

    }
}
