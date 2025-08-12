namespace Tcc_01
{
    partial class PerfilProfessor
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
            pictureBoxFotoPerfil = new PictureBox();
            lblNome = new Label();
            lblEmail = new Label();
            lblUltimaOcorrencia = new Label();
            lblTotalAlunos = new Label();
            lblTotalTarefas = new Label();
            btnTrocarFoto = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFotoPerfil).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxFotoPerfil
            // 
            pictureBoxFotoPerfil.Location = new Point(46, 56);
            pictureBoxFotoPerfil.Name = "pictureBoxFotoPerfil";
            pictureBoxFotoPerfil.Size = new Size(200, 200);
            pictureBoxFotoPerfil.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFotoPerfil.TabIndex = 0;
            pictureBoxFotoPerfil.TabStop = false;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(364, 63);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(38, 15);
            lblNome.TabIndex = 2;
            lblNome.Text = "label1";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(364, 109);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(38, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "label1";
            // 
            // lblUltimaOcorrencia
            // 
            lblUltimaOcorrencia.AutoSize = true;
            lblUltimaOcorrencia.Location = new Point(364, 202);
            lblUltimaOcorrencia.Name = "lblUltimaOcorrencia";
            lblUltimaOcorrencia.Size = new Size(38, 15);
            lblUltimaOcorrencia.TabIndex = 5;
            lblUltimaOcorrencia.Text = "label2";
            // 
            // lblTotalAlunos
            // 
            lblTotalAlunos.AutoSize = true;
            lblTotalAlunos.Location = new Point(364, 251);
            lblTotalAlunos.Name = "lblTotalAlunos";
            lblTotalAlunos.Size = new Size(38, 15);
            lblTotalAlunos.TabIndex = 6;
            lblTotalAlunos.Text = "label2";
            // 
            // lblTotalTarefas
            // 
            lblTotalTarefas.AutoSize = true;
            lblTotalTarefas.Location = new Point(364, 297);
            lblTotalTarefas.Name = "lblTotalTarefas";
            lblTotalTarefas.Size = new Size(38, 15);
            lblTotalTarefas.TabIndex = 7;
            lblTotalTarefas.Text = "label2";
            // 
            // btnTrocarFoto
            // 
            btnTrocarFoto.Location = new Point(102, 262);
            btnTrocarFoto.Name = "btnTrocarFoto";
            btnTrocarFoto.Size = new Size(75, 23);
            btnTrocarFoto.TabIndex = 8;
            btnTrocarFoto.Text = "Foto";
            btnTrocarFoto.UseVisualStyleBackColor = true;
            btnTrocarFoto.Click += btnTrocarFoto_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 4);
            label1.Name = "label1";
            label1.Size = new Size(21, 23);
            label1.TabIndex = 9;
            label1.Text = "<";
            label1.Click += label1_Click;
            // 
            // PerfilProfessor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnTrocarFoto);
            Controls.Add(lblTotalTarefas);
            Controls.Add(lblTotalAlunos);
            Controls.Add(lblUltimaOcorrencia);
            Controls.Add(lblEmail);
            Controls.Add(lblNome);
            Controls.Add(pictureBoxFotoPerfil);
            Name = "PerfilProfessor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PerfilProfessor";
            Load += PerfilProfessor_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxFotoPerfil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxFotoPerfil;
   
        private Label lblNome;
        private Label lblEmail;
        private Label lblUltimaOcorrencia;
        private Label lblTotalAlunos;
        private Label lblTotalTarefas;
        private Button btnTrocarFoto;
        private Label label1;
    }
}