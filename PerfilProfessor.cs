using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class PerfilProfessor : Form
    {
        private int idProfessor;
        private string conexaoString = "server=localhost;database=sistema_escolar;uid=root;pwd=daitogito651";

        public PerfilProfessor(int idProfessor)
        {
            InitializeComponent();


            if (idProfessor <= 0)
            {
                MessageBox.Show("ID do professor inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.idProfessor = idProfessor;

            CarregarDadosProfessor();
            CarregarFotoPerfil();
            CarregarUltimaOcorrencia();
            CarregarEstatisticas();
        }

        private void CarregarDadosProfessor()
        {
            using var conexao = new MySqlConnection(conexaoString);
            conexao.Open();

            string sql = "SELECT nome, email FROM professores WHERE id_professor = @Id";
            using var cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@Id", idProfessor);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lblNome.Text = reader.GetString("nome");
                lblEmail.Text = reader.GetString("email");
            }
        }

        private void CarregarFotoPerfil()
        {
            using var conexao = new MySqlConnection(conexaoString);
            conexao.Open();

            string sql = "SELECT foto_perfil FROM professores WHERE id_professor = @Id LIMIT 1";
            using var cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@Id", idProfessor);

            var fotoObj = cmd.ExecuteScalar();
            if (fotoObj != DBNull.Value && fotoObj != null)
            {
                byte[] fotoBytes = (byte[])fotoObj;
                using var ms = new MemoryStream(fotoBytes);
                pictureBoxFotoPerfil.Image = Image.FromStream(ms);
            }
            else
            {
                pictureBoxFotoPerfil.Image = Image.FromFile(@"C:\Users\daito.WELLINTON_BOOK\Downloads\1d45ba2d-d3b7-4487-8348-d1e73fca4993.jpeg");
            }
        }

        private void CarregarUltimaOcorrencia()
        {
            using var conexao = new MySqlConnection(conexaoString);
            conexao.Open();

            string sql = @"
                SELECT data_ocorrencias, descricao 
                FROM ocorrencias 
                WHERE id_professor = @Id
                ORDER BY data_ocorrencias DESC
                LIMIT 1";

            using var cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@Id", idProfessor);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                DateTime data = reader.GetDateTime("data_ocorrencias");
                string desc = reader.GetString("descricao");
                lblUltimaOcorrencia.Text = $"Última ocorrência em {data:dd/MM/yyyy}: {desc}";
            }
            else
            {
                lblUltimaOcorrencia.Text = "Nenhuma ocorrência registrada.";
            }
        }

        private void CarregarEstatisticas()
        {
            using var conexao = new MySqlConnection(conexaoString);
            conexao.Open();

            string sqlAlunos = @"
                SELECT COUNT(DISTINCT a.id_aluno)
                FROM alunos a
                INNER JOIN turmas t ON a.id_turma = t.id_turma
                INNER JOIN tarefas ta ON ta.id_turma = t.id_turma
                WHERE ta.id_professor = @Id";

            using var cmdAlunos = new MySqlCommand(sqlAlunos, conexao);
            cmdAlunos.Parameters.AddWithValue("@Id", idProfessor);

            int totalAlunos = Convert.ToInt32(cmdAlunos.ExecuteScalar());

            string sqlTarefas = "SELECT COUNT(*) FROM tarefas WHERE id_professor = @Id";
            using var cmdTarefas = new MySqlCommand(sqlTarefas, conexao);
            cmdTarefas.Parameters.AddWithValue("@Id", idProfessor);

            int totalTarefas = Convert.ToInt32(cmdTarefas.ExecuteScalar());

            lblTotalAlunos.Text = $"Alunos (turmas ligadas): {totalAlunos}";
            lblTotalTarefas.Text = $"Tarefas criadas: {totalTarefas}";
        }

        private void btnTrocarFoto_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagens (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FileInfo fi = new FileInfo(ofd.FileName);
                if (fi.Length > 1024 * 1024)
                {
                    MessageBox.Show("Imagem muito pesada! Máximo 1MB.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var imgOriginal = Image.FromFile(ofd.FileName);
                Image imgRedimensionada = RedimensionarImagem(imgOriginal, 200, 200);

                pictureBoxFotoPerfil.Image = imgRedimensionada;

                SalvarFotoPerfil(imgRedimensionada);
            }
        }

        private Image RedimensionarImagem(Image imagem, int larguraMax, int alturaMax)
        {
            var ratioX = (double)larguraMax / imagem.Width;
            var ratioY = (double)alturaMax / imagem.Height;
            var ratio = Math.Min(ratioX, ratioY);

            var novaLargura = (int)(imagem.Width * ratio);
            var novaAltura = (int)(imagem.Height * ratio);

            var novaImagem = new Bitmap(novaLargura, novaAltura);
            using var graphics = Graphics.FromImage(novaImagem);
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(imagem, 0, 0, novaLargura, novaAltura);

            return novaImagem;
        }

        private void SalvarFotoPerfil(Image img)
        {
            using var ms = new MemoryStream();
            img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            byte[] fotoBytes = ms.ToArray();

            using var conexao = new MySqlConnection(conexaoString);
            conexao.Open();

            string sql = "UPDATE professores SET foto_perfil = @Foto WHERE id_professor = @Id";
            using var cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@Foto", fotoBytes);
            cmd.Parameters.AddWithValue("@Id", idProfessor);

            cmd.ExecuteNonQuery();
        }

        private void PerfilProfessor_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            TelaProfessor telaProfessor = new TelaProfessor(idProfessor, lblNome.Text);
            telaProfessor.Show();
            this.Close();
        }
    }
}
