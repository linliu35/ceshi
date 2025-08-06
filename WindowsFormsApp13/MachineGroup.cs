using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp13
{

    public class MachineGroup : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _type;

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (value.Length > 30)
                    throw new ArgumentException("组名称长度不能超过30");
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                if (value != "SM1800/2500/2600/5500" && value != "SM6000/8000")
                    throw new ArgumentException("机器组类型只能为SM1800/2500/2600/5500或SM6000/8000");
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public string DisplayText => $"{Id}:{Name}";
    }
}
