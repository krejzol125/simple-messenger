using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    public class Message
    {
        public string Author { get; set; }
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public bool isSystem { get; set; }
            
        public Message(string author, string text, DateTime date, bool isSystem = false)
        { 
            this.Author = author;
            this.Text = text;
            this.Date = date;
            this.isSystem = isSystem;
        }
    }

    }
