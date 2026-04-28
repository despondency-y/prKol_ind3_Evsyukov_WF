namespace prKol_ind3_Evsyukov_WF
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
            this.textBox_x = new System.Windows.Forms.TextBox();
            this.textBox_y = new System.Windows.Forms.TextBox();
            this.textBox_z = new System.Windows.Forms.TextBox();
            this.label_x = new System.Windows.Forms.Label();
            this.label_y = new System.Windows.Forms.Label();
            this.label_z = new System.Windows.Forms.Label();
            this.button_AddVectorA = new System.Windows.Forms.Button();
            this.label_Vector_A = new System.Windows.Forms.Label();
            this.label_x_b = new System.Windows.Forms.Label();
            this.label_y_b = new System.Windows.Forms.Label();
            this.label_z_b = new System.Windows.Forms.Label();
            this.label4_Vector_B = new System.Windows.Forms.Label();
            this.textBox_x_b = new System.Windows.Forms.TextBox();
            this.textBox_y_b = new System.Windows.Forms.TextBox();
            this.textBox_z_b = new System.Windows.Forms.TextBox();
            this.button_AddVectorB = new System.Windows.Forms.Button();
            this.textBox_Result = new System.Windows.Forms.TextBox();
            this.button_Sum = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button_Sub = new System.Windows.Forms.Button();
            this.button_Cosinus = new System.Windows.Forms.Button();
            this.button_Length = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_x
            // 
            this.textBox_x.Location = new System.Drawing.Point(82, 41);
            this.textBox_x.Name = "textBox_x";
            this.textBox_x.Size = new System.Drawing.Size(100, 22);
            this.textBox_x.TabIndex = 0;
            this.textBox_x.TextChanged += new System.EventHandler(this.textBox_x_TextChanged);
            // 
            // textBox_y
            // 
            this.textBox_y.Location = new System.Drawing.Point(82, 69);
            this.textBox_y.Name = "textBox_y";
            this.textBox_y.Size = new System.Drawing.Size(100, 22);
            this.textBox_y.TabIndex = 1;
            this.textBox_y.TextChanged += new System.EventHandler(this.textBox_y_TextChanged);
            // 
            // textBox_z
            // 
            this.textBox_z.Location = new System.Drawing.Point(82, 99);
            this.textBox_z.Name = "textBox_z";
            this.textBox_z.Size = new System.Drawing.Size(100, 22);
            this.textBox_z.TabIndex = 2;
            this.textBox_z.TextChanged += new System.EventHandler(this.textBox_z_TextChanged);
            // 
            // label_x
            // 
            this.label_x.AutoSize = true;
            this.label_x.Location = new System.Drawing.Point(12, 47);
            this.label_x.Name = "label_x";
            this.label_x.Size = new System.Drawing.Size(16, 16);
            this.label_x.TabIndex = 3;
            this.label_x.Text = "x:";
            // 
            // label_y
            // 
            this.label_y.AutoSize = true;
            this.label_y.Location = new System.Drawing.Point(12, 76);
            this.label_y.Name = "label_y";
            this.label_y.Size = new System.Drawing.Size(17, 16);
            this.label_y.TabIndex = 4;
            this.label_y.Text = "y:";
            // 
            // label_z
            // 
            this.label_z.AutoSize = true;
            this.label_z.Location = new System.Drawing.Point(12, 105);
            this.label_z.Name = "label_z";
            this.label_z.Size = new System.Drawing.Size(16, 16);
            this.label_z.TabIndex = 5;
            this.label_z.Text = "z:";
            // 
            // button_AddVectorA
            // 
            this.button_AddVectorA.Location = new System.Drawing.Point(15, 127);
            this.button_AddVectorA.Name = "button_AddVectorA";
            this.button_AddVectorA.Size = new System.Drawing.Size(167, 23);
            this.button_AddVectorA.TabIndex = 6;
            this.button_AddVectorA.Text = "Добавить вектор А";
            this.button_AddVectorA.UseVisualStyleBackColor = true;
            this.button_AddVectorA.Click += new System.EventHandler(this.button_AddVectorA_Click);
            // 
            // label_Vector_A
            // 
            this.label_Vector_A.AutoSize = true;
            this.label_Vector_A.Location = new System.Drawing.Point(12, 9);
            this.label_Vector_A.Name = "label_Vector_A";
            this.label_Vector_A.Size = new System.Drawing.Size(69, 16);
            this.label_Vector_A.TabIndex = 7;
            this.label_Vector_A.Text = "Вектор А:";
            this.label_Vector_A.Click += new System.EventHandler(this.label_Vector_A_Click);
            // 
            // label_x_b
            // 
            this.label_x_b.AutoSize = true;
            this.label_x_b.Location = new System.Drawing.Point(13, 207);
            this.label_x_b.Name = "label_x_b";
            this.label_x_b.Size = new System.Drawing.Size(16, 16);
            this.label_x_b.TabIndex = 8;
            this.label_x_b.Text = "x:";
            // 
            // label_y_b
            // 
            this.label_y_b.AutoSize = true;
            this.label_y_b.Location = new System.Drawing.Point(12, 240);
            this.label_y_b.Name = "label_y_b";
            this.label_y_b.Size = new System.Drawing.Size(17, 16);
            this.label_y_b.TabIndex = 9;
            this.label_y_b.Text = "y:";
            // 
            // label_z_b
            // 
            this.label_z_b.AutoSize = true;
            this.label_z_b.Location = new System.Drawing.Point(12, 271);
            this.label_z_b.Name = "label_z_b";
            this.label_z_b.Size = new System.Drawing.Size(16, 16);
            this.label_z_b.TabIndex = 10;
            this.label_z_b.Text = "z:";
            // 
            // label4_Vector_B
            // 
            this.label4_Vector_B.AutoSize = true;
            this.label4_Vector_B.Location = new System.Drawing.Point(12, 171);
            this.label4_Vector_B.Name = "label4_Vector_B";
            this.label4_Vector_B.Size = new System.Drawing.Size(69, 16);
            this.label4_Vector_B.TabIndex = 11;
            this.label4_Vector_B.Text = "Вектор B:";
            this.label4_Vector_B.Click += new System.EventHandler(this.label4_Vector_B_Click);
            // 
            // textBox_x_b
            // 
            this.textBox_x_b.Location = new System.Drawing.Point(82, 201);
            this.textBox_x_b.Name = "textBox_x_b";
            this.textBox_x_b.Size = new System.Drawing.Size(100, 22);
            this.textBox_x_b.TabIndex = 12;
            this.textBox_x_b.TextChanged += new System.EventHandler(this.textBox_x_b_TextChanged);
            // 
            // textBox_y_b
            // 
            this.textBox_y_b.Location = new System.Drawing.Point(82, 234);
            this.textBox_y_b.Name = "textBox_y_b";
            this.textBox_y_b.Size = new System.Drawing.Size(100, 22);
            this.textBox_y_b.TabIndex = 13;
            this.textBox_y_b.TextChanged += new System.EventHandler(this.textBox_y_b_TextChanged);
            // 
            // textBox_z_b
            // 
            this.textBox_z_b.Location = new System.Drawing.Point(82, 268);
            this.textBox_z_b.Name = "textBox_z_b";
            this.textBox_z_b.Size = new System.Drawing.Size(100, 22);
            this.textBox_z_b.TabIndex = 14;
            this.textBox_z_b.TextChanged += new System.EventHandler(this.textBox_z_b_TextChanged);
            // 
            // button_AddVectorB
            // 
            this.button_AddVectorB.Location = new System.Drawing.Point(15, 296);
            this.button_AddVectorB.Name = "button_AddVectorB";
            this.button_AddVectorB.Size = new System.Drawing.Size(167, 23);
            this.button_AddVectorB.TabIndex = 15;
            this.button_AddVectorB.Text = "Добавить вектор B";
            this.button_AddVectorB.UseVisualStyleBackColor = true;
            this.button_AddVectorB.Click += new System.EventHandler(this.button_AddVectorB_Click);
            // 
            // textBox_Result
            // 
            this.textBox_Result.Location = new System.Drawing.Point(308, 271);
            this.textBox_Result.Multiline = true;
            this.textBox_Result.Name = "textBox_Result";
            this.textBox_Result.Size = new System.Drawing.Size(340, 48);
            this.textBox_Result.TabIndex = 16;
            // 
            // button_Sum
            // 
            this.button_Sum.Location = new System.Drawing.Point(308, 136);
            this.button_Sum.Name = "button_Sum";
            this.button_Sum.Size = new System.Drawing.Size(200, 31);
            this.button_Sum.TabIndex = 17;
            this.button_Sum.Text = "Скалярное произведение";
            this.button_Sum.UseVisualStyleBackColor = true;
            this.button_Sum.Click += new System.EventHandler(this.button_Sum_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(308, 61);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 31);
            this.button2.TabIndex = 18;
            this.button2.Text = "Вычислить сумму";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button_Sub
            // 
            this.button_Sub.Location = new System.Drawing.Point(308, 98);
            this.button_Sub.Name = "button_Sub";
            this.button_Sub.Size = new System.Drawing.Size(200, 32);
            this.button_Sub.TabIndex = 19;
            this.button_Sub.Text = "Вычислить разницу";
            this.button_Sub.UseVisualStyleBackColor = true;
            this.button_Sub.Click += new System.EventHandler(this.button_Sub_Click);
            // 
            // button_Cosinus
            // 
            this.button_Cosinus.Location = new System.Drawing.Point(308, 173);
            this.button_Cosinus.Name = "button_Cosinus";
            this.button_Cosinus.Size = new System.Drawing.Size(200, 31);
            this.button_Cosinus.TabIndex = 20;
            this.button_Cosinus.Text = "Вычислить косинус";
            this.button_Cosinus.UseVisualStyleBackColor = true;
            this.button_Cosinus.Click += new System.EventHandler(this.button_Cosinus_Click);
            // 
            // button_Length
            // 
            this.button_Length.Location = new System.Drawing.Point(308, 210);
            this.button_Length.Name = "button_Length";
            this.button_Length.Size = new System.Drawing.Size(200, 31);
            this.button_Length.TabIndex = 21;
            this.button_Length.Text = "Вычислить длину";
            this.button_Length.UseVisualStyleBackColor = true;
            this.button_Length.Click += new System.EventHandler(this.button_Length_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_Length);
            this.Controls.Add(this.button_Cosinus);
            this.Controls.Add(this.button_Sub);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button_Sum);
            this.Controls.Add(this.textBox_Result);
            this.Controls.Add(this.button_AddVectorB);
            this.Controls.Add(this.textBox_z_b);
            this.Controls.Add(this.textBox_y_b);
            this.Controls.Add(this.textBox_x_b);
            this.Controls.Add(this.label4_Vector_B);
            this.Controls.Add(this.label_z_b);
            this.Controls.Add(this.label_y_b);
            this.Controls.Add(this.label_x_b);
            this.Controls.Add(this.label_Vector_A);
            this.Controls.Add(this.button_AddVectorA);
            this.Controls.Add(this.label_z);
            this.Controls.Add(this.label_y);
            this.Controls.Add(this.label_x);
            this.Controls.Add(this.textBox_z);
            this.Controls.Add(this.textBox_y);
            this.Controls.Add(this.textBox_x);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_x;
        private System.Windows.Forms.TextBox textBox_y;
        private System.Windows.Forms.TextBox textBox_z;
        private System.Windows.Forms.Label label_x;
        private System.Windows.Forms.Label label_y;
        private System.Windows.Forms.Label label_z;
        private System.Windows.Forms.Button button_AddVectorA;
        private System.Windows.Forms.Label label_Vector_A;
        private System.Windows.Forms.Label label_x_b;
        private System.Windows.Forms.Label label_y_b;
        private System.Windows.Forms.Label label_z_b;
        private System.Windows.Forms.Label label4_Vector_B;
        private System.Windows.Forms.TextBox textBox_x_b;
        private System.Windows.Forms.TextBox textBox_y_b;
        private System.Windows.Forms.TextBox textBox_z_b;
        private System.Windows.Forms.Button button_AddVectorB;
        private System.Windows.Forms.TextBox textBox_Result;
        private System.Windows.Forms.Button button_Sum;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button_Sub;
        private System.Windows.Forms.Button button_Cosinus;
        private System.Windows.Forms.Button button_Length;
    }
}

