using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lec2_first_model
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // دالة للتحقق من المدخلات
        private void check_enter()
        {
            
            if (textOne.Text == "")
            {
                MessageBox.Show("الرجاء إدخال الرقم الأول");
            }
            else if (textTow.Text == "")
            {
                MessageBox.Show("الرجاء إدخال الرقم الثاني");
            }
        }
        private void Add_Click(object sender, EventArgs e)
        {
            check_enter();
            if (textOne.Text != "" && textTow.Text != "") { 
                // تحويل النصين وجمعهن ثم يحولهن الى نص
                textResult.Text = (Convert.ToDouble(textOne.Text) + Convert.ToDouble(textTow.Text)).ToString();
            textOne.Text = textTow.Text = "";
        }
        }
        // دالة مناضرة ل keyPress
        private void check_keyPress(KeyPressEventArgs e)
        {
            // يحذف الناتج السابق
            if (textResult.Text != "")
            {
                textResult.Text = "";
            }
            // لإدخل الأرقام
            if ((e.KeyChar < 48 || e.KeyChar > 57)
                // packspase
                && (e.KeyChar != 8)
                // لإدخال الفاصلة العشرية والتحقق هل هي غير موجودة
                && (e.KeyChar != 46 || textOne.Text.Contains("."))
                // لإدخال الإشارة السالبةوإدخالها في البداية فقط
                && (e.KeyChar != 45 || textOne.Text != ""))
            {
                e.Handled = true;
            }
        }
        private void textOne_KeyPress(object sender, KeyPressEventArgs e)
        {
            check_keyPress(e);
        }
        
        private void textTow_KeyPress(object sender, KeyPressEventArgs e)
        {
            check_keyPress(e);
        }
        
        private void textOne_TextChanged(object sender, EventArgs e)
        {
            //    if (textOne.Text != "" && textTow.Text != "")
            //    {
            //    Add.Enabled =sub.Enabled = 
            //    mul.Enabled =div.Enabled = true;
            //    }
            //    else
            //    {
            //    Add.Enabled =sub.Enabled =
            //    mul.Enabled =div.Enabled = false;
            //    }
            // إذا كان المدخل الأول فاصلة يعمل قبلها صفر
            if (textOne.Text == ".")
            {
                textOne.Text = "0.";
            }
            // نقل المؤشر إلى النهاية
            if (textOne.Text == "0.")
            {
                textOne.SelectionStart = textOne.Text.Length;
                textOne.SelectionLength = 0;
                textOne.Focus();
            }
        }

        private void textTow_TextChanged(object sender, EventArgs e)
        {
            //if (textOne.Text != "" && textTow.Text != "")
            //{
            //    Add.Enabled =sub.Enabled = true;
            //    mul.Enabled =div.Enabled = true;
            //}
            //else
            //{
            //    Add.Enabled =sub.Enabled = false;
            //    mul.Enabled =div.Enabled = false;
            //}
            // إذا كان المدخل الأول فاصلة يعمل قبلها صفر
            if (textOne.Text == ".")
            {
                textOne.Text = "0.";
            }
            // نقل المؤشر إلى النهاية
            if (textOne.Text == "0.")
            {
                textOne.SelectionStart = textOne.Text.Length;
                textOne.SelectionLength = 0;
                textOne.Focus();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textOne.TextChanged += textTow_TextChanged;
            textResult.BackColor = Color.Moccasin;
            textResult.ReadOnly = true;
            this.Text = "آلة حاسبة بسيطة";
        }

        private void sub_Click(object sender, EventArgs e)
        {
            check_enter();
            if (textOne.Text != "" && textTow.Text != "")
            {
                textResult.Text = (Convert.ToDouble(textOne.Text) - Convert.ToDouble(textTow.Text)).ToString();
                textOne.Text = textTow.Text = "";
            }
        }

        private void mul_Click(object sender, EventArgs e)
        {
            check_enter();
            if (textOne.Text != "" && textTow.Text != "")
            {
                textResult.Text = (Convert.ToDouble(textOne.Text) * Convert.ToDouble(textTow.Text)).ToString();
                textOne.Text = textTow.Text = "";
            }
        }

        private void div_Click(object sender, EventArgs e)
        {
            check_enter();
            if (textOne.Text != "" && textTow.Text != "")
            {
                textResult.Text = (Convert.ToDouble(textOne.Text) / Convert.ToDouble(textTow.Text)).ToString();
                textOne.Text = textTow.Text = "";
            }
        }
        private void textOne_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    textResult.Focus();
                    break;
                case Keys.Down:
                    textTow.Focus();
                    break;
            }
        }

        private void textTow_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    textOne.Focus();
                    break;
                case Keys.Down:
                    textResult.Focus();
                    break;
            }
        }

        private void textResult_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    textTow.Focus();
                    break;
                case Keys.Down:
                    textOne.Focus();
                    break;
            }
        }
    }
}
