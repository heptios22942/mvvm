using mvvm.service;
using System;
using System.Collections.Generic;
using System.Text;

namespace mvvm.model
{
    public  class UserM:ObservableObject
    {
        public int id;
        private string _name;
        public string name
        {
            get {return _name;}
            set { OnPropertyChanged(ref _name, value); }
        }
        private string _email;
        private string _password;
        public string email
        {
            get { return _email; }
            set { OnPropertyChanged(ref _email, value); }
        }
        public string password;
    }
}
