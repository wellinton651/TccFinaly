using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Tcc_01
{
    public partial class FormEsqueciSenha : Form
    {
        public FormEsqueciSenha()
        {
            InitializeComponent();
        }

        private string GerarSenhaAleatoria(int tamanho = 8)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(caracteres, tamanho)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void EnviarEmail(string para, string assunto, string mensagem)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");

                mail.From = new MailAddress("schooledusync@gmail.com");
                mail.To.Add(para);
                mail.Subject = assunto;
                mail.Body = mensagem;

                smtp.Port = 587;
                smtp.Credentials = new NetworkCredential("schooledusync@gmail.com", "htsq dqmi yerh ahpp");
                smtp.EnableSsl = true;

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar e-mail: " + ex.Message);
            }
        }


        private void btnGerarSenha_Click(object sender, EventArgs e)
        {

            string emailProfessor = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(emailProfessor))
            {
                MessageBox.Show("Digite seu e-mail!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conexao = new MySqlConnection("server=localhost;database=sistema_escolar;uid=root;pwd=daitogito651"))
                {
                    conexao.Open();

                    // Verifica se o e-mail existe
                    MySqlCommand cmd = new MySqlCommand("SELECT id_professor FROM professores WHERE email = @Email", conexao);
                    cmd.Parameters.AddWithValue("@Email", emailProfessor);
                    object resultado = cmd.ExecuteScalar();

                    if (resultado == null)
                    {
                        MessageBox.Show("E-mail não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Gera nova senha
                    string novaSenha = GerarSenhaAleatoria();

                    // Atualiza no banco
                    MySqlCommand updateCmd = new MySqlCommand("UPDATE professores SET senha = @Senha WHERE email = @Email", conexao);
                    updateCmd.Parameters.AddWithValue("@Senha", novaSenha);
                    updateCmd.Parameters.AddWithValue("@Email", emailProfessor);
                    updateCmd.ExecuteNonQuery();

                    // Envia por e-mail
                    EnviarEmail(emailProfessor, "Nova Senha", $"Sua nova senha é: {novaSenha}");

                    MessageBox.Show("Nova senha enviada para seu e-mail!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
    }
}

