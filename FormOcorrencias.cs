using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class FormOcorrencias : Form
    {
        private int _idProfessor;

        public FormOcorrencias(int idProfessor)
        {
            InitializeComponent();
            _idProfessor = idProfessor;

            // Configurações do DataGridView
            ConfigurarDataGridView();

            // Carregar dados iniciais
            CarregarAlunos();
            CarregarTiposOcorrencia();
            CarregarOcorrencias();
        }

        private void ConfigurarDataGridView()
        {
            // Configuração básica
            dgvOcorrencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvOcorrencias.ReadOnly = true;
            dgvOcorrencias.MultiSelect = false;
            dgvOcorrencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOcorrencias.RowHeadersVisible = false;

            // Estilo das células
            dgvOcorrencias.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvOcorrencias.DefaultCellStyle.BackColor = Color.White;
            dgvOcorrencias.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvOcorrencias.DefaultCellStyle.SelectionBackColor = Color.FromArgb(38, 174, 224);
            dgvOcorrencias.DefaultCellStyle.SelectionForeColor = Color.White;

            // Estilo das linhas alternadas
            dgvOcorrencias.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dgvOcorrencias.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);

            // Estilo do cabeçalho
            dgvOcorrencias.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvOcorrencias.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(38, 174, 224);
            dgvOcorrencias.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOcorrencias.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvOcorrencias.EnableHeadersVisualStyles = false;

            // Borda do cabeçalho
            dgvOcorrencias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvOcorrencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOcorrencias.ColumnHeadersHeight = 35;

            // Linhas de grade
            dgvOcorrencias.GridColor = Color.FromArgb(224, 224, 224);
            dgvOcorrencias.BorderStyle = BorderStyle.None;

            // Altura das linhas
            dgvOcorrencias.RowTemplate.Height = 28;

            // Habilitar rolagem suave
            dgvOcorrencias.ScrollBars = ScrollBars.Both;

            // Melhorar performance para muitos dados

        }

        private void CarregarAlunos()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_aluno, nome FROM alunos ORDER BY nome", conn);
                    var reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbAluno.DataSource = dt;
                    cmbAluno.DisplayMember = "nome";
                    cmbAluno.ValueMember = "id_aluno";
                    cmbAluno.SelectedIndex = -1; // Nenhum selecionado inicialmente
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar alunos: " + ex.Message);
            }
        }

        private void CarregarTiposOcorrencia()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_tipo, descricao FROM tipos_ocorrencia ORDER BY descricao", conn);
                    var reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbTipo.DataSource = dt;
                    cmbTipo.DisplayMember = "descricao";
                    cmbTipo.ValueMember = "id_tipo";
                    cmbTipo.SelectedIndex = -1; // Nenhum selecionado inicialmente
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar tipos de ocorrência: " + ex.Message);
            }
        }

        private void CarregarOcorrencias()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                        SELECT a.nome AS Aluno,
                               t.descricao AS Tipo,
                               o.data_ocorrencias AS DataOcorrencia,
                               o.descricao AS Descricao
                        FROM ocorrencias o
                        INNER JOIN alunos a ON o.id_aluno = a.id_aluno
                        INNER JOIN tipos_ocorrencia t ON o.id_tipo = t.id_tipo
                        WHERE o.id_professor = @idProfessor
                          AND (@idAluno IS NULL OR o.id_aluno = @idAluno)
                          AND (@idTipo IS NULL OR o.id_tipo = @idTipo)
                        ORDER BY o.data_ocorrencias DESC";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idProfessor", _idProfessor);
                        cmd.Parameters.AddWithValue("@idAluno", cmbAluno.SelectedValue ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@idTipo", cmbTipo.SelectedValue ?? (object)DBNull.Value);

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvOcorrencias.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar ocorrências: " + ex.Message);
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
           
        }

        private void btnVoltarTelaProf_Click(object sender, EventArgs e)
        {
            var usuario = new UsuarioLogado { };
            var tela = new TelaProfessor(usuario);
            tela.Show();
            this.Close();
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            if (cmbAluno.SelectedValue == null || cmbTipo.SelectedValue == null || string.IsNullOrWhiteSpace(txtDescrição.Text))
            {
                MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    var cmd = new MySqlCommand(
                        "INSERT INTO ocorrencias (id_aluno, data_ocorrencias, descricao, id_tipo, id_professor) " +
                        "VALUES (@id_aluno, @data_ocorrencias, @descricao, @id_tipo, @id_professor)",
                        conn
                    );

                    cmd.Parameters.AddWithValue("@id_aluno", cmbAluno.SelectedValue);
                    cmd.Parameters.AddWithValue("@data_ocorrencias", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@descricao", txtDescrição.Text.Trim());
                    cmd.Parameters.AddWithValue("@id_tipo", cmbTipo.SelectedValue);
                    cmd.Parameters.AddWithValue("@id_professor", _idProfessor);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ocorrência cadastrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDescrição.Clear();
                CarregarOcorrencias(); // Atualiza lista
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar ocorrência: " + ex.Message);
            }
        }

        private void dgvOcorrencias_CellContentClick(object sender, EventArgs e)
        { }

        private void FormOcorrencias_Load(object sender, EventArgs e)
        { }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarOcorrencias();

        }
    }
}
