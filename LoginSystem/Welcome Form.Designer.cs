
namespace LoginSystem
{
    partial class WelcomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMine = new Panel();
            btnGetStarted = new Button();
            picImage = new PictureBox();
            lblSubtitle = new Label();
            lblWelcometoOurPlatform = new Label();
            picLogo = new PictureBox();
            panelMine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelMine
            // 
            panelMine.BackColor = Color.LavenderBlush;
            panelMine.BorderStyle = BorderStyle.FixedSingle;
            panelMine.Controls.Add(btnGetStarted);
            panelMine.Controls.Add(picImage);
            panelMine.Controls.Add(lblSubtitle);
            panelMine.Controls.Add(lblWelcometoOurPlatform);
            panelMine.Controls.Add(picLogo);
            panelMine.Dock = DockStyle.Fill;
            panelMine.Location = new Point(0, 0);
            panelMine.Name = "panelMine";
            panelMine.Size = new Size(382, 653);
            panelMine.TabIndex = 2;
            // 
            // btnGetStarted
            // 
            btnGetStarted.BackColor = Color.Thistle;
            btnGetStarted.FlatStyle = FlatStyle.Flat;
            btnGetStarted.ForeColor = Color.Black;
            btnGetStarted.Location = new Point(40, 521);
            btnGetStarted.Name = "btnGetStarted";
            btnGetStarted.Size = new Size(303, 50);
            btnGetStarted.TabIndex = 10;
            btnGetStarted.Text = "Get Started";
            btnGetStarted.UseVisualStyleBackColor = false;
            btnGetStarted.Click += btnStart_Click;
            // 
            // picImage
            // 
            picImage.ErrorImage = null;
            picImage.Image = Properties.Resources.a8fc77da_ea20_4b86_a30e_1db972f9e9fb;
            picImage.Location = new Point(40, 231);
            picImage.Name = "picImage";
            picImage.Size = new Size(303, 265);
            picImage.SizeMode = PictureBoxSizeMode.StretchImage;
            picImage.TabIndex = 5;
            picImage.TabStop = false;
            picImage.Click += picImage_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(40, 189);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(317, 24);
            lblSubtitle.TabIndex = 4;
            lblSubtitle.Text = "Your one stop solution for everthing you need";
            // 
            // lblWelcometoOurPlatform
            // 
            lblWelcometoOurPlatform.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcometoOurPlatform.Location = new Point(40, 105);
            lblWelcometoOurPlatform.Name = "lblWelcometoOurPlatform";
            lblWelcometoOurPlatform.Size = new Size(303, 84);
            lblWelcometoOurPlatform.TabIndex = 3;
            lblWelcometoOurPlatform.Text = "Welcome to Our Platform";
            lblWelcometoOurPlatform.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcometoOurPlatform.Click += lblWelcometoOurPlatform_Click;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.notebook;
            picLogo.Location = new Point(145, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(70, 70);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 653);
            Controls.Add(panelMine);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "WelcomeForm";
            Text = "Welcome Form";
            panelMine.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            GuestForm guest = new GuestForm();
            guest.Show();
            this.Hide(); // pwede rin Close() kung ayaw mo na bumalik
        }

      
        private void btnGetStarted_Click(object sender, EventArgs e)
        {
            WelcomeForm form = new WelcomeForm();
            form.Show();
            this.Hide(); // optional: itatago yung welcome form
        }

        #endregion

        private Panel panelMine;
        private Label lblSubtitle;
        private Label lblWelcometoOurPlatform;
        private PictureBox picLogo;
        private PictureBox picImage;
        private Button btnGetStarted;
    }
}