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
            this.flpReview = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flpReview.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpReview
            // 
            this.flpReview.AutoScroll = true;
            this.flpReview.Controls.Add(this.flowLayoutPanel1);
            this.flpReview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpReview.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpReview.Location = new System.Drawing.Point(0, 0);
            this.flpReview.Name = "flpReview";
            this.flpReview.Size = new System.Drawing.Size(1076, 555);
            this.flpReview.TabIndex = 0;
            this.flpReview.WrapContents = false;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(8, 8);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // ReviewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 555);
            this.Controls.Add(this.flpReview);
            this.Name = "ReviewForm";
            this.Text = "ReviewForm";
            this.Load += new System.EventHandler(this.ReviewForm_Load);
            this.flpReview.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpReview;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}