namespace DecryptAES128
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox_translate_before = new System.Windows.Forms.TextBox();
            this.textBox_translate_after = new System.Windows.Forms.TextBox();
            this.button_translate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_translate_before
            // 
            this.textBox_translate_before.Location = new System.Drawing.Point(12, 12);
            this.textBox_translate_before.Name = "textBox_translate_before";
            this.textBox_translate_before.Size = new System.Drawing.Size(479, 19);
            this.textBox_translate_before.TabIndex = 0;
            // 
            // textBox_translate_after
            // 
            this.textBox_translate_after.Location = new System.Drawing.Point(12, 37);
            this.textBox_translate_after.Name = "textBox_translate_after";
            this.textBox_translate_after.Size = new System.Drawing.Size(479, 19);
            this.textBox_translate_after.TabIndex = 0;
            // 
            // button_translate
            // 
            this.button_translate.Location = new System.Drawing.Point(12, 62);
            this.button_translate.Name = "button_translate";
            this.button_translate.Size = new System.Drawing.Size(75, 23);
            this.button_translate.TabIndex = 1;
            this.button_translate.Text = "转换";
            this.button_translate.UseVisualStyleBackColor = true;
            this.button_translate.Click += new System.EventHandler(this.button_translate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 94);
            this.Controls.Add(this.button_translate);
            this.Controls.Add(this.textBox_translate_after);
            this.Controls.Add(this.textBox_translate_before);
            this.Name = "Form1";
            this.Text = "DecryptAES128";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_translate_before;
        private System.Windows.Forms.TextBox textBox_translate_after;
        private System.Windows.Forms.Button button_translate;
    }
}

