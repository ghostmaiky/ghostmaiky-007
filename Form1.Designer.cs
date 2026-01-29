namespace LuckyDrawApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxNames = new System.Windows.Forms.TextBox();
            this.btnRandomize = new System.Windows.Forms.Button();
            this.lblWinner = new System.Windows.Forms.Label();
            this.labelInstruction = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxNames
            // 
            this.textBoxNames.Location = new System.Drawing.Point(12, 40);
            this.textBoxNames.Multiline = true;
            this.textBoxNames.Name = "textBoxNames";
            this.textBoxNames.Size = new System.Drawing.Size(300, 300);
            this.textBoxNames.TabIndex = 0;
            this.textBoxNames.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // btnRandomize
            // 
            this.btnRandomize.Location = new System.Drawing.Point(330, 40);
            this.btnRandomize.Name = "btnRandomize";
            this.btnRandomize.Size = new System.Drawing.Size(120, 40);
            this.btnRandomize.TabIndex = 1;
            this.btnRandomize.Text = "สุ่มรางวัล";
            this.btnRandomize.UseVisualStyleBackColor = true;
            this.btnRandomize.Click += new System.EventHandler(this.btnRandomize_Click);
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWinner.ForeColor = System.Drawing.Color.Green;
            this.lblWinner.Location = new System.Drawing.Point(330, 200);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(0, 30);
            this.lblWinner.TabIndex = 2;
            // 
            // labelInstruction
            // 
            this.labelInstruction.AutoSize = true;
            this.labelInstruction.Location = new System.Drawing.Point(12, 15);
            this.labelInstruction.Name = "labelInstruction";
            this.labelInstruction.Size = new System.Drawing.Size(180, 15);
            this.labelInstruction.TabIndex = 3;
            this.labelInstruction.Text = "กรอกรายชื่อ (บรรทัดละ 1 ชื่อ):";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(330, 90);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 30);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "ล้างข้อมูล";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 360);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.labelInstruction);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.btnRandomize);
            this.Controls.Add(this.textBoxNames);
            this.Name = "Form1";
            this.Text = "Lucky Draw App";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxNames;
        private System.Windows.Forms.Button btnRandomize;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.Label labelInstruction;
        private System.Windows.Forms.Button btnClear;
    }
}
