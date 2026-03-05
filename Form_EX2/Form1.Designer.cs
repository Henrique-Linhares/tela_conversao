namespace Form_EX2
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
            PB_Faren = new ProgressBar();
            Btn_Temp = new Button();
            Txt_valor = new TextBox();
            Lb_titulo = new Label();
            label1 = new Label();
            label2 = new Label();
            PB_Kelvin = new ProgressBar();
            LB_Far = new Label();
            LB_Kelvin = new Label();
            Btn_sair = new Button();
            SuspendLayout();
            // 
            // PB_Faren
            // 
            PB_Faren.Location = new Point(110, 260);
            PB_Faren.Maximum = 212;
            PB_Faren.Name = "PB_Faren";
            PB_Faren.Size = new Size(290, 44);
            PB_Faren.TabIndex = 0;
            // 
            // Btn_Temp
            // 
            Btn_Temp.Location = new Point(206, 102);
            Btn_Temp.Name = "Btn_Temp";
            Btn_Temp.Size = new Size(112, 34);
            Btn_Temp.TabIndex = 1;
            Btn_Temp.Text = "Ok";
            Btn_Temp.UseVisualStyleBackColor = true;
            Btn_Temp.Click += Btn_Temp_Click;
            // 
            // Txt_valor
            // 
            Txt_valor.Location = new Point(36, 102);
            Txt_valor.Name = "Txt_valor";
            Txt_valor.Size = new Size(150, 31);
            Txt_valor.TabIndex = 2;
            // 
            // Lb_titulo
            // 
            Lb_titulo.AutoSize = true;
            Lb_titulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            Lb_titulo.Location = new Point(371, 9);
            Lb_titulo.Name = "Lb_titulo";
            Lb_titulo.Size = new Size(220, 54);
            Lb_titulo.TabIndex = 3;
            Lb_titulo.Text = "Conversão";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 268);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 5;
            label1.Text = "Fahrenheit ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(468, 268);
            label2.Name = "label2";
            label2.Size = new Size(58, 25);
            label2.TabIndex = 7;
            label2.Text = "Kelvin";
            // 
            // PB_Kelvin
            // 
            PB_Kelvin.Location = new Point(532, 260);
            PB_Kelvin.Maximum = 373;
            PB_Kelvin.Name = "PB_Kelvin";
            PB_Kelvin.Size = new Size(415, 44);
            PB_Kelvin.TabIndex = 6;
            // 
            // LB_Far
            // 
            LB_Far.AutoSize = true;
            LB_Far.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            LB_Far.Location = new Point(224, 203);
            LB_Far.Name = "LB_Far";
            LB_Far.Size = new Size(46, 54);
            LB_Far.TabIndex = 8;
            LB_Far.Text = "0";
            // 
            // LB_Kelvin
            // 
            LB_Kelvin.AutoSize = true;
            LB_Kelvin.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            LB_Kelvin.Location = new Point(707, 307);
            LB_Kelvin.Name = "LB_Kelvin";
            LB_Kelvin.Size = new Size(46, 54);
            LB_Kelvin.TabIndex = 9;
            LB_Kelvin.Text = "0";
            // 
            // Btn_sair
            // 
            Btn_sair.Location = new Point(670, 434);
            Btn_sair.Name = "Btn_sair";
            Btn_sair.Size = new Size(200, 53);
            Btn_sair.TabIndex = 10;
            Btn_sair.Text = "Sair";
            Btn_sair.UseVisualStyleBackColor = true;
            Btn_sair.Click += Btn_sair_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(986, 532);
            Controls.Add(Btn_sair);
            Controls.Add(LB_Kelvin);
            Controls.Add(LB_Far);
            Controls.Add(label2);
            Controls.Add(PB_Kelvin);
            Controls.Add(label1);
            Controls.Add(Lb_titulo);
            Controls.Add(Txt_valor);
            Controls.Add(Btn_Temp);
            Controls.Add(PB_Faren);
            Name = "Form1";
            Text = "Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar PB_Faren;
        private Button Btn_Temp;
        private TextBox Txt_valor;
        private Label Lb_titulo;
        private Label label1;
        private Label label2;
        private ProgressBar PB_Kelvin;
        private Label LB_Far;
        private Label LB_Kelvin;
        private Button Btn_sair;
    }
}
