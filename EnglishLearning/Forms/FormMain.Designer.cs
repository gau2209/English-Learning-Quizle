namespace EnglishLearning.Forms
{
    partial class FormMain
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
            this.btnOpenAddQuestion = new System.Windows.Forms.Button();
            this.btnTestQuestion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnOpenAddQuestion
            // 
            this.btnOpenAddQuestion.Location = new System.Drawing.Point(38, 23);
            this.btnOpenAddQuestion.Name = "btnOpenAddQuestion";
            this.btnOpenAddQuestion.Size = new System.Drawing.Size(200, 23);
            this.btnOpenAddQuestion.TabIndex = 0;
            this.btnOpenAddQuestion.Text = "Add Question";
            this.btnOpenAddQuestion.UseVisualStyleBackColor = true;
            this.btnOpenAddQuestion.Click += new System.EventHandler(this.btnOpenAddQuestion_Click);
            // 
            // btnTestQuestion
            // 
            this.btnTestQuestion.Location = new System.Drawing.Point(369, 23);
            this.btnTestQuestion.Name = "btnTestQuestion";
            this.btnTestQuestion.Size = new System.Drawing.Size(200, 23);
            this.btnTestQuestion.TabIndex = 1;
            this.btnTestQuestion.Text = "Add Question";
            this.btnTestQuestion.UseVisualStyleBackColor = true;
            this.btnTestQuestion.Click += new System.EventHandler(this.btnTestQuestion_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTestQuestion);
            this.Controls.Add(this.btnOpenAddQuestion);
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOpenAddQuestion;
        private System.Windows.Forms.Button btnTestQuestion;
    }
}