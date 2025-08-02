namespace lec2_first_model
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textOne = new System.Windows.Forms.TextBox();
            this.textTow = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textResult = new System.Windows.Forms.TextBox();
            this.Add = new System.Windows.Forms.Button();
            this.mul = new System.Windows.Forms.Button();
            this.sub = new System.Windows.Forms.Button();
            this.div = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(366, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "العدد الأول";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(354, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "العدد الثاني";
            // 
            // textOne
            // 
            this.textOne.BackColor = System.Drawing.Color.Orange;
            this.textOne.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textOne.Location = new System.Drawing.Point(55, 46);
            this.textOne.Name = "textOne";
            this.textOne.Size = new System.Drawing.Size(229, 30);
            this.textOne.TabIndex = 2;
            this.textOne.TextChanged += new System.EventHandler(this.textOne_TextChanged);
            this.textOne.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textOne_KeyDown);
            this.textOne.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textOne_KeyPress);
            // 
            // textTow
            // 
            this.textTow.BackColor = System.Drawing.Color.Orange;
            this.textTow.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textTow.Location = new System.Drawing.Point(55, 117);
            this.textTow.Name = "textTow";
            this.textTow.Size = new System.Drawing.Size(229, 30);
            this.textTow.TabIndex = 3;
            this.textTow.TextChanged += new System.EventHandler(this.textTow_TextChanged);
            this.textTow.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textTow_KeyDown);
            this.textTow.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textTow_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(376, 199);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "الناتج";
            // 
            // textResult
            // 
            this.textResult.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textResult.Location = new System.Drawing.Point(55, 199);
            this.textResult.Name = "textResult";
            this.textResult.ReadOnly = true;
            this.textResult.Size = new System.Drawing.Size(229, 30);
            this.textResult.TabIndex = 5;
            this.textResult.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textResult_KeyDown);
            // 
            // Add
            // 
            this.Add.BackColor = System.Drawing.Color.Gold;
            this.Add.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add.ForeColor = System.Drawing.Color.Red;
            this.Add.Location = new System.Drawing.Point(89, 272);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(195, 61);
            this.Add.TabIndex = 6;
            this.Add.Text = "جمع";
            this.Add.UseVisualStyleBackColor = false;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // mul
            // 
            this.mul.BackColor = System.Drawing.Color.Gold;
            this.mul.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mul.ForeColor = System.Drawing.Color.Red;
            this.mul.Location = new System.Drawing.Point(332, 366);
            this.mul.Name = "mul";
            this.mul.Size = new System.Drawing.Size(195, 61);
            this.mul.TabIndex = 7;
            this.mul.Text = "ضرب";
            this.mul.UseVisualStyleBackColor = false;
            this.mul.Click += new System.EventHandler(this.mul_Click);
            // 
            // sub
            // 
            this.sub.BackColor = System.Drawing.Color.Gold;
            this.sub.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sub.ForeColor = System.Drawing.Color.Red;
            this.sub.Location = new System.Drawing.Point(332, 272);
            this.sub.Name = "sub";
            this.sub.Size = new System.Drawing.Size(195, 61);
            this.sub.TabIndex = 8;
            this.sub.Text = "طرح";
            this.sub.UseVisualStyleBackColor = false;
            this.sub.Click += new System.EventHandler(this.sub_Click);
            // 
            // div
            // 
            this.div.BackColor = System.Drawing.Color.Gold;
            this.div.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.div.ForeColor = System.Drawing.Color.Red;
            this.div.Location = new System.Drawing.Point(89, 366);
            this.div.Name = "div";
            this.div.Size = new System.Drawing.Size(195, 61);
            this.div.TabIndex = 9;
            this.div.Text = "قسمة";
            this.div.UseVisualStyleBackColor = false;
            this.div.Click += new System.EventHandler(this.div_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Sienna;
            this.ClientSize = new System.Drawing.Size(551, 450);
            this.Controls.Add(this.div);
            this.Controls.Add(this.sub);
            this.Controls.Add(this.mul);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.textResult);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textTow);
            this.Controls.Add(this.textOne);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.YellowGreen;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textOne;
        private System.Windows.Forms.TextBox textTow;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textResult;
        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button mul;
        private System.Windows.Forms.Button sub;
        private System.Windows.Forms.Button div;
    }
}

