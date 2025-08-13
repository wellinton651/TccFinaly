using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class TelaCurricularProfessor : Form
    {
        private UsuarioLogado idProfessor;

        public TelaCurricularProfessor(int idProfessor)
        {
            InitializeComponent();
            CarregarTurmas();
            CarregarDisciplinas();
            CarregarPeriodos();
            CarregarDiasSemana();

        }

        private Aluno ObterAlunoDoBanco(int idAluno)
        {
            Aluno aluno = null;
            using (var conn = ConexaoBD.ObterConexao())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM alunos WHERE id_aluno = @id", conn);
                cmd.Parameters.AddWithValue("@id", idAluno);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    aluno = new Aluno
                    {
                        Id = reader.GetInt32("id_aluno"),
                        Nome = reader.GetString("nome"),
                        TurmaId = reader.GetInt32("id_turma")
                        // outros campos se necessário
                    };
                }
            }
            return aluno;
        }


        private void CarregarTurmas()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_turma, nome_turma FROM turmas ORDER BY nome_turma", conn);
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    cmbTurma.DataSource = dt;
                    cmbTurma.DisplayMember = "nome_turma";
                    cmbTurma.ValueMember = "id_turma";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar turmas: " + ex.Message);
            }
        }

        private void CarregarDisciplinas()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_disciplina, nome FROM disciplinas ORDER BY nome", conn);
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    cmbDisciplina.DataSource = dt;
                    cmbDisciplina.DisplayMember = "nome";
                    cmbDisciplina.ValueMember = "id_disciplina";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar disciplinas: " + ex.Message);
            }
        }

        private void CarregarPeriodos()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_periodo, nome_periodo FROM periodos ORDER BY id_periodo", conn);
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    cmbPeriodo.DataSource = dt;
                    cmbPeriodo.DisplayMember = "nome_periodo";
                    cmbPeriodo.ValueMember = "id_periodo";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar períodos: " + ex.Message);
            }
        }

        private void CarregarDiasSemana()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_dia, nome_dia FROM dias_semana", conn);
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    cmbDiaSemana.DataSource = dt;
                    cmbDiaSemana.DisplayMember = "nome_dia";
                    cmbDiaSemana.ValueMember = "id_dia";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dias da semana: " + ex.Message);
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click_1(object sender, EventArgs e)
        {
            if (cmbTurma.SelectedValue == null ||
              cmbDisciplina.SelectedValue == null ||
              string.IsNullOrWhiteSpace(txtCargaHoraria.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios!");
                return;
            }

            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    // Inserir na tabela programacao_curricular
                    var cmd = new MySqlCommand(
                        @"INSERT INTO programacao_curricular (id_turma, id_disciplina, carga_horaria) 
                          VALUES (@id_turma, @id_disciplina, @carga_horaria)", conn);

                    cmd.Parameters.AddWithValue("@id_turma", cmbTurma.SelectedValue);
                    cmd.Parameters.AddWithValue("@id_disciplina", cmbDisciplina.SelectedValue);
                    cmd.Parameters.AddWithValue("@carga_horaria", txtCargaHoraria.Text.Trim());
                    cmd.ExecuteNonQuery();

                    long idProgramacao = cmd.LastInsertedId;

                    // Inserir no grade_horarios (opcional)
                    if (!string.IsNullOrWhiteSpace(txtHorario.Text))
                    {
                        var cmdHorario = new MySqlCommand(
                            @"INSERT INTO grade_horarios (id_turma, id_dia, id_periodo, horario, id_programacao) 
                              VALUES (@id_turma, @id_dia, @id_periodo, @horario, @id_programacao)", conn);

                        cmdHorario.Parameters.AddWithValue("@id_turma", cmbTurma.SelectedValue);
                        cmdHorario.Parameters.AddWithValue("@id_dia", cmbDiaSemana.SelectedValue);
                        cmdHorario.Parameters.AddWithValue("@id_periodo", cmbPeriodo.SelectedValue);
                        cmdHorario.Parameters.AddWithValue("@horario", TimeSpan.Parse(txtHorario.Text));
                        cmdHorario.Parameters.AddWithValue("@id_programacao", idProgramacao);

                        cmdHorario.ExecuteNonQuery();
                    }

                    MessageBox.Show("Programação curricular cadastrada com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar programação curricular: " + ex.Message);
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Aluno aluno = ObterAlunoDoBanco(1); // por exemplo, ID do aluno = 1
            int turmaId = aluno.Id;         // pegar a turma do aluno

            TelaCurricularAluno tela = new TelaCurricularAluno(aluno, turmaId);
            tela.Show();

        }

        private void label4_Click(object sender, EventArgs e)
        {
            TelaProfessor tela = new TelaProfessor(idProfessor);
            tela.Show();
            this.Close();
        }
    }
}
