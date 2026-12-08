using System;
using System.Data;
using System.Windows.Forms;
using GradeApp.DAL;
using GradeApp.Services;

namespace GradeApp.Forms
{
    /// <summary>Экран оценок: просмотр всех оценок, выставление оценки, средний балл.</summary>
    public class GradesForm : Form
    {
        private readonly IGradeRepository _db;
        private readonly GradeService _service;
        private readonly DataGridView _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        /// <summary>Инициализирует окно журнала оценок.</summary>
        public GradesForm() : this(new Database()) { }

        /// <summary>Инициализирует окно оценок с переданным репозиторием данных.</summary>
        public GradesForm(IGradeRepository db)
        {
            _db = db;
            _service = new GradeService(db);

            Text = "Журнал оценок";
            Size = new System.Drawing.Size(780, 520);
            StartPosition = FormStartPosition.CenterScreen;

            FlowLayoutPanel top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(6) };
            Button btnSet = new Button { Text = "Выставить оценку", Width = 150 };
            btnSet.Click += (s, e) => SetGrade();
            Button btnAvg = new Button { Text = "Средний балл", Width = 130 };
            btnAvg.Click += (s, e) =>
            {
                try { MessageBox.Show(_service.BuildAverageReport(), "Средний балл"); }
                catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            top.Controls.Add(btnSet);
            top.Controls.Add(btnAvg);
            Controls.Add(_grid);
            Controls.Add(top);

            Load += (s, e) => RefreshGrades();
        }

        /// <summary>Обновляет таблицу оценок из репозитория.</summary>
        public void RefreshGrades()
        {
            try
            {
                _grid.DataSource = _db.GetGradesFull();
                if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Visible = false;
                if (_grid.Columns["Student"] != null) _grid.Columns["Student"].HeaderText = "Студент";
                if (_grid.Columns["GroupName"] != null) _grid.Columns["GroupName"].HeaderText = "Группа";
                if (_grid.Columns["Subject"] != null) _grid.Columns["Subject"].HeaderText = "Предмет";
                if (_grid.Columns["GradeValue"] != null) _grid.Columns["GradeValue"].HeaderText = "Оценка";
                if (_grid.Columns["GradeDate"] != null) _grid.Columns["GradeDate"].HeaderText = "Дата";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки оценок:\n" + ex.Message, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetGrade()
        {
            try
            {
                DataTable students = _db.GetStudents();
                DataTable subjects = _db.GetSubjects();
                ComboBox cbSt = new ComboBox
                {
                    Left = 120, Top = 15, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList,
                    DataSource = students, DisplayMember = "LastName", ValueMember = "Id"
                };
                ComboBox cbSub = new ComboBox
                {
                    Left = 120, Top = 45, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList,
                    DataSource = subjects, DisplayMember = "Name", ValueMember = "Id"
                };
                NumericUpDown num = new NumericUpDown { Left = 120, Top = 75, Width = 80, Minimum = 2, Maximum = 5, Value = 5 };
                Form dlg = new Form
                {
                    Text = "Выставление оценки",
                    Size = new System.Drawing.Size(360, 190),
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent
                };
                dlg.Controls.Add(new Label { Text = "Студент:", Left = 20, Top = 18, AutoSize = true });
                dlg.Controls.Add(cbSt);
                dlg.Controls.Add(new Label { Text = "Предмет:", Left = 20, Top = 48, AutoSize = true });
                dlg.Controls.Add(cbSub);
                dlg.Controls.Add(new Label { Text = "Оценка:", Left = 20, Top = 78, AutoSize = true });
                dlg.Controls.Add(num);
                Button ok = new Button { Text = "Сохранить", Left = 120, Top = 112, Width = 200 };
                ok.Click += (s, e) =>
                {
                    try
                    {
                        _service.AssignGrade(Convert.ToInt32(cbSt.SelectedValue), Convert.ToInt32(cbSub.SelectedValue), (int)num.Value);
                        dlg.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                };
                dlg.Controls.Add(ok);
                dlg.AcceptButton = ok;
                if (dlg.ShowDialog() == DialogResult.OK)
                    RefreshGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
