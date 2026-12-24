namespace WindowsFormsTimer
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxSekundomer = new System.Windows.Forms.GroupBox();
            this.textBoxMillisekundi = new System.Windows.Forms.TextBox();
            this.textBoxSekundi = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBoxChasi = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxTimer = new System.Windows.Forms.GroupBox();
            this.groupBoxBudilnik = new System.Windows.Forms.GroupBox();
            this.buttonStart = new System.Windows.Forms.Button();
            this.groupBoxSekundomer.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxSekundomer
            // 
            this.groupBoxSekundomer.Controls.Add(this.buttonStart);
            this.groupBoxSekundomer.Controls.Add(this.textBoxMillisekundi);
            this.groupBoxSekundomer.Controls.Add(this.textBoxSekundi);
            this.groupBoxSekundomer.Controls.Add(this.textBox2);
            this.groupBoxSekundomer.Controls.Add(this.textBoxChasi);
            this.groupBoxSekundomer.Controls.Add(this.label4);
            this.groupBoxSekundomer.Controls.Add(this.label3);
            this.groupBoxSekundomer.Controls.Add(this.label2);
            this.groupBoxSekundomer.Controls.Add(this.label1);
            this.groupBoxSekundomer.Location = new System.Drawing.Point(33, 29);
            this.groupBoxSekundomer.Name = "groupBoxSekundomer";
            this.groupBoxSekundomer.Size = new System.Drawing.Size(315, 560);
            this.groupBoxSekundomer.TabIndex = 0;
            this.groupBoxSekundomer.TabStop = false;
            this.groupBoxSekundomer.Text = "Секундомер";
            // 
            // textBoxMillisekundi
            // 
            this.textBoxMillisekundi.Location = new System.Drawing.Point(232, 77);
            this.textBoxMillisekundi.MaxLength = 3;
            this.textBoxMillisekundi.Name = "textBoxMillisekundi";
            this.textBoxMillisekundi.Size = new System.Drawing.Size(45, 20);
            this.textBoxMillisekundi.TabIndex = 7;
            // 
            // textBoxSekundi
            // 
            this.textBoxSekundi.Location = new System.Drawing.Point(160, 77);
            this.textBoxSekundi.MaxLength = 2;
            this.textBoxSekundi.Name = "textBoxSekundi";
            this.textBoxSekundi.Size = new System.Drawing.Size(36, 20);
            this.textBoxSekundi.TabIndex = 6;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(85, 77);
            this.textBox2.MaxLength = 2;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(43, 20);
            this.textBox2.TabIndex = 5;
            // 
            // textBoxChasi
            // 
            this.textBoxChasi.Location = new System.Drawing.Point(25, 77);
            this.textBoxChasi.MaxLength = 2;
            this.textBoxChasi.Name = "textBoxChasi";
            this.textBoxChasi.Size = new System.Drawing.Size(40, 20);
            this.textBoxChasi.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(214, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Миллисекунды";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(157, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Секунды";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(82, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Минуты";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Часы";
            // 
            // groupBoxTimer
            // 
            this.groupBoxTimer.Location = new System.Drawing.Point(371, 29);
            this.groupBoxTimer.Name = "groupBoxTimer";
            this.groupBoxTimer.Size = new System.Drawing.Size(280, 560);
            this.groupBoxTimer.TabIndex = 1;
            this.groupBoxTimer.TabStop = false;
            this.groupBoxTimer.Text = "Таймер";
            // 
            // groupBoxBudilnik
            // 
            this.groupBoxBudilnik.Location = new System.Drawing.Point(673, 29);
            this.groupBoxBudilnik.Name = "groupBoxBudilnik";
            this.groupBoxBudilnik.Size = new System.Drawing.Size(271, 560);
            this.groupBoxBudilnik.TabIndex = 2;
            this.groupBoxBudilnik.TabStop = false;
            this.groupBoxBudilnik.Text = "Будильник";
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(25, 146);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(141, 89);
            this.buttonStart.TabIndex = 8;
            this.buttonStart.Text = "button1";
            this.buttonStart.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1110, 640);
            this.Controls.Add(this.groupBoxBudilnik);
            this.Controls.Add(this.groupBoxTimer);
            this.Controls.Add(this.groupBoxSekundomer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBoxSekundomer.ResumeLayout(false);
            this.groupBoxSekundomer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxSekundomer;
        private System.Windows.Forms.GroupBox groupBoxTimer;
        private System.Windows.Forms.GroupBox groupBoxBudilnik;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxMillisekundi;
        private System.Windows.Forms.TextBox textBoxSekundi;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBoxChasi;
        private System.Windows.Forms.Button buttonStart;
    }
}

