using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace lab6
{
    public class Message : INotifyPropertyChanged
    {
        private string _author;
        public string Author { 
            get => _author;
            set
            {
                if (_author != value)
                {
                    _author = value;
                    OnPropertyChanged();
                }
            }
            
        }
        private string _text;
        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged();
                }
            }

        }
        private DateTime _date;
        public DateTime Date
        {
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    OnPropertyChanged();
                }
            }

        }
        private bool _isSystem;
        public bool isSystem
        {
            get => _isSystem;
            set
            {
                if (_isSystem != value)
                {
                    _isSystem = value;
                    OnPropertyChanged();
                }
            }

        }
        private bool _isMine;
        public bool isMine
        {
            get => _isMine;
            set
            {
                if (_isMine != value)
                {
                    _isMine = value;
                    OnPropertyChanged();
                }
            }
        }

        public Message(string author, string text, DateTime date, bool isSystem = false, bool isMine = false)
        {
            this.Author = author;
            this.Text = text;
            this.Date = date;
            this.isSystem = isSystem;
            this.isMine = isMine;
        }

        public Message()
        {
            Author = "System";
            Text = " ";
            Date = DateTime.Now;
            isSystem = false;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }

    }
