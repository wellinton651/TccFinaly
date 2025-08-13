namespace Tcc_01
{
    partial class TelaCurricularProfessor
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
            cmbTurma = new ComboBox();
            cmbDisciplina = new ComboBox();
            cmbPeriodo = new ComboBox();
            cmbDiaSemana = new ComboBox();
            btnCadastrar = new Button();
            txtCargaHoraria = new TextBox();
            txtHorario = new MaskedTextBox();
            panel1 = new Panel();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbTurma
            // 
            cmbTurma.FormattingEnabled = true;
            cmbTurma.Location = new Point(63, 155);
            cmbTurma.Name = "cmbTurma";
            cmbTurma.Size = new Size(286, 23);
            cmbTurma.TabIndex = 0;
            // 
            // cmbDisciplina
            // 
            cmbDisciplina.FormattingEnabled = true;
            cmbDisciplina.Location = new Point(405, 155);
            cmbDisciplina.Name = "cmbDisciplina";
            cmbDisciplina.Size = new Size(286, 23);
            cmbDisciplina.TabIndex = 1;
            // 
            // cmbPeriodo
            // 
            cmbPeriodo.FormattingEnabled = true;
            cmbPeriodo.Location = new Point(63, 265);
            cmbPeriodo.Name = "cmbPeriodo";
            cmbPeriodo.Size = new Size(286, 23);
            cmbPeriodo.TabIndex = 2;
            // 
            // cmbDiaSemana
            // 
            cmbDiaSemana.FormattingEnabled = true;
            cmbDiaSemana.Location = new Point(405, 265);
            cmbDiaSemana.Name = "cmbDiaSemana";
            cmbDiaSemana.Size = new Size(286, 23);
            cmbDiaSemana.TabIndex = 3;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(336, 327);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click_1;
            // 
            // txtCargaHoraria
            // 
            txtCargaHoraria.Location = new Point(63, 210);
            txtCargaHoraria.Name = "txtCargaHoraria";
            txtCargaHoraria.Size = new Size(191, 23);
            txtCargaHoraria.TabIndex = 5;
            // 
            // txtHorario
            // 
            txtHorario.Location = new Point(275, 210);
            txtHorario.Mask = "00:00";
            txtHorario.Name = "txtHorario";
            txtHorario.Size = new Size(74, 23);
            txtHorario.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 48);
            panel1.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(12, 10);
            label4.Name = "label4";
            label4.Size = new Size(21, 21);
            label4.TabIndex = 1;
            label4.Text = "<";
            label4.Click += label4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(312, 13);
            label1.Name = "label1";
            label1.Size = new Size(156, 21);
            label1.TabIndex = 0;
            label1.Text = "Cadastro Curricular";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 136);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 9;
            label2.Text = "Turma";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(406, 136);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 10;
            label3.Text = "Disciplina";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(276, 192);
            label5.Name = "label5";
            label5.Size = new Size(47, 15);
            label5.TabIndex = 12;
            label5.Text = "Horário";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(64, 247);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 13;
            label6.Text = "Período";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(405, 246);
            label7.Name = "label7";
            label7.Size = new Size(85, 15);
            label7.TabIndex = 14;
            label7.Text = "Dia da Semana";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(67, 193);
            label8.Name = "label8";
            label8.Size = new Size(80, 15);
            label8.TabIndex = 16;
            label8.Text = "Carga Horária";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(720, 51);
            label9.Name = "label9";
            label9.Size = new Size(77, 15);
            label9.TabIndex = 17;
            label9.Text = "Tela  Aluno >";
            label9.Click += label9_Click;
            // 
            // TelaCurricularProfessor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(txtHorario);
            Controls.Add(txtCargaHoraria);
            Controls.Add(btnCadastrar);
            Controls.Add(cmbDiaSemana);
            Controls.Add(cmbPeriodo);
            Controls.Add(cmbDisciplina);
            Controls.Add(cmbTurma);
            Name = "TelaCurricularProfessor";
            Text = "TelaCurricularProfessor";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTurma;
        private ComboBox cmbDisciplina;
        private ComboBox cmbPeriodo;
        private ComboBox cmbDiaSemana;
        private Button btnCadastrar;
        private TextBox txtCargaHoraria;
        private MaskedTextBox txtHorario;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label4;
        private Label label9;
    }
}