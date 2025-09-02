namespace CalculatorProjectlol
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
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            txtPantalla = new TextBox();
            btnClear = new Button();
            btnBack = new Button();
            btnPunto = new Button();
            btnIgual = new Button();
            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnSuma = new Button();
            btnResta = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            btnMPlus = new Button();
            btnMMinus = new Button();
            btnMC = new Button();
            btnMR = new Button();
            btnPow = new Button();
            btnSqrt = new Button();
            btnPi = new Button();
            btnLog = new Button();
            btnSin = new Button();
            btnCos = new Button();
            btnTan = new Button();
            btnAbs = new Button();
            SuspendLayout();
            // 
            // txtPantalla
            // 
            txtPantalla.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            txtPantalla.Location = new Point(12, 12);
            txtPantalla.Name = "txtPantalla";
            txtPantalla.ReadOnly = true;
            txtPantalla.Size = new Size(396, 52);
            txtPantalla.TabIndex = 0;
            txtPantalla.TextAlign = HorizontalAlignment.Right;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F);
            btnClear.Location = new Point(12, 80);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 50);
            btnClear.TabIndex = 1;
            btnClear.Text = "C";
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 12F);
            btnBack.Location = new Point(93, 80);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 50);
            btnBack.TabIndex = 2;
            btnBack.Text = "←";
            btnBack.Click += btnBack_Click;
            // 
            // btnPunto
            // 
            btnPunto.Font = new Font("Segoe UI", 12F);
            btnPunto.Location = new Point(174, 320);
            btnPunto.Name = "btnPunto";
            btnPunto.Size = new Size(75, 50);
            btnPunto.TabIndex = 18;
            btnPunto.Text = ".";
            btnPunto.Click += btnPunto_Click;
            // 
            // btnIgual
            // 
            btnIgual.Font = new Font("Segoe UI", 12F);
            btnIgual.Location = new Point(255, 260);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(75, 110);
            btnIgual.TabIndex = 16;
            btnIgual.Text = "=";
            btnIgual.Click += btnIgual_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 12F);
            btn0.Location = new Point(12, 320);
            btn0.Name = "btn0";
            btn0.Size = new Size(156, 50);
            btn0.TabIndex = 17;
            btn0.Text = "0";
            btn0.Click += btnNumero_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 12F);
            btn1.Location = new Point(12, 260);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 50);
            btn1.TabIndex = 13;
            btn1.Text = "1";
            btn1.Click += btnNumero_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 12F);
            btn2.Location = new Point(93, 260);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 50);
            btn2.TabIndex = 14;
            btn2.Text = "2";
            btn2.Click += btnNumero_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 12F);
            btn3.Location = new Point(174, 260);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 50);
            btn3.TabIndex = 15;
            btn3.Text = "3";
            btn3.Click += btnNumero_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 12F);
            btn4.Location = new Point(12, 200);
            btn4.Name = "btn4";
            btn4.Size = new Size(75, 50);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.Click += btnNumero_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 12F);
            btn5.Location = new Point(93, 200);
            btn5.Name = "btn5";
            btn5.Size = new Size(75, 50);
            btn5.TabIndex = 10;
            btn5.Text = "5";
            btn5.Click += btnNumero_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 12F);
            btn6.Location = new Point(174, 200);
            btn6.Name = "btn6";
            btn6.Size = new Size(75, 50);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.Click += btnNumero_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 12F);
            btn7.Location = new Point(12, 140);
            btn7.Name = "btn7";
            btn7.Size = new Size(75, 50);
            btn7.TabIndex = 5;
            btn7.Text = "7";
            btn7.Click += btnNumero_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 12F);
            btn8.Location = new Point(93, 140);
            btn8.Name = "btn8";
            btn8.Size = new Size(75, 50);
            btn8.TabIndex = 6;
            btn8.Text = "8";
            btn8.Click += btnNumero_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 12F);
            btn9.Location = new Point(174, 140);
            btn9.Name = "btn9";
            btn9.Size = new Size(75, 50);
            btn9.TabIndex = 7;
            btn9.Text = "9";
            btn9.Click += btnNumero_Click;
            // 
            // btnSuma
            // 
            btnSuma.Font = new Font("Segoe UI", 12F);
            btnSuma.Location = new Point(255, 200);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(75, 50);
            btnSuma.TabIndex = 12;
            btnSuma.Text = "+";
            btnSuma.Click += btnOperacion_Click;
            // 
            // btnResta
            // 
            btnResta.Font = new Font("Segoe UI", 12F);
            btnResta.Location = new Point(255, 140);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(75, 50);
            btnResta.TabIndex = 8;
            btnResta.Text = "−";
            btnResta.Click += btnOperacion_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Font = new Font("Segoe UI", 12F);
            btnMultiplicar.Location = new Point(255, 80);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(75, 50);
            btnMultiplicar.TabIndex = 4;
            btnMultiplicar.Text = "×";
            btnMultiplicar.Click += btnOperacion_Click;
            // 
            // btnDividir
            // 
            btnDividir.Font = new Font("Segoe UI", 12F);
            btnDividir.Location = new Point(174, 80);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(75, 50);
            btnDividir.TabIndex = 3;
            btnDividir.Text = "÷";
            btnDividir.Click += btnOperacion_Click;
            // 
            // btnMPlus
            // 
            btnMPlus.Font = new Font("Segoe UI", 10F);
            btnMPlus.Location = new Point(336, 80);
            btnMPlus.Name = "btnMPlus";
            btnMPlus.Size = new Size(72, 40);
            btnMPlus.TabIndex = 19;
            btnMPlus.Text = "M+";
            btnMPlus.Click += btnMPlus_Click;
            // 
            // btnMMinus
            // 
            btnMMinus.Font = new Font("Segoe UI", 10F);
            btnMMinus.Location = new Point(336, 125);
            btnMMinus.Name = "btnMMinus";
            btnMMinus.Size = new Size(72, 40);
            btnMMinus.TabIndex = 20;
            btnMMinus.Text = "M-";
            btnMMinus.Click += btnMMinus_Click;
            // 
            // btnMC
            // 
            btnMC.Font = new Font("Segoe UI", 10F);
            btnMC.Location = new Point(336, 170);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(72, 40);
            btnMC.TabIndex = 21;
            btnMC.Text = "MC";
            btnMC.Click += btnMC_Click;
            // 
            // btnMR
            // 
            btnMR.Font = new Font("Segoe UI", 10F);
            btnMR.Location = new Point(336, 215);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(72, 40);
            btnMR.TabIndex = 22;
            btnMR.Text = "MR";
            btnMR.Click += btnMR_Click;
            // 
            // btnPow
            // 
            btnPow.Location = new Point(12, 380);
            btnPow.Name = "btnPow";
            btnPow.Size = new Size(75, 40);
            btnPow.TabIndex = 23;
            btnPow.Text = "^";
            btnPow.Click += btnOperacion_Click;
            // 
            // btnSqrt
            // 
            btnSqrt.Location = new Point(93, 380);
            btnSqrt.Name = "btnSqrt";
            btnSqrt.Size = new Size(75, 40);
            btnSqrt.TabIndex = 24;
            btnSqrt.Text = "√";
            btnSqrt.Click += btnSqrt_Click;
            // 
            // btnPi
            // 
            btnPi.Location = new Point(174, 380);
            btnPi.Name = "btnPi";
            btnPi.Size = new Size(75, 40);
            btnPi.TabIndex = 25;
            btnPi.Text = "π";
            btnPi.Click += btnPi_Click;
            // 
            // btnLog
            // 
            btnLog.Location = new Point(255, 380);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(75, 40);
            btnLog.TabIndex = 26;
            btnLog.Text = "Log";
            btnLog.Click += btnLog_Click;
            // 
            // btnSin
            // 
            btnSin.Location = new Point(12, 430);
            btnSin.Name = "btnSin";
            btnSin.Size = new Size(75, 40);
            btnSin.TabIndex = 27;
            btnSin.Text = "Sin";
            btnSin.Click += btnSin_Click;
            // 
            // btnCos
            // 
            btnCos.Location = new Point(93, 430);
            btnCos.Name = "btnCos";
            btnCos.Size = new Size(75, 40);
            btnCos.TabIndex = 28;
            btnCos.Text = "Cos";
            btnCos.Click += btnCos_Click;
            // 
            // btnTan
            // 
            btnTan.Location = new Point(174, 430);
            btnTan.Name = "btnTan";
            btnTan.Size = new Size(75, 40);
            btnTan.TabIndex = 29;
            btnTan.Text = "Tan";
            btnTan.Click += btnTan_Click;
            // 
            // btnAbs
            // 
            btnAbs.Location = new Point(255, 430);
            btnAbs.Name = "btnAbs";
            btnAbs.Size = new Size(75, 40);
            btnAbs.TabIndex = 30;
            btnAbs.Text = "|x|";
            btnAbs.Click += btnAbs_Click;
            // 
            // Form1
            // 
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(420, 490);
            Controls.Add(txtPantalla);
            Controls.Add(btnClear);
            Controls.Add(btnBack);
            Controls.Add(btnDividir);
            Controls.Add(btnMultiplicar);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btnResta);
            Controls.Add(btn4);
            Controls.Add(btn5);
            Controls.Add(btn6);
            Controls.Add(btnSuma);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btnIgual);
            Controls.Add(btn0);
            Controls.Add(btnPunto);
            Controls.Add(btnMPlus);
            Controls.Add(btnMMinus);
            Controls.Add(btnMC);
            Controls.Add(btnMR);
            Controls.Add(btnPow);
            Controls.Add(btnSqrt);
            Controls.Add(btnPi);
            Controls.Add(btnLog);
            Controls.Add(btnSin);
            Controls.Add(btnCos);
            Controls.Add(btnTan);
            Controls.Add(btnAbs);
            Name = "Form1";
            Text = "Calculatorprojectlol";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPantalla;
        private Button btnClear;
        private Button btnBack;
        private Button btnPunto;
        private Button btnIgual;

        private Button btn0;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn7;
        private Button btn8;
        private Button btn9;

        private Button btnSuma;
        private Button btnResta;
        private Button btnMultiplicar;
        private Button btnDividir;

        // Memoria
        private Button btnMPlus;
        private Button btnMMinus;
        private Button btnMC;
        private Button btnMR;

        // Científicos
        private Button btnPow;
        private Button btnSqrt;
        private Button btnPi;
        private Button btnLog;

        // Extra
        private Button btnSin;
        private Button btnCos;
        private Button btnTan;
        private Button btnAbs;
    }
}
