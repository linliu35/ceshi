using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp13
{
    public class Machine : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private int _number;
        private int _groupId;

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
                    throw new ArgumentException("机器名称长度不能超过30");
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public int Number
        {
            get => _number;
            set
            {
                if (value < 0 || value > 9999)
                    throw new ArgumentException("机器编号必须在0-9999之间");
                _number = value;
                OnPropertyChanged(nameof(Number));
            }
        }

        public int GroupId
        {
            get => _groupId;
            set
            {
                _groupId = value;
                OnPropertyChanged(nameof(GroupId));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
