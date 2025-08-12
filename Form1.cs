using MySql.Data.MySqlClient;
using System;
using System.Net.Mail;
using System.Net;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Tcc_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        public void EnviarEmail(string destinatario, string assunto, string corpo)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("schooledusync@gmail.com", "School EduSync", System.Text.Encoding.UTF8);
                mail.To.Add(destinatario);
                mail.Subject = assunto;
                mail.SubjectEncoding = System.Text.Encoding.UTF8;
                mail.Body = corpo;
                mail.BodyEncoding = System.Text.Encoding.UTF8;
                mail.IsBodyHtml = false;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("schooledusync@gmail.com", "htsq dqmi yerh ahpp");
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;
                    smtp.Send(mail);
                }

                MessageBox.Show("E-mail enviado com sucesso!");
            }
            catch (SmtpException smtpEx)
            {
                MessageBox.Show("Erro SMTP: " + smtpEx.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar e-mail: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool EmailFormatoValido(string email)
        {
            string padrao = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, padrao, RegexOptions.IgnoreCase);
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 Validação de formato
            if (!EmailFormatoValido(email))
            {
                MessageBox.Show("O formato do e-mail não parece válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // 🔹 Verificação de domínio


            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    var cmdProf = new MySqlCommand("SELECT * FROM professores WHERE email = @email AND senha = @senha", conn);
                    cmdProf.Parameters.AddWithValue("@email", email);
                    cmdProf.Parameters.AddWithValue("@senha", senha);
                    var readerProf = cmdProf.ExecuteReader();

                    if (readerProf.Read())
                    {
                        int id = Convert.ToInt32(readerProf["id_professor"]);
                        string nome = readerProf["nome"].ToString();
                        readerProf.Close();

                        LogAcesso.RegistrarLog(id, "Professor");

                        UsuarioLogado usuario = new UsuarioLogado
                        {
                            Id = id,
                            Nome = nome,
                            Tipo = "Professor"
                        };

                        TelaProfessor profForm = new TelaProfessor(usuario);
                        profForm.Show();
                        this.Hide();
                        return;
                    }
                    readerProf.Close();

                    var cmdAluno = new MySqlCommand("SELECT * FROM alunos WHERE email = @email AND senha = @senha", conn);
                    cmdAluno.Parameters.AddWithValue("@email", email);
                    cmdAluno.Parameters.AddWithValue("@senha", senha);
                    var readerAluno = cmdAluno.ExecuteReader();

                    if (readerAluno.Read())
                    {
                        int id = Convert.ToInt32(readerAluno["id_aluno"]);
                        string nome = readerAluno["nome"].ToString();
                        readerAluno.Close();

                        LogAcesso.RegistrarLog(id, "Aluno");

                        UsuarioLogado usuario = new UsuarioLogado
                        {
                            Id = id,
                            Nome = nome,
                            Tipo = "Aluno"
                        };

                       
                    }
                    readerAluno.Close();

                    MessageBox.Show("Credenciais inválidas.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar fazer login: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormEsqueciSenha esqueci = new FormEsqueciSenha();
            esqueci.Show();
            this.Hide();
        }
    }
}
