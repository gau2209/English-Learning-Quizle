using EnglishLearning.Model;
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
    public partial class ReviewForm : Form
    {
        private readonly List<UserAnswer> _userAnswers;
        private readonly Form _previousForm;

        private List<Panel> _questionPanels = new List<Panel>( );

        public ReviewForm (List<UserAnswer> userAnswers, Form previousForm)
        {
            InitializeComponent( );

            _userAnswers = userAnswers;
            _previousForm = previousForm;
        }

        private void ReviewForm_Load (object sender, EventArgs e)
        {
            SetupLayout( );
            LoadReview( );
        }

        private void SetupLayout ()
        {
            // Panel bên phải: các ô vuông câu hỏi
            flpQuestionMap.Dock = DockStyle.Right;
            flpQuestionMap.Width = 180;
            flpQuestionMap.AutoScroll = true;
            flpQuestionMap.FlowDirection = FlowDirection.LeftToRight;
            flpQuestionMap.WrapContents = true;

            // Panel bên trái: danh sách review câu hỏi
            pnlReviewList.Dock = DockStyle.Fill;
            pnlReviewList.AutoScroll = true;
        }

        private void LoadReview ()
        {
            pnlReviewList.Controls.Clear( );
            flpQuestionMap.Controls.Clear( );
            _questionPanels.Clear( );

            int top = 10;

            for ( int i = 0; i < _userAnswers.Count; i++ )
            {
                UserAnswer userAnswer = _userAnswers[i];

                Panel questionPanel = CreateQuestionPanel(userAnswer, i + 1);

                questionPanel.Left = 10;
                questionPanel.Top = top;
                questionPanel.Width = pnlReviewList.ClientSize.Width - 35;
                questionPanel.Height = 190;
                questionPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                pnlReviewList.Controls.Add(questionPanel);
                _questionPanels.Add(questionPanel);

                top += questionPanel.Height + 10;
            }

            CreateQuestionMap( );
        }

        private Panel CreateQuestionPanel (UserAnswer userAnswer, int questionNumber)
        {
            Panel panel = new Panel( );

            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Tag = userAnswer;
            panel.Height = 190;

            if ( userAnswer.IsCorrect )
            {
                panel.BackColor = Color.Honeydew;
            }
            else
            {
                panel.BackColor = Color.MistyRose;
            }

            Label lblQuestion = new Label( );
            lblQuestion.AutoSize = false;
            lblQuestion.Left = 10;
            lblQuestion.Top = 10;
            lblQuestion.Width = 750;
            lblQuestion.Height = 45;
            lblQuestion.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblQuestion.Text = $"Câu {questionNumber}: {userAnswer.Question.Content}";

            panel.Controls.Add(lblQuestion);

            Label lblAnswerA = CreateAnswerLabel(
                "A",
                userAnswer.Question.AnswerA,
                userAnswer.SelectedAnswer,
                userAnswer.Question.CorrectAnswer,
                750);

            lblAnswerA.Top = 60;
            panel.Controls.Add(lblAnswerA);

            Label lblAnswerB = CreateAnswerLabel(
                "B",
                userAnswer.Question.AnswerB,
                userAnswer.SelectedAnswer,
                userAnswer.Question.CorrectAnswer,
                750);

            lblAnswerB.Top = 85;
            panel.Controls.Add(lblAnswerB);

            Label lblAnswerC = CreateAnswerLabel(
                "C",
                userAnswer.Question.AnswerC,
                userAnswer.SelectedAnswer,
                userAnswer.Question.CorrectAnswer,
                750);

            lblAnswerC.Top = 110;
            panel.Controls.Add(lblAnswerC);

            Label lblAnswerD = CreateAnswerLabel(
                "D",
                userAnswer.Question.AnswerD,
                userAnswer.SelectedAnswer,
                userAnswer.Question.CorrectAnswer,
                750);

            lblAnswerD.Top = 135;
            panel.Controls.Add(lblAnswerD);

            return panel;
        }

        private Label CreateAnswerLabel (
            string answerKey,
            string answerText,
            string selectedAnswer,
            string correctAnswer,
            int panelWidth)
        {
            Label label = new Label( );

            label.AutoSize = false;
            label.Width = panelWidth - 20;
            label.Height = 22;
            label.Left = 10;
            label.Text = $"{answerKey}. {answerText}";

            bool isCorrectAnswer = answerKey == correctAnswer;
            bool isSelectedAnswer = answerKey == selectedAnswer;

            if ( isCorrectAnswer )
            {
                label.Text = $"{answerKey}. {answerText}   ✓ Đáp án đúng";
                label.ForeColor = Color.Green;
                label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                label.BackColor = Color.LightGreen;
            }
            else if ( isSelectedAnswer )
            {
                label.Text = $"{answerKey}. {answerText}   ✗ Bạn đã chọn";
                label.ForeColor = Color.Red;
                label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                label.BackColor = Color.MistyRose;
            }
            else
            {
                label.ForeColor = Color.Black;
                label.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                label.BackColor = Color.Transparent;
            }

            return label;
        }

        private void CreateQuestionMap ()
        {
            flpQuestionMap.Controls.Clear( );

            for ( int i = 0; i < _userAnswers.Count; i++ )
            {
                UserAnswer userAnswer = _userAnswers[i];

                Button btnQuestionBox = new Button( );

                btnQuestionBox.Width = 35;
                btnQuestionBox.Height = 35;
                btnQuestionBox.Text = ( i + 1 ).ToString( );
                btnQuestionBox.Margin = new Padding(5);
                btnQuestionBox.FlatStyle = FlatStyle.Flat;
                btnQuestionBox.ForeColor = Color.White;
                btnQuestionBox.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                if ( userAnswer.IsCorrect )
                {
                    btnQuestionBox.BackColor = Color.Green;
                }
                else
                {
                    btnQuestionBox.BackColor = Color.Red;
                }

                int questionIndex = i;

                btnQuestionBox.Click += (sender, e) =>
                {
                    ScrollToQuestion(questionIndex);
                };

                flpQuestionMap.Controls.Add(btnQuestionBox);
            }
        }

        private void ScrollToQuestion (int questionIndex)
        {
            if ( questionIndex < 0 || questionIndex >= _questionPanels.Count )
                return;

            Panel targetPanel = _questionPanels[questionIndex];

            pnlReviewList.ScrollControlIntoView(targetPanel);

            HighlightCurrentQuestion(targetPanel);
        }

        private void HighlightCurrentQuestion (Panel selectedPanel)
        {
            foreach ( Panel panel in _questionPanels )
            {
                UserAnswer userAnswer = panel.Tag as UserAnswer;

                if ( userAnswer == null )
                    continue;

                if ( userAnswer.IsCorrect )
                {
                    panel.BackColor = Color.Honeydew;
                }
                else
                {
                    panel.BackColor = Color.MistyRose;
                }
            }

            selectedPanel.BackColor = Color.LightYellow;
        }

        private void btnBack_Click (object sender, EventArgs e)
        {
            this.Close( );
        }

        private void ReviewForm_FormClosing (object sender, FormClosingEventArgs e)
        {
            if ( _previousForm != null )
            {
                _previousForm.Show( );
            }
        }


    }
}

