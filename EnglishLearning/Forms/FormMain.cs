using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnglishLearning.Forms
{
    public partial class FormMain : Form
    {
        public FormMain ()
        {
            InitializeComponent( );
        }

        private void btnOpenAddQuestion_Click (object sender, EventArgs e)
        {
            var form = new AddQuestionForm(this);
            this.Hide( );
            form.Show( );
        }

        private void btnTestQuestion_Click (object sender, EventArgs e)
        {
            var form = new TestForm(this);
            this.Hide( );
            form.Show( );
        }
    }
}
