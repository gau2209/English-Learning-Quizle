using EnglishLearning.Model;
using EnglishLearning.Repositories;
using EnglishLearning.Services;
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
        private Button btnStartTest;

        public FormMain ()
        {
            InitializeComponent( );
            CreateMainFormUI( );
        }
        private void CreateMainFormUI ()
        {
            this.Controls.Clear( );

            this.Text = "English Learning App";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 550);
            this.MinimumSize = new Size(800, 500);
            this.BackColor = Color.FromArgb(235, 242, 250);

            lblTitle = new Label( );
            lblTitle.Text = "ENGLISH LEARNING APP";
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 60, 90);
            lblTitle.Left = 0;
            lblTitle.Top = 50;
            lblTitle.Width = this.ClientSize.Width;
            lblTitle.Height = 50;
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblSubtitle = new Label( );
            lblSubtitle.Text = "Học từ vựng và luyện trắc nghiệm tiếng Anh";
            lblSubtitle.AutoSize = false;
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Left = 0;
            lblSubtitle.Top = 105;
            lblSubtitle.Width = this.ClientSize.Width;
            lblSubtitle.Height = 30;
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            pnlMenu = new Panel( );
            pnlMenu.Width = 520;
            pnlMenu.Height = 230;
            pnlMenu.Left = ( this.ClientSize.Width - pnlMenu.Width ) / 2;
            pnlMenu.Top = 180;
            pnlMenu.BackColor = Color.White;
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Anchor = AnchorStyles.None;

            btnAddQuestion = new Button( );
            btnImportExcel = new Button( );
            btnStartTest = new Button( );
            btnExit = new Button( );

            SetupButton(btnAddQuestion, "Thêm câu hỏi", 40, 35);
            SetupButton(btnImportExcel, "Import Excel", 280, 35);
            SetupButton(btnStartTest, "Làm bài test", 40, 115);
            SetupButton(btnExit, "Thoát", 280, 115);

            btnAddQuestion.Click += btnAddQuestion_Click;
            btnImportExcel.Click += btnImportExcel_Click;
            btnStartTest.Click += btnStartTest_Click;
            btnExit.Click += btnExit_Click;

            pnlMenu.Controls.Add(btnAddQuestion);
            pnlMenu.Controls.Add(btnImportExcel);
            pnlMenu.Controls.Add(btnStartTest);
            pnlMenu.Controls.Add(btnExit);

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(pnlMenu);

            this.Resize += FormMain_Resize;
        }

        private void FormMain_Resize (object sender, EventArgs e)
        {
            if ( pnlMenu != null )
            {
                pnlMenu.Left = ( this.ClientSize.Width - pnlMenu.Width ) / 2;
                pnlMenu.Top = ( this.ClientSize.Height - pnlMenu.Height ) / 2 + 30;
            }
        }

        private void SetupButton (Button button, string text, int left, int top)
        {
            button.Text = text;
            button.Left = left;
            button.Top = top;
            button.Width = 200;
            button.Height = 55;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(52, 152, 219);
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;

            button.MouseEnter += (sender, e) =>
            {
                button.BackColor = Color.FromArgb(41, 128, 185);
            };

            button.MouseLeave += (sender, e) =>
            {
                button.BackColor = Color.FromArgb(52, 152, 219);
            };
        }

        private void btnStartTest_Click (object sender, EventArgs e)
        {
            var form = new TestForm(this);
            this.Hide( );
            form.Show( );
        }

        private void FormMain_Load (object sender, EventArgs e)
        {

        }

        private void btnAddQuestion_Click (object sender, EventArgs e)
        {
            var form = new AddQuestionForm(this);
            this.Hide( );
            form.Show( );
        }

        private void btnImportExcel_Click (object sender, EventArgs e)
        {
            using ( OpenFileDialog openFileDialog = new OpenFileDialog( ) )
            {
                openFileDialog.Filter = "Excel Files|*.xlsx";
                openFileDialog.Title = "Chọn file Excel chứa câu hỏi";

                if ( openFileDialog.ShowDialog( ) != DialogResult.OK )
                    return;

                try
                {
                    List<Question> questions = ExcelQuestionImporter.ReadQuestionsFromExcel(openFileDialog.FileName);

                    var ListRequest = new List<QuestionDTO>( );
                    ListRequest.AddRange(questions.Select(x => new QuestionDTO(x)).ToList( ));

                    if ( questions.Count == 0 )
                    {
                        MessageBox.Show("Không có câu hỏi nào trong file Excel");
                        return;
                    }

                    var repo = new QuestionRepository( );
                    string message = repo.Add2(ListRequest);

                    if ( message == "OK" )
                    {
                        MessageBox.Show("Import thành công " + questions.Count + " câu hỏi");
                    }
                    else
                    {
                        MessageBox.Show("Import thất bại: " + message);
                    }
                }
                catch ( Exception ex )
                {
                    MessageBox.Show("Lỗi import Excel: " + ex.Message);
                }
            }
        }

        private void btnExit_Click (object sender, EventArgs e)
        {
            Application.Exit( );
        }
    }
}
