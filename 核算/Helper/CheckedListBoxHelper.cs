using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 核算.Helper
{
    public static class CheckedListBoxHelper
    {
        public static int GetIndex(this CheckedListBox checkedListBox, string item)
        {
            for (int i = 0; i < checkedListBox.Items.Count; i++)
            {
                if (checkedListBox.Items[i].ToString() == item)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
