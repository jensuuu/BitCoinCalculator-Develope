
using System;

namespace BitCoinCalculator
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.currency2 = new System.Windows.Forms.ComboBox();
            this.amountOfBtc = new System.Windows.Forms.TextBox();
            this.ResultsHeader1 = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ResultsHeader2 = new System.Windows.Forms.TextBox();
            this.amountOfDoge = new System.Windows.Forms.TextBox();
            this.nupp1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.result = new System.Windows.Forms.TextBox();
            this.result2 = new System.Windows.Forms.TextBox();
            this.resetBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // currency2
            // 
            this.currency2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currency2.FormattingEnabled = true;
            this.currency2.Items.AddRange(new object[] {
            "EUR",
            "USD",
            "RUB"});
            this.currency2.Location = new System.Drawing.Point(330, 282);
            this.currency2.Name = "currency2";
            this.currency2.Size = new System.Drawing.Size(137, 28);
            this.currency2.TabIndex = 8;
            this.currency2.Text = "Vali kurss";
            // 
            // amountOfBtc
            // 
            this.amountOfBtc.BackColor = System.Drawing.Color.Aqua;
            this.amountOfBtc.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.amountOfBtc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amountOfBtc.Location = new System.Drawing.Point(46, 256);
            this.amountOfBtc.Multiline = true;
            this.amountOfBtc.Name = "amountOfBtc";
            this.amountOfBtc.Size = new System.Drawing.Size(153, 38);
            this.amountOfBtc.TabIndex = 2;
            this.amountOfBtc.Text = "Kogus ";
            this.amountOfBtc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.amountOfBtc.UseWaitCursor = true;
            this.amountOfBtc.TextChanged += new System.EventHandler(this.amountOfDoge_TextChanged);
            // 
            // ResultsHeader1
            // 
            this.ResultsHeader1.BackColor = System.Drawing.Color.Blue;
            this.ResultsHeader1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultsHeader1.ForeColor = System.Drawing.Color.Red;
            this.ResultsHeader1.Location = new System.Drawing.Point(46, 316);
            this.ResultsHeader1.Multiline = true;
            this.ResultsHeader1.Name = "ResultsHeader1";
            this.ResultsHeader1.Size = new System.Drawing.Size(153, 39);
            this.ResultsHeader1.TabIndex = 4;
            this.ResultsHeader1.Text = "Hind:";
            this.ResultsHeader1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ResultsHeader1.Visible = false;
            this.ResultsHeader1.TextChanged += new System.EventHandler(this.result1_TextChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ResultsHeader2
            // 
            this.ResultsHeader2.BackColor = System.Drawing.Color.Blue;
            this.ResultsHeader2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultsHeader2.ForeColor = System.Drawing.Color.Red;
            this.ResultsHeader2.Location = new System.Drawing.Point(598, 316);
            this.ResultsHeader2.Multiline = true;
            this.ResultsHeader2.Name = "ResultsHeader2";
            this.ResultsHeader2.Size = new System.Drawing.Size(153, 39);
            this.ResultsHeader2.TabIndex = 6;
            this.ResultsHeader2.Text = "Hind:";
            this.ResultsHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ResultsHeader2.Visible = false;
            this.ResultsHeader2.TextChanged += new System.EventHandler(this.tulemus_TextChanged);
            // 
            // amountOfDoge
            // 
            this.amountOfDoge.BackColor = System.Drawing.Color.Aqua;
            this.amountOfDoge.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amountOfDoge.Location = new System.Drawing.Point(598, 256);
            this.amountOfDoge.Multiline = true;
            this.amountOfDoge.Name = "amountOfDoge";
            this.amountOfDoge.Size = new System.Drawing.Size(153, 38);
            this.amountOfDoge.TabIndex = 7;
            this.amountOfDoge.Text = "Kogus";
            this.amountOfDoge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.amountOfDoge.TextChanged += new System.EventHandler(this.amountOfDoge_TextChanged_1);
            // 
            // nupp1
            // 
            this.nupp1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupp1.ForeColor = System.Drawing.Color.White;
            this.nupp1.Location = new System.Drawing.Point(329, 332);
            this.nupp1.Name = "nupp1";
            this.nupp1.Size = new System.Drawing.Size(138, 62);
            this.nupp1.TabIndex = 9;
            this.nupp1.Text = "ARVUTA";
            this.nupp1.UseVisualStyleBackColor = false;
            this.nupp1.Click += new System.EventHandler(this.currency2_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(83, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 72);
            this.label1.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Image = ((System.Drawing.Image)(resources.GetObject("label2.Image")));
            this.label2.Location = new System.Drawing.Point(640, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 72);
            this.label2.TabIndex = 12;
            // 
            // result
            // 
            this.result.BackColor = System.Drawing.SystemColors.WindowText;
            this.result.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.result.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.3F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result.ForeColor = System.Drawing.Color.YellowGreen;
            this.result.Location = new System.Drawing.Point(46, 374);
            this.result.Multiline = true;
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(153, 30);
            this.result.TabIndex = 13;
            this.result.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.result.Visible = false;
            // 
            // result2
            // 
            this.result2.BackColor = System.Drawing.SystemColors.WindowText;
            this.result2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.result2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.3F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result2.ForeColor = System.Drawing.Color.YellowGreen;
            this.result2.Location = new System.Drawing.Point(598, 374);
            this.result2.Multiline = true;
            this.result2.Name = "result2";
            this.result2.Size = new System.Drawing.Size(153, 30);
            this.result2.TabIndex = 14;
            this.result2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.result2.Visible = false;
            // 
            // resetBtn
            // 
            this.resetBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.resetBtn.ForeColor = System.Drawing.Color.White;
            this.resetBtn.Location = new System.Drawing.Point(353, 400);
            this.resetBtn.Name = "resetBtn";
            this.resetBtn.Size = new System.Drawing.Size(92, 52);
            this.resetBtn.TabIndex = 15;
            this.resetBtn.Text = "PUHASTA";
            this.resetBtn.UseVisualStyleBackColor = false;
            this.resetBtn.Click += new System.EventHandler(this.resetBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 461);
            this.Controls.Add(this.resetBtn);
            this.Controls.Add(this.result2);
            this.Controls.Add(this.result);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nupp1);
            this.Controls.Add(this.currency2);
            this.Controls.Add(this.amountOfDoge);
            this.Controls.Add(this.ResultsHeader2);
            this.Controls.Add(this.ResultsHeader1);
            this.Controls.Add(this.amountOfBtc);
            this.Controls.Add(this.menuStrip1);
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Krüpto Maania";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

      

        #endregion
        private System.Windows.Forms.TextBox amountOfBtc;
        private System.Windows.Forms.TextBox ResultsHeader1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.TextBox ResultsHeader2;
        private System.Windows.Forms.TextBox amountOfDoge;
        private System.Windows.Forms.Button nupp1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox currency2;
        private System.Windows.Forms.TextBox result;
        private System.Windows.Forms.TextBox result2;
        private System.Windows.Forms.Button resetBtn;
    }
}

