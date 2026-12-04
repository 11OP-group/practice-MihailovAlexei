namespace WindowsFormCharts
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartGraf = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxH = new System.Windows.Forms.TextBox();
            this.textBoxB = new System.Windows.Forms.TextBox();
            this.textBoxA = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ButtonGraf = new System.Windows.Forms.Button();
            this.textBoxCoordinates = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.labelGraf = new System.Windows.Forms.Label();
            this.textBoxK4 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxK2 = new System.Windows.Forms.TextBox();
            this.textBoxK3 = new System.Windows.Forms.TextBox();
            this.textBoxK1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartGraf)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // chartGraf
            // 
            this.chartGraf.BackColor = System.Drawing.Color.Moccasin;
            this.chartGraf.BackSecondaryColor = System.Drawing.SystemColors.Info;
            this.chartGraf.BorderlineColor = System.Drawing.Color.Ivory;
            chartArea2.Name = "ChartArea1";
            this.chartGraf.ChartAreas.Add(chartArea2);
            this.chartGraf.Location = new System.Drawing.Point(8, 64);
            this.chartGraf.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.chartGraf.Name = "chartGraf";
            this.chartGraf.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Bright;
            series2.BorderWidth = 2;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Name = "Series1";
            this.chartGraf.Series.Add(series2);
            this.chartGraf.Size = new System.Drawing.Size(576, 408);
            this.chartGraf.TabIndex = 0;
            this.chartGraf.Text = "chartGraf";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Moccasin;
            this.groupBox1.Controls.Add(this.textBoxH);
            this.groupBox1.Controls.Add(this.textBoxB);
            this.groupBox1.Controls.Add(this.textBoxA);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(8, 8);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox1.Size = new System.Drawing.Size(576, 48);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Входные данные";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // textBoxH
            // 
            this.textBoxH.Location = new System.Drawing.Point(408, 16);
            this.textBoxH.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxH.Name = "textBoxH";
            this.textBoxH.Size = new System.Drawing.Size(152, 22);
            this.textBoxH.TabIndex = 5;
            this.textBoxH.Text = "0,1";
            // 
            // textBoxB
            // 
            this.textBoxB.Location = new System.Drawing.Point(224, 16);
            this.textBoxB.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxB.Name = "textBoxB";
            this.textBoxB.Size = new System.Drawing.Size(152, 22);
            this.textBoxB.TabIndex = 4;
            this.textBoxB.Text = "10";
            // 
            // textBoxA
            // 
            this.textBoxA.Location = new System.Drawing.Point(40, 16);
            this.textBoxA.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxA.Name = "textBoxA";
            this.textBoxA.Size = new System.Drawing.Size(152, 22);
            this.textBoxA.TabIndex = 3;
            this.textBoxA.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(392, 21);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 14);
            this.label3.TabIndex = 2;
            this.label3.Text = "h";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(208, 21);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "b";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "a";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ButtonGraf
            // 
            this.ButtonGraf.BackColor = System.Drawing.Color.Moccasin;
            this.ButtonGraf.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ButtonGraf.Location = new System.Drawing.Point(592, 194);
            this.ButtonGraf.Name = "ButtonGraf";
            this.ButtonGraf.Size = new System.Drawing.Size(200, 40);
            this.ButtonGraf.TabIndex = 2;
            this.ButtonGraf.Text = "Построить график";
            this.ButtonGraf.UseVisualStyleBackColor = false;
            this.ButtonGraf.Click += new System.EventHandler(this.ButtonGraf_Click);
            // 
            // textBoxCoordinates
            // 
            this.textBoxCoordinates.Location = new System.Drawing.Point(592, 288);
            this.textBoxCoordinates.Multiline = true;
            this.textBoxCoordinates.Name = "textBoxCoordinates";
            this.textBoxCoordinates.Size = new System.Drawing.Size(200, 184);
            this.textBoxCoordinates.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Moccasin;
            this.groupBox2.Controls.Add(this.labelGraf);
            this.groupBox2.Controls.Add(this.textBoxK4);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.textBoxK2);
            this.groupBox2.Controls.Add(this.textBoxK3);
            this.groupBox2.Controls.Add(this.textBoxK1);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(592, 8);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox2.Size = new System.Drawing.Size(200, 180);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Настройка функции";
            // 
            // labelGraf
            // 
            this.labelGraf.AutoSize = true;
            this.labelGraf.Location = new System.Drawing.Point(0, 32);
            this.labelGraf.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelGraf.Name = "labelGraf";
            this.labelGraf.Size = new System.Drawing.Size(38, 14);
            this.labelGraf.TabIndex = 8;
            this.labelGraf.Text = "F(x) = ";
            // 
            // textBoxK4
            // 
            this.textBoxK4.Location = new System.Drawing.Point(32, 143);
            this.textBoxK4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxK4.Name = "textBoxK4";
            this.textBoxK4.Size = new System.Drawing.Size(152, 22);
            this.textBoxK4.TabIndex = 7;
            this.textBoxK4.Text = "1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 148);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(19, 14);
            this.label7.TabIndex = 6;
            this.label7.Text = "k4";
            // 
            // textBoxK2
            // 
            this.textBoxK2.Location = new System.Drawing.Point(32, 95);
            this.textBoxK2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxK2.Name = "textBoxK2";
            this.textBoxK2.Size = new System.Drawing.Size(152, 22);
            this.textBoxK2.TabIndex = 5;
            this.textBoxK2.Text = "1";
            // 
            // textBoxK3
            // 
            this.textBoxK3.Location = new System.Drawing.Point(32, 119);
            this.textBoxK3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxK3.Name = "textBoxK3";
            this.textBoxK3.Size = new System.Drawing.Size(152, 22);
            this.textBoxK3.TabIndex = 4;
            this.textBoxK3.Text = "1";
            this.textBoxK3.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBoxK1
            // 
            this.textBoxK1.Location = new System.Drawing.Point(32, 71);
            this.textBoxK1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxK1.Name = "textBoxK1";
            this.textBoxK1.Size = new System.Drawing.Size(152, 22);
            this.textBoxK1.TabIndex = 3;
            this.textBoxK1.Text = "1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 100);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 14);
            this.label4.TabIndex = 2;
            this.label4.Text = "k2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 124);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(19, 14);
            this.label5.TabIndex = 1;
            this.label5.Text = "k3";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 76);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 14);
            this.label6.TabIndex = 0;
            this.label6.Text = "k1";
            // 
            // buttonSave
            // 
            this.buttonSave.BackColor = System.Drawing.Color.Moccasin;
            this.buttonSave.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonSave.Location = new System.Drawing.Point(592, 240);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(200, 40);
            this.buttonSave.TabIndex = 7;
            this.buttonSave.Text = "Сохраниеть график";
            this.buttonSave.UseVisualStyleBackColor = false;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 485);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.textBoxCoordinates);
            this.Controls.Add(this.ButtonGraf);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chartGraf);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chartGraf)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartGraf;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxH;
        private System.Windows.Forms.TextBox textBoxB;
        private System.Windows.Forms.TextBox textBoxA;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button ButtonGraf;
        private System.Windows.Forms.TextBox textBoxCoordinates;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textBoxK2;
        private System.Windows.Forms.TextBox textBoxK3;
        private System.Windows.Forms.TextBox textBoxK1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelGraf;
        private System.Windows.Forms.TextBox textBoxK4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonSave;
    }
}

