namespace EnglishLearning.Forms
{
    partial class AddQuestionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose (bool disposing)
        {
            if ( disposing && ( components != null ) )
            {
                components.Dispose( );
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent ()
        {
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.txtAnswerA = new System.Windows.Forms.TextBox();
            this.txtAnswerB = new System.Windows.Forms.TextBox();
            this.txtAnswerC = new System.Windows.Forms.TextBox();
            this.txtAnswerD = new System.Windows.Forms.TextBox();
            this.cboCorrectAnswer = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.dtpCreatedDate = new System.Windows.Forms.DateTimePicker();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnImportExcel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtQuestion
            // 
            this.txtQuestion.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtQuestion.Location = new System.Drawing.Point(12, 58);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(748, 91);
            this.txtQuestion.TabIndex = 0;
            // 
            // txtAnswerA
            // 
            this.txtAnswerA.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtAnswerA.Location = new System.Drawing.Point(40, 173);
            this.txtAnswerA.Multiline = true;
            this.txtAnswerA.Name = "txtAnswerA";
            this.txtAnswerA.Size = new System.Drawing.Size(197, 60);
            this.txtAnswerA.TabIndex = 1;
            // 
            // txtAnswerB
            // 
            this.txtAnswerB.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtAnswerB.Location = new System.Drawing.Point(526, 173);
            this.txtAnswerB.Multiline = true;
            this.txtAnswerB.Name = "txtAnswerB";
            this.txtAnswerB.Size = new System.Drawing.Size(197, 60);
            this.txtAnswerB.TabIndex = 2;
            // 
            // txtAnswerC
            // 
            this.txtAnswerC.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtAnswerC.Location = new System.Drawing.Point(40, 258);
            this.txtAnswerC.Multiline = true;
            this.txtAnswerC.Name = "txtAnswerC";
            this.txtAnswerC.Size = new System.Drawing.Size(197, 60);
            this.txtAnswerC.TabIndex = 3;
            // 
            // txtAnswerD
            // 
            this.txtAnswerD.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtAnswerD.Location = new System.Drawing.Point(526, 258);
            this.txtAnswerD.Multiline = true;
            this.txtAnswerD.Name = "txtAnswerD";
            this.txtAnswerD.Size = new System.Drawing.Size(197, 60);
            this.txtAnswerD.TabIndex = 4;
            // 
            // cboCorrectAnswer
            // 
            this.cboCorrectAnswer.FormattingEnabled = true;
            this.cboCorrectAnswer.Location = new System.Drawing.Point(65, 361);
            this.cboCorrectAnswer.Name = "cboCorrectAnswer";
            this.cboCorrectAnswer.Size = new System.Drawing.Size(121, 21);
            this.cboCorrectAnswer.TabIndex = 6;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnSave.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnSave.Location = new System.Drawing.Point(564, 339);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(128, 62);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Lưu câu hỏi";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.Location = new System.Drawing.Point(282, 358);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Size = new System.Drawing.Size(200, 20);
            this.dtpCreatedDate.TabIndex = 8;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(12, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnImportExcel.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImportExcel.ForeColor = System.Drawing.Color.Teal;
            this.btnImportExcel.Location = new System.Drawing.Point(617, 12);
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.Size = new System.Drawing.Size(126, 40);
            this.btnImportExcel.TabIndex = 10;
            this.btnImportExcel.Text = "Import Excel";
            this.btnImportExcel.UseVisualStyleBackColor = false;
            this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);
            // 
            // AddQuestionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnImportExcel);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dtpCreatedDate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cboCorrectAnswer);
            this.Controls.Add(this.txtAnswerD);
            this.Controls.Add(this.txtAnswerC);
            this.Controls.Add(this.txtAnswerB);
            this.Controls.Add(this.txtAnswerA);
            this.Controls.Add(this.txtQuestion);
            this.Name = "AddQuestionForm";
            this.Text = "AddQuestionForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddQuestionForm_FormClosing);
            this.Load += new System.EventHandler(this.AddQuestionForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.TextBox txtAnswerA;
        private System.Windows.Forms.TextBox txtAnswerB;
        private System.Windows.Forms.TextBox txtAnswerC;
        private System.Windows.Forms.TextBox txtAnswerD;
        private System.Windows.Forms.ComboBox cboCorrectAnswer;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DateTimePicker dtpCreatedDate;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnImportExcel;
    }
}