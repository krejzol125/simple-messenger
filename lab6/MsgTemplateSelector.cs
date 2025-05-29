using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace lab6
{
    internal class MsgTemplateSelector : DataTemplateSelector
    {
        private DataTemplate usertmpl;

        public DataTemplate Usertmpl
        {
            get { return usertmpl; }
            set { usertmpl = value; }
        }

        private DataTemplate systemtmpl;

        public DataTemplate Systemtmpl
        {
            get { return systemtmpl; }
            set { systemtmpl = value; }
        }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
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
