using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace lab6
{
    internal class MsgStyleSelector : StyleSelector
    {
        private Style usertmpl;

        public Style Usertmpl
        {
            get { return usertmpl; }
            set { usertmpl = value; }
        }

        private Style systemtmpl;

        public Style Systemtmpl
        {
            get { return systemtmpl; }
            set { systemtmpl = value; }
        }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            Message msg = (Message)item;

            if (msg.isSystem)
            {
                return systemtmpl;
            }
            else
            {
                return usertmpl;
            }
        }
    }
}
