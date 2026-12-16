using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows;


namespace DiplomaWPF.Models
{
    public class CartItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public Product Product { get; set; }
        private int _quantity;
        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set 
            {
                if (_quantity == value) 
                {
                    return;
                }
                _quantity = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
            }
        }
        

    }
}
