using System;
using System.Collections.Generic;
using System.Text;
using mvvm.service;
using mvvm.viewmodel;
namespace mvvm
{
    public class AppViewModel : ObservableObject
    {
        
        private object _CurrentView;
            public object CurrentView
            { get { return _CurrentView; }
            set { OnPropertyChanged(ref _CurrentView, value); } }

        private Zakazviewmodel _Zakazviewmodel;
        public Zakazviewmodel Zakazviewmodel
        { get { return _Zakazviewmodel; }
            set { OnPropertyChanged(ref _Zakazviewmodel, value); }
            }
        public AppViewModel()
        {
            Zakazviewmodel= new Zakazviewmodel();
            CurrentView =Zakazviewmodel;

        }
    }
}