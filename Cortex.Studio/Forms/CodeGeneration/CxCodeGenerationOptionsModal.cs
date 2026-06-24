using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex.Studio.Forms.CodeGeneration
{
    public partial class CxCodeGenerationOptionsModal : Form
    {
        private CheckedListBox _optionsList = default!;

        public List<string> SelectedOptions { get; private set; } = new();

        public CxCodeGenerationOptionsModal()
        {
            InitializeModal();
            BuildLayout();
        }
    }
}
