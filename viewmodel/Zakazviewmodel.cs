using mvvm.service;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows.Input;

namespace mvvm.viewmodel
{
    public  class Zakazviewmodel:ObservableObject
    {
        private UserViewModel _UserVm;
        public UserViewModel UserVm
        {
            get { return _UserVm; }
            set { OnPropertyChanged(ref _UserVm, value); }

        }
        public ICommand LoadCommand { get; private set; }
       
        public ICommand FavoritesCommand { get; private set; }
        public Zakazviewmodel()
        {
            UserVm = new UserViewModel();
            LoadCommand = new RelayCommand(Load);
            FavoritesCommand = new RelayCommand(Favorites);

        }
        private void Load()
        {
 
        }
        private void Favorites()
        {

        }
    }
}
