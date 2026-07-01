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
    public partial class AddQuestionForm : Form
    {
        private Form _previousForm;
        public AddQuestionForm ()
        {
            InitializeComponent( );
        }

        public AddQuestionForm (Form previousForm)
        {
            _previousForm = previousForm;
            InitializeComponent( );
        }

        private void AddQuestionForm_Load (object sender, EventArgs e)
        {
            cboCorrectAnswer.Items.Clear( );

            cboCorrectAnswer.Items.Add("A");
            cboCorrectAnswer.Items.Add("B");
            cboCorrectAnswer.Items.Add("C");
            cboCorrectAnswer.Items.Add("D");

            cboCorrectAnswer.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpCreatedDate.Value = DateTime.Now;
        }

        private void btnSave_Click (object sender, EventArgs e)
        {
            if ( string.IsNullOrWhiteSpace(txtQuestion.Text) )
            {
                MessageBox.Show("Vui lòng nhập câu hỏi");
                return;
            }

            if ( string.IsNullOrWhiteSpace(txtAnswerA.Text) )
            {
                MessageBox.Show("Vui lòng nhập đáp án A");
                return;
            }

            if ( string.IsNullOrWhiteSpace(txtAnswerB.Text) )
            {
                MessageBox.Show("Vui lòng nhập đáp án B");
                return;
            }

            if ( string.IsNullOrWhiteSpace(txtAnswerC.Text) )
            {
                MessageBox.Show("Vui lòng nhập đáp án C");
                return;
            }

            if ( string.IsNullOrWhiteSpace(txtAnswerD.Text) )
            {
                MessageBox.Show("Vui lòng nhập đáp án D");
                return;
            }

            if ( cboCorrectAnswer.SelectedItem == null )
            {
                MessageBox.Show("Vui lòng chọn đáp án đúng");
                return;
            }

            try
            {
                var question = new Question
                {
                    Content =  NormalizeStringgg(txtQuestion.Text),
                    AnswerA =  NormalizeStringgg(txtAnswerA.Text),
                    AnswerB =  NormalizeStringgg(txtAnswerB.Text),
                    AnswerC =  NormalizeStringgg(txtAnswerC.Text),
                    AnswerD =  NormalizeStringgg(txtAnswerD.Text),
                    CorrectAnswer = cboCorrectAnswer.SelectedItem.ToString( ),
                    CreatedDate = dtpCreatedDate.Value.Date
                };

                var repo = new QuestionRepository( );
                repo.Add(question);

                MessageBox.Show("Lưu câu hỏi thành công");

                ClearForm( );
            }
            catch ( Exception ex )
            {
                MessageBox.Show("Lỗi khi lưu câu hỏi: " + ex.Message);
            }
        }

        private void ClearForm ()
        {
            txtQuestion.Clear( );
            txtAnswerA.Clear( );
            txtAnswerB.Clear( );
            txtAnswerC.Clear( );
            txtAnswerD.Clear( );

            cboCorrectAnswer.SelectedIndex = -1;
            dtpCreatedDate.Value = DateTime.Now;

            txtQuestion.Focus( );
        }

        private void btnBack_Click (object sender, EventArgs e)
        {
            this.Close( );
        }

        private void AddQuestionForm_FormClosing (object sender, FormClosingEventArgs e)
        {
            _previousForm.Show( );
        }

        private string NormalizeStringgg (string content)
        {
            if ( string.IsNullOrWhiteSpace(content) )
            {
                return string.Empty;
            }

            content = content.Trim( );

            return char.ToUpper(content[0]) + content.Substring(1);
        }

        protected override bool ProcessCmdKey (ref Message msg, Keys keyData)
        {
            if ( keyData == ( Keys.Control | Keys.D1 ) )
            {
                SetCorrectAnswer("A");
                return true;
            }

            if ( keyData == ( Keys.Control | Keys.D2 ) )
            {
                SetCorrectAnswer("B");
                return true;
            }

            if ( keyData == ( Keys.Control | Keys.D3 ) )
            {
                SetCorrectAnswer("C");
                return true;
            }

            if ( keyData == ( Keys.Control | Keys.D4 ) )
            {
                SetCorrectAnswer("D");
                return true;
            }

            if ( keyData == ( Keys.Control | Keys.Enter ) )
            {
                btnSave.PerformClick( );
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SetCorrectAnswer (string answer)
        {
            cboCorrectAnswer.SelectedItem = answer;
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

                    var ListRequest = new List<QuestionDTO>();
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
    }
}
