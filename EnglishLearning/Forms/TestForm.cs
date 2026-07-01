using EnglishLearning.Model;
using EnglishLearning.Repositories;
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
    public partial class TestForm : Form
    {
        private Form _previousForm;
        private List<Question> _questions = new List<Question>( );
        private int _currentIndex = 0;
        private Question _currentQuestion;

        private List<UserAnswer> _userAnswers = new List<UserAnswer>( );
        private string _selectedAnswer = "";
            
        public TestForm ( Form previousForm)
        {
            _previousForm = previousForm;
            InitializeComponent ( );
        }

        private void TestForm_Load (object sender, EventArgs e)
        {
            dtpTestDate.Value = DateTime.Now;

            btnAnswerA.Enabled = false;
            btnAnswerB.Enabled = false;
            btnAnswerC.Enabled = false;
            btnAnswerD.Enabled = false;
            btnNext.Enabled = false;

            lblQuestion.Text = "Vui lòng chọn ngày và bấm Load câu hỏi";
            lblProgress.Text = "0/0";
        }

        private void btnLoad_Click (object sender, EventArgs e)
        {
            try
            {
                var repo = new QuestionRepository( );

                _questions = repo.GetByDate2(dtpTestDate.Value.Date).OrderBy(x=> Guid.NewGuid()).Take(5).ToList( );
                _userAnswers = new List<UserAnswer>( );

                _currentIndex = 0;
                _selectedAnswer = "";

                if ( _questions.Count == 0 )
                {
                    lblQuestion.Text = "Không có câu hỏi nào cho ngày này";

                    btnAnswerA.Enabled = false;
                    btnAnswerB.Enabled = false;
                    btnAnswerC.Enabled = false;
                    btnAnswerD.Enabled = false;
                    btnNext.Enabled = false;

                    lblProgress.Text = "0/0";
                    return;
                }

                ShowQuestion( );
            }
            catch ( Exception ex )
            {
                MessageBox.Show("Lỗi khi load câu hỏi: " + ex.Message);
            }
        }

        private void ShowQuestion ()
        {
            ResetAnswerButtons( );

            _selectedAnswer = "";
            _currentQuestion = _questions[_currentIndex];

            lblQuestion.Text = _currentQuestion.Content;

            btnAnswerA.Text = "A. " + _currentQuestion.AnswerA;
            btnAnswerB.Text = "B. " + _currentQuestion.AnswerB;
            btnAnswerC.Text = "C. " + _currentQuestion.AnswerC;
            btnAnswerD.Text = "D. " + _currentQuestion.AnswerD;

            lblProgress.Text = $"{_currentIndex + 1}/{_questions.Count}";

            btnAnswerA.Enabled = true;
            btnAnswerB.Enabled = true;
            btnAnswerC.Enabled = true;
            btnAnswerD.Enabled = true;

            btnNext.Enabled = false;
        }

        private void ResetAnswerButtons ()
        {
            btnAnswerA.BackColor = SystemColors.Control;
            btnAnswerB.BackColor = SystemColors.Control;
            btnAnswerC.BackColor = SystemColors.Control;
            btnAnswerD.BackColor = SystemColors.Control;

            btnAnswerA.UseVisualStyleBackColor = true;
            btnAnswerB.UseVisualStyleBackColor = true;
            btnAnswerC.UseVisualStyleBackColor = true;
            btnAnswerD.UseVisualStyleBackColor = true;
        }

        private void btnAnswerA_Click (object sender, EventArgs e)
        {
            CheckAnswer("A", btnAnswerA);
        }

        private void btnAnswerB_Click (object sender, EventArgs e)
        {
            CheckAnswer("B", btnAnswerB);
        }

        private void btnAnswerC_Click (object sender, EventArgs e)
        {
            CheckAnswer("C", btnAnswerC);
        }

        private void btnAnswerD_Click (object sender, EventArgs e)
        {
            CheckAnswer("D", btnAnswerD);
        }

        private void CheckAnswer (string selectedAnswer, Button selectedButton)
        {
            _selectedAnswer = selectedAnswer;

            ResetAnswerButtons( );

            selectedButton.UseVisualStyleBackColor = false;
            selectedButton.BackColor = Color.LightBlue;

            btnNext.Enabled = true;
        }

        private void btnNext_Click (object sender, EventArgs e)
        {
            if ( string.IsNullOrWhiteSpace(_selectedAnswer) )
            {
                MessageBox.Show("Vui lòng chọn đáp án trước khi sang câu tiếp theo");
                return;
            }

            _userAnswers.Add(new UserAnswer
            {
                Question = _currentQuestion,
                SelectedAnswer = _selectedAnswer
            });

            _currentIndex++;

            if ( _currentIndex >= _questions.Count )
            {
                int correctCount = _userAnswers.Count(x => x.IsCorrect);

                MessageBox.Show($"Bạn đã hoàn thành bài test.\nSố câu đúng: {correctCount}/{_questions.Count}");

                var sortedUserAnswer =  _userAnswers.OrderBy(x => x.IsCorrect).ToList( );


                var reviewForm = new ReviewForm(sortedUserAnswer);
                reviewForm.ShowDialog( );

                Close( );
                return;
            }

            ShowQuestion( );
        }

        private void btnBack_Click (object sender, EventArgs e)
        {
            this.Close( );
        }

        private void TestForm_FormClosing (object sender, FormClosingEventArgs e)
        {
            _previousForm.Show( );
        }
    }
}
