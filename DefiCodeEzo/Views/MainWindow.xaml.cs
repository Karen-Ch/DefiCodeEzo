using System;
using System.Collections.Generic;
using System.Windows;
using DefiCodeEzo.ViewModel;
using DefiCodeEzo.Util;


namespace DefiCodeEzo.Views
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
