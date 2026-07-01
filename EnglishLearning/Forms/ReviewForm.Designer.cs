namespace EnglishLearning.Forms
{
    partial class ReviewForm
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
            this.pnlReviewList = new System.Windows.Forms.Panel();
            this.flpQuestionMap = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // pnlReviewList
            // 
            this.pnlReviewList.AutoScroll = true;
            this.pnlReviewList.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlReviewList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReviewList.Location = new System.Drawing.Point(0, 0);
            this.pnlReviewList.Name = "pnlReviewList";
            this.pnlReviewList.Size = new System.Drawing.Size(1076, 555);
            this.pnlReviewList.TabIndex = 0;
            // 
            // flpQuestionMap
            // 
            this.flpQuestionMap.AutoScroll = true;
            this.flpQuestionMap.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.flpQuestionMap.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpQuestionMap.Location = new System.Drawing.Point(896, 0);
            this.flpQuestionMap.MaximumSize = new System.Drawing.Size(180, 0);
            this.flpQuestionMap.Name = "flpQuestionMap";
            this.flpQuestionMap.Size = new System.Drawing.Size(180, 555);
            this.flpQuestionMap.TabIndex = 1;
            // 
            // ReviewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 555);
            this.Controls.Add(this.flpQuestionMap);
            this.Controls.Add(this.pnlReviewList);
            this.Name = "ReviewForm";
            this.Text = "ReviewForm";
            this.Load += new System.EventHandler(this.ReviewForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlReviewList;
        private System.Windows.Forms.FlowLayoutPanel flpQuestionMap;
    }
}