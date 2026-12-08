using System;
using System.Data;
using System.Windows.Forms;
using GradeApp.DAL;
using GradeApp.Services;

namespace GradeApp.Forms
{
    /// <summary>Экран списка студентов: CRUD-операции через модуль доступа к данным и бизнес-логики.</summary>
    public class StudentsForm : Form
    {
        private readonly IGradeRepository _db;
        private readonly GradeService _service;
        private readonly DataGridView _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        private readonly ComboBox _cbGroup = new ComboBox { Left = 90, Top = 8, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };

        /// <summary>Инициализирует экран студентов для указанной роли пользователя.</summary>
        public StudentsForm(string role) : this(role, new Database()) { }

        /// <summary>Инициализирует экран студентов с переданным репозиторием данных.</summary>
        public StudentsForm(string role, IGradeRepository db)
        {
            _db = db;
            _service = new GradeService(db);
            bool isAdmin = string.Equals(role, "Администратор", StringComparison.OrdinalIgnoreCase);

            Text = "Учёт успеваемости — студенты (" + role + ")";
            Size = new System.Drawing.Size(780, 520);
            StartPosition = FormStartPosition.CenterScreen;

            FlowLayoutPanel top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(6) };
            top.Controls.Add(new Label { Text = "Группа:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            top.Controls.Add(_cbGroup);

            Button btnAll = new Button { Text = "Все", Width = 60 };
            btnAll.Click += (s, e) => { _cbGroup.SelectedIndex = -1; LoadStudents(null); };
            Button btnAdd = new Button { Text = "Добавить", Width = 95, Enabled = isAdmin };
            btnAdd.Click += (s, e) => EditStudent(null);
            Button btnEdit = new Button { Text = "Изменить", Width = 95, Enabled = isAdmin };
            btnEdit.Click += (s, e) => EditStudent(GetSelectedId());
            Button btnDelete = new Button { Text = "Удалить", Width = 90, Enabled = isAdmin };
            btnDelete.Click += (s, e) => DeleteSelected();
            Button btnGrades = new Button { Text = "Оценки", Width = 95 };
            btnGrades.Click += (s, e) => new GradesForm(_db).ShowDialog();
            top.Controls.AddRange(new Control[] { btnAll, btnAdd, btnEdit, btnDelete, btnGrades });

            Controls.Add(_grid);
            Controls.Add(top);

            Load += (s, e) => InitializeData();
        }

        /// <summary>Загружает справочник групп и список студентов.</summary>
        public void InitializeData()
        {
            try
            {
                _cbGroup.DataSource = _db.GetGroups();
                _cbGroup.DisplayMember = "Name";
                _cbGroup.ValueMember = "Id";
                _cbGroup.SelectedIndex = -1;
                _cbGroup.SelectedIndexChanged += (o, a) =>
                    LoadStudents(_cbGroup.SelectedIndex >= 0 ? (int?)Convert.ToInt32(_cbGroup.SelectedValue) : null);
                LoadStudents(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных из БД:\n" + ex.Message,
                    "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents(int? groupId)
        {
            try
            {
                _grid.DataSource = _db.GetStudents(groupId);
                if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Visible = false;
                if (_grid.Columns["GroupId"] != null) _grid.Columns["GroupId"].Visible = false;
                if (_grid.Columns["LastName"] != null) _grid.Columns["LastName"].HeaderText = "Фамилия";
                if (_grid.Columns["FirstName"] != null) _grid.Columns["FirstName"].HeaderText = "Имя";
                if (_grid.Columns["BirthDate"] != null) _grid.Columns["BirthDate"].HeaderText = "Дата рождения";
                if (_grid.Columns["GroupName"] != null) _grid.Columns["GroupName"].HeaderText = "Группа";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка чтения списка студентов:\n" + ex.Message,
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedId()
        {
            if (_grid.CurrentRow == null) return null;
            return Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
        }

        private void EditStudent(int? id)
        {
            try
            {
                DataRow row = null;
                if (id.HasValue)
                {
                    foreach (DataRow r in _db.GetStudents().Rows)
                    {
                        if (Convert.ToInt32(r["Id"]) == id.Value) { row = r; break; }
                    }
                }
                if (id.HasValue && row == null) return;

                DataTable groups = _db.GetGroups();
                ComboBox cb = new ComboBox
                {
                    Left = 120, Top = 70, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList,
                    DataSource = groups, DisplayMember = "Name", ValueMember = "Id"
                };
                TextBox ln = new TextBox { Left = 120, Top = 15, Width = 160 };
                TextBox fn = new TextBox { Left = 120, Top = 42, Width = 160 };
                DateTimePicker bd = new DateTimePicker { Left = 120, Top = 100, Width = 160, Value = new DateTime(2005, 1, 1) };
                if (row != null)
                {
                    ln.Text = row["LastName"].ToString();
                    fn.Text = row["FirstName"].ToString();
                    bd.Value = Convert.ToDateTime(row["BirthDate"]);
                    cb.SelectedValue = Convert.ToInt32(row["GroupId"]);
                }
                Form dlg = new Form
                {
                    Text = id.HasValue ? "Изменение студента" : "Новый студент",
                    Size = new System.Drawing.Size(330, 210),
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent
                };
                dlg.Controls.Add(new Label { Text = "Фамилия:", Left = 20, Top = 18, AutoSize = true });
                dlg.Controls.Add(ln);
                dlg.Controls.Add(new Label { Text = "Имя:", Left = 20, Top = 45, AutoSize = true });
                dlg.Controls.Add(fn);
                dlg.Controls.Add(new Label { Text = "Группа:", Left = 20, Top = 73, AutoSize = true });
                dlg.Controls.Add(cb);
                dlg.Controls.Add(new Label { Text = "Дата рожд.:", Left = 20, Top = 103, AutoSize = true });
                dlg.Controls.Add(bd);
                Button ok = new Button { Text = "Сохранить", Left = 120, Top = 135, Width = 160 };
                ok.Click += (s, e) =>
                {
                    try
                    {
                        int gid = Convert.ToInt32(cb.SelectedValue);
                        if (id.HasValue) _service.EditStudent(id.Value, gid, ln.Text, fn.Text, bd.Value);
                        else _service.CreateStudent(gid, ln.Text, fn.Text, bd.Value);
                        dlg.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                };
                dlg.Controls.Add(ok);
                dlg.AcceptButton = ok;
                if (dlg.ShowDialog() == DialogResult.OK)
                    LoadStudents(_cbGroup.SelectedIndex >= 0 ? (int?)Convert.ToInt32(_cbGroup.SelectedValue) : null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSelected()
        {
            int? id = GetSelectedId();
            if (!id.HasValue) return;
            if (MessageBox.Show("Удалить студента и его оценки?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _db.DeleteStudent(id.Value);
                LoadStudents(_cbGroup.SelectedIndex >= 0 ? (int?)Convert.ToInt32(_cbGroup.SelectedValue) : null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
