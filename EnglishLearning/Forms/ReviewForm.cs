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
        public ReviewForm (List<UserAnswer> userAnswers)
        {
            InitializeComponent( );
            _userAnswers = userAnswers;
        }

        private void ReviewForm_Load (object sender, EventArgs e)
        {
            LoadReview( );
        }


        private void LoadReview ()
        {
            flpReview.Controls.Clear( );

            for ( int i = 0; i < _userAnswers.Count; i++ )
            {
                var item = _userAnswers[i];
                var question = item.Question;

                Panel panel = new Panel( );
                panel.Width = flpReview.ClientSize.Width - 30;
                panel.Height = 180;
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Margin = new Padding(10);
                panel.BackColor = item.IsCorrect ? Color.Honeydew : Color.MistyRose;

                Label lblQuestion = new Label( );
                lblQuestion.AutoSize = false;
                lblQuestion.Width = panel.Width - 20;
                lblQuestion.Height = 40;
                lblQuestion.Left = 10;
                lblQuestion.Top = 10;
                lblQuestion.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblQuestion.Text = $"Câu {i + 1}: {question.Content}";

                int answerTop = 55;

                Label lblA = CreateAnswerLabel("A", question.AnswerA, item.SelectedAnswer, question.CorrectAnswer, panel.Width);
                lblA.Top = answerTop;

                Label lblB = CreateAnswerLabel("B", question.AnswerB, item.SelectedAnswer, question.CorrectAnswer, panel.Width);
                lblB.Top = answerTop + 25;

                Label lblC = CreateAnswerLabel("C", question.AnswerC, item.SelectedAnswer, question.CorrectAnswer, panel.Width);
                lblC.Top = answerTop + 50;

                Label lblD = CreateAnswerLabel("D", question.AnswerD, item.SelectedAnswer, question.CorrectAnswer, panel.Width);
                lblD.Top = answerTop + 75;

                Label lblResult = new Label( );
                lblResult.AutoSize = false;
                lblResult.Width = panel.Width - 20;
                lblResult.Height = 40;
                lblResult.Left = 10;
                lblResult.Top = 130;
                lblResult.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                if ( item.IsCorrect )
                {
                    lblResult.ForeColor = Color.Green;
                    lblResult.Text = $"Đúng - Bạn chọn: {item.SelectedAnswer}";
                }
                else
                {
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = $"Sai - Bạn chọn: {item.SelectedAnswer} | Đáp án đúng: {question.CorrectAnswer}";
                }

                panel.Controls.Add(lblQuestion);
                panel.Controls.Add(lblA);
                panel.Controls.Add(lblB);
                panel.Controls.Add(lblC);
                panel.Controls.Add(lblD);
                panel.Controls.Add(lblResult);

                flpReview.Controls.Add(panel);
            }
        }

        private Label CreateAnswerLabel (string answerKey, string answerText, string selectedAnswer, string correctAnswer, int panelWidth)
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
    }
}

