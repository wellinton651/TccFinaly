using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class TelaCurricularAluno : Form
    {
        private Aluno aluno;
        private readonly int _turmaId;
        private readonly int _idAluno;
        private readonly Dictionary<DayOfWeek, string> diasMap = new Dictionary<DayOfWeek, string>
        {
            { DayOfWeek.Monday, "Segunda-feira" },
            { DayOfWeek.Tuesday, "Terça-feira" },
            { DayOfWeek.Wednesday, "Quarta-feira" },
            { DayOfWeek.Thursday, "Quinta-feira" },
            { DayOfWeek.Friday, "Sexta-feira" }
        };

        public TelaCurricularAluno(Aluno aluno, int turmaId)
        {
            InitializeComponent();

            this.aluno = aluno ?? throw new ArgumentNullException(nameof(aluno));
            _turmaId = turmaId;
            _idAluno = aluno.Id;

            // Configuração inicial
            ConfigurarComponentes();
            CarregarTurnos();
            CarregarDados();
        }

        private void ConfigurarComponentes()
        {
            // Configuração dos DataGridViews
            ConfigurarGradeProgramacao();
            ConfigurarGradeHorarios();

            // Configuração do calendário
            monthCalendar.MaxSelectionCount = 1;
            monthCalendar.DateSelected += (s, e) => CarregarAulasDoDia();
        }

        private void CarregarTurnos()
        {
            cmbPeriodo.Items.Clear();
            cmbPeriodo.Items.AddRange(new string[] { "Manhã", "Tarde", "Noite" });
            cmbPeriodo.SelectedIndex = 0;
            cmbPeriodo.SelectedIndexChanged += (s, e) => CarregarAulasDoDia();
        }

        private void ConfigurarGradeProgramacao()
        {
            dgvProgramacao.AutoGenerateColumns = false;
            dgvProgramacao.Columns.Clear();

            dgvProgramacao.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NomeTurma",
                HeaderText = "Turma",
                Width = 120
            });

            dgvProgramacao.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "disciplina",
                HeaderText = "Disciplina",
                Width = 180
            });

            dgvProgramacao.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "carga_horaria",
                HeaderText = "Carga Horária",
                Width = 100
            });
        }

        private void ConfigurarGradeHorarios()
        {
            dgvHorarios.AutoGenerateColumns = false;
            dgvHorarios.Columns.Clear();

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Horario",
                DataPropertyName = "Horario",
                HeaderText = "Horário",
                Width = 100
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Disciplina",
                DataPropertyName = "Disciplina",
                HeaderText = "Disciplina",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Professor",
                DataPropertyName = "Professor",
                HeaderText = "Professor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void CarregarDados()
        {
            if (_turmaId <= 0)
            {
                MessageBox.Show("Aluno sem turma atribuída.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
    @"SELECT d.nome AS disciplina, pc.carga_horaria, t.nome_turma AS NomeTurma
      FROM programacao_curricular pc
      JOIN turmas t ON pc.id_turma = t.id_turma
      JOIN disciplinas d ON pc.id_disciplina = d.id_disciplina
      WHERE pc.id_turma = @turmaId
      ORDER BY t.nome_turma", conn);
                    cmd.Parameters.AddWithValue("@turmaId", _turmaId);

                    var adapter = new MySqlDataAdapter(cmd);
                    var tabela = new DataTable();
                    adapter.Fill(tabela);

                    dgvProgramacao.DataSource = tabela;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados:\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarAulasDoDia()
        {
            if (cmbPeriodo.SelectedItem == null || monthCalendar.SelectionStart == null)
                return;

            var data = monthCalendar.SelectionStart;
            if (!diasMap.TryGetValue(data.DayOfWeek, out string diaSemana))
                return;

            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    // Buscar ID do dia e período
                    var cmdDia = new MySqlCommand(
                        "SELECT id_dia FROM dias_semana WHERE nome_dia = @dia", conn);
                    cmdDia.Parameters.AddWithValue("@dia", diaSemana);
                    int idDia = Convert.ToInt32(cmdDia.ExecuteScalar());

                    var cmdPeriodo = new MySqlCommand(
                        "SELECT id_periodo FROM periodos WHERE nome_periodo = @periodo", conn);
                    cmdPeriodo.Parameters.AddWithValue("@periodo", cmbPeriodo.SelectedItem);
                    int idPeriodo = Convert.ToInt32(cmdPeriodo.ExecuteScalar());

                    // Buscar horários
                    var cmdAulas = new MySqlCommand(
    @"SELECT TIME_FORMAT(gh.horario, '%H:%i') AS Horario,
             IFNULL(d.nome, 'Intervalo') AS Disciplina,
             IFNULL(prof.nome, '') AS Professor
      FROM grade_horarios gh
      LEFT JOIN programacao_curricular pc ON gh.id_programacao = pc.id_programacao
      LEFT JOIN disciplinas d ON d.id_disciplina = pc.id_disciplina
      LEFT JOIN professor_alocacao pa ON pa.id_programacao = pc.id_programacao AND pa.id_turma = gh.id_turma
      LEFT JOIN professores prof ON prof.id_professor = pa.id_professor
      WHERE gh.id_turma = @turmaId
      AND gh.id_dia = @idDia
      AND gh.id_periodo = @idPeriodo
      ORDER BY gh.horario", conn);

                    cmdAulas.Parameters.AddWithValue("@turmaId", _turmaId);
                    cmdAulas.Parameters.AddWithValue("@idDia", idDia);
                    cmdAulas.Parameters.AddWithValue("@idPeriodo", idPeriodo);

                    var adapter = new MySqlDataAdapter(cmdAulas);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    dgvHorarios.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar horários:\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
