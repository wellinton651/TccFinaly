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

            // 🔹 1. Checagem de campos obrigatórios
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 2. Validação de formato do e-mail (BLOQUEIA se inválido)
            if (!EmailFormatoValido(email))
            {
                MessageBox.Show("O formato do e-mail não é válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Para aqui
            }

            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    // ---------- LOGIN PROFESSOR ----------
                    var cmdProf = new MySqlCommand(
                        "SELECT id_professor, nome FROM professores WHERE email = @email AND senha = @senha", conn);
                    cmdProf.Parameters.AddWithValue("@email", email);
                    cmdProf.Parameters.AddWithValue("@senha", senha);

                    using (var readerProf = cmdProf.ExecuteReader())
                    {
                        if (readerProf.Read())
                        {
                            int id = readerProf.GetInt32("id_professor");
                            string nome = readerProf.GetString("nome");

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
                    }


                    // ---------- LOGIN ALUNO ----------
                    var cmdAluno = new MySqlCommand(
                        "SELECT id_aluno, nome FROM alunos WHERE email = @email AND senha = @senha", conn);
                    cmdAluno.Parameters.AddWithValue("@email", email);
                    cmdAluno.Parameters.AddWithValue("@senha", senha);

                    using (var readerAluno = cmdAluno.ExecuteReader())
                    {
                        if (readerAluno.Read())
                        {
                            int id = readerAluno.GetInt32("id_aluno");
                            string nome = readerAluno.GetString("nome");

                            LogAcesso.RegistrarLog(id, "Aluno");

                            UsuarioLogado usuario = new UsuarioLogado
                            {
                                Id = id,
                                Nome = nome,
                                Tipo = "Aluno"
                            };


                        }
                    }

                    // 🔹 Nenhum login encontrado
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
