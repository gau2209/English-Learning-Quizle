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
        private Random _random = new Random( );
        private List<AnswerOption> _currentAnswerOptions = new List<AnswerOption>( );

        private List<UserAnswer> _userAnswers = new List<UserAnswer>( );
        private string _selectedAnswer = "";

        public TestForm (Form previousForm)
        {
            _previousForm = previousForm;
            InitializeComponent( );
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

                _questions = repo.GetByDate2(dtpTestDate.Value.Date)
                    //.OrderBy(x => Guid.NewGuid( ))
                    .Take(1)
                    .ToList( );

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
            lblProgress.Text = $"{_currentIndex + 1}/{_questions.Count}";

            _currentAnswerOptions = ShuffleAnswers(_currentQuestion);

            btnAnswerA.Text = _currentAnswerOptions[0].DisplayKey + ". " + _currentAnswerOptions[0].Text;
            btnAnswerB.Text = _currentAnswerOptions[1].DisplayKey + ". " + _currentAnswerOptions[1].Text;
            btnAnswerC.Text = _currentAnswerOptions[2].DisplayKey + ". " + _currentAnswerOptions[2].Text;
            btnAnswerD.Text = _currentAnswerOptions[3].DisplayKey + ". " + _currentAnswerOptions[3].Text;

            btnAnswerA.Tag = _currentAnswerOptions[0];
            btnAnswerB.Tag = _currentAnswerOptions[1];
            btnAnswerC.Tag = _currentAnswerOptions[2];
            btnAnswerD.Tag = _currentAnswerOptions[3];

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
            CheckAnswer(btnAnswerA);
        }

        private void btnAnswerB_Click (object sender, EventArgs e)
        {
            CheckAnswer(btnAnswerB);
        }

        private void btnAnswerC_Click (object sender, EventArgs e)
        {
            CheckAnswer(btnAnswerC);
        }

        private void btnAnswerD_Click (object sender, EventArgs e)
        {
            CheckAnswer(btnAnswerD);
        }

        private void CheckAnswer (Button selectedButton)
        {
            AnswerOption selectedOption = selectedButton.Tag as AnswerOption;

            if ( selectedOption == null )
                return;

            // Lưu đáp án gốc để so với CorrectAnswer trong database
            _selectedAnswer = selectedOption.OriginalKey;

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

                var sortedUserAnswer = _userAnswers.OrderBy(x => x.IsCorrect).ToList( );


                var reviewForm = new ReviewForm(sortedUserAnswer, this);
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
        private List<AnswerOption> ShuffleAnswers (Question question)
        {
            var answers = new List<AnswerOption>
            {
                new AnswerOption
                {
                    OriginalKey = "A",
                    Text = question.AnswerA
                },
                new AnswerOption
                {
                    OriginalKey = "B",
                    Text = question.AnswerB
                },
                new AnswerOption
                {
                    OriginalKey = "C",
                    Text = question.AnswerC
                },
                new AnswerOption
                {
                    OriginalKey = "D",
                    Text = question.AnswerD
                }
            };

            for ( int i = answers.Count - 1; i > 0; i-- )
            {
                int j = _random.Next(i + 1);

                AnswerOption temp = answers[i];
                answers[i] = answers[j];
                answers[j] = temp;
            }

            string[] displayKeys = { "A", "B", "C", "D" };

            for ( int i = 0; i < answers.Count; i++ )
            {
                answers[i].DisplayKey = displayKeys[i];
            }

            return answers;
        }
        public class AnswerOption
        {
            public string OriginalKey { get; set; }   // A/B/C/D gốc trong database
            public string DisplayKey { get; set; }    // A/B/C/D đang hiển thị trên màn hình
            public string Text { get; set; }          // Nội dung đáp án
        }
    }
}
