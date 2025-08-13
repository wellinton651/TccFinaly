namespace Tcc_01
{
    partial class TelaCurricularAluno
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
            dgvProgramacao = new DataGridView();
            label1 = new Label();
            dgvHorarios = new DataGridView();
            monthCalendar = new MonthCalendar();
            cmbPeriodo = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvProgramacao).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).BeginInit();
            SuspendLayout();
            // 
            // dgvProgramacao
            // 
            dgvProgramacao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgramacao.Location = new Point(12, 27);
            dgvProgramacao.Name = "dgvProgramacao";
            dgvProgramacao.Size = new Size(265, 138);
            dgvProgramacao.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(136, 15);
            label1.TabIndex = 1;
            label1.Text = "Suas Matérias e Horários";
            // 
            // dgvHorarios
            // 
            dgvHorarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorarios.Location = new Point(607, 27);
            dgvHorarios.Name = "dgvHorarios";
            dgvHorarios.Size = new Size(293, 192);
            dgvHorarios.TabIndex = 2;
            // 
            // monthCalendar
            // 
            monthCalendar.Location = new Point(637, 231);
            monthCalendar.Name = "monthCalendar";
            monthCalendar.TabIndex = 3;
            // 
            // cmbPeriodo
            // 
            cmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodo.FormattingEnabled = true;
            cmbPeriodo.Location = new Point(695, 405);
            cmbPeriodo.Name = "cmbPeriodo";
            cmbPeriodo.Size = new Size(121, 23);
            cmbPeriodo.TabIndex = 4;
            // 
            // TelaCurricularAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(913, 450);
            Controls.Add(cmbPeriodo);
            Controls.Add(monthCalendar);
            Controls.Add(dgvHorarios);
            Controls.Add(label1);
            Controls.Add(dgvProgramacao);
            Name = "TelaCurricularAluno";
            Text = "TelaCurricularAluno";
            ((System.ComponentModel.ISupportInitialize)dgvProgramacao).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProgramacao;
        private Label label1;
        private DataGridView dgvHorarios;
        private MonthCalendar monthCalendar;
        private ComboBox cmbPeriodo;
    }
}