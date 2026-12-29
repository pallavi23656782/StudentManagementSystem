using System.Net.Mail;

namespace StudentManagementSystem;

public sealed class MainForm : Form
{
    private readonly TextBox searchBox = new();
    private readonly TextBox firstName = new();
    private readonly TextBox lastName = new();
    private readonly TextBox email = new();
    private readonly TextBox phone = new();
    private readonly DateTimePicker dob = new();
    private readonly DateTimePicker enrollment = new();
    private readonly ComboBox department = new();
    private readonly DataGridView grid = new();
    private readonly Label status = new();
    private readonly StudentRepository repository;
    private int selectedId;

    public MainForm()
    {
        Text = "Student Management System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 640);
        Size = new Size(1120, 740);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(246, 248, 251);
        var connection = Environment.GetEnvironmentVariable("STUDENT_DB_CONNECTION")
            ?? "Server=localhost;Port=3306;Database=StudentManagement;User ID=root;Password=Pallavi@123;";
        repository = new StudentRepository(connection);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 4 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 242));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);
        root.Controls.Add(Header(), 0, 0);
        root.Controls.Add(SearchBar(), 0, 1);
        root.Controls.Add(Editor(), 0, 2);
        root.Controls.Add(GridPanel(), 0, 3);
        Shown += async (_, _) => await LoadInitialAsync();
    }

    private Control Header()
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        panel.Controls.Add(new Label { Text = "Student Management", Font = new Font("Segoe UI Semibold", 20F), ForeColor = Color.FromArgb(27, 43, 66), AutoSize = true, Location = new Point(0, 4) });
        panel.Controls.Add(new Label { Text = "Create and maintain student records", ForeColor = Color.FromArgb(101, 116, 139), AutoSize = true, Location = new Point(2, 39) });
        return panel;
    }

    private Control SearchBar()
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 5, 0, 0) };
        searchBox.Width = 340; searchBox.Height = 32; searchBox.PlaceholderText = "Search name, email, or department";
        var search = Button("Search", Color.FromArgb(37, 99, 235));
        search.Click += async (_, _) => await LoadStudentsAsync();
        var clear = Button("Clear search", Color.FromArgb(226, 232, 240), Color.FromArgb(40, 54, 72));
        clear.Click += async (_, _) => { searchBox.Clear(); await LoadStudentsAsync(); };
        bar.Controls.Add(searchBox); bar.Controls.Add(search); bar.Controls.Add(clear);
        return bar;
    }

    private Control Editor()
    {
        var card = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4, BackColor = Color.White, Padding = new Padding(14) };
        for (var i = 0; i < 4; i++) card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (var i = 0; i < 4; i++) card.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        AddField(card, "First name", firstName, 0, 0); AddField(card, "Last name", lastName, 1, 0);
        AddField(card, "Email", email, 2, 0); AddField(card, "Phone", phone, 3, 0);
        dob.Format = DateTimePickerFormat.Short; dob.MaxDate = DateTime.Today;
        enrollment.Format = DateTimePickerFormat.Short; enrollment.MaxDate = DateTime.Today;
        department.DropDownStyle = ComboBoxStyle.DropDownList; department.Dock = DockStyle.Fill;
        AddField(card, "Date of birth", dob, 0, 1); AddField(card, "Department", department, 1, 1);
        AddField(card, "Enrollment date", enrollment, 2, 1);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(2, 20, 0, 0) };
        var save = Button("Save student", Color.FromArgb(22, 163, 74)); save.Click += async (_, _) => await SaveStudentAsync();
        var reset = Button("New / Reset", Color.FromArgb(226, 232, 240), Color.FromArgb(40, 54, 72)); reset.Click += (_, _) => ResetForm();
        var delete = Button("Delete", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)); delete.Click += async (_, _) => await DeleteStudentAsync();
        actions.Controls.Add(save); actions.Controls.Add(reset); actions.Controls.Add(delete);
        card.Controls.Add(actions, 3, 1);
        status.Text = "Select a row to edit, or enter details for a new student."; status.ForeColor = Color.FromArgb(101, 116, 139); status.AutoSize = true;
        card.Controls.Add(status, 0, 2); card.SetColumnSpan(status, 4);
        return card;
    }

    private Control GridPanel()
    {
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false; grid.AutoGenerateColumns = false;
        grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None; grid.RowHeadersVisible = false;
        grid.ColumnHeadersHeight = 38; grid.RowTemplate.Height = 34; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AddColumn("ID", "StudentId", 45); AddColumn("First name", "FirstName", 90); AddColumn("Last name", "LastName", 90);
        AddColumn("Email", "Email", 150); AddColumn("Phone", "Phone", 90); AddColumn("Date of birth", "DateOfBirth", 90, "d");
        AddColumn("Department", "DepartmentName", 100); AddColumn("Enrolled", "EnrollmentDate", 90, "d");
        grid.SelectionChanged += (_, _) => SelectCurrentRow();
        return grid;
    }

    private void AddColumn(string title, string property, float weight, string? format = null)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, DataPropertyName = property, FillWeight = weight, DefaultCellStyle = { Format = format ?? "" } });
    }

    private static void AddField(TableLayoutPanel parent, string label, Control input, int column, int row)
    {
        var wrap = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(3) };
        wrap.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); wrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        wrap.Controls.Add(new Label { Text = label, ForeColor = Color.FromArgb(71, 85, 105), AutoSize = true }, 0, 0);
        input.Dock = DockStyle.Fill; wrap.Controls.Add(input, 0, 1); parent.Controls.Add(wrap, column, row);
    }

    private static Button Button(string text, Color back, Color? fore = null) => new() { Text = text, AutoSize = true, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = back, ForeColor = fore ?? Color.White, Padding = new Padding(10, 2, 10, 2), Margin = new Padding(5, 0, 5, 0), Cursor = Cursors.Hand };

    private async Task LoadInitialAsync()
    {
        try
        {
            department.DataSource = await repository.GetDepartmentsAsync();
            department.DisplayMember = nameof(Department.DepartmentName);
            department.ValueMember = nameof(Department.DepartmentId);
            enrollment.Value = DateTime.Today;
            await LoadStudentsAsync();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task LoadStudentsAsync()
    {
        try { grid.DataSource = await repository.SearchAsync(searchBox.Text); }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task SaveStudentAsync()
    {
        if (string.IsNullOrWhiteSpace(firstName.Text) || string.IsNullOrWhiteSpace(lastName.Text)) { MessageBox.Show(this, "First and last name are required.", "Check details", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        try { _ = new MailAddress(email.Text.Trim()); }
        catch { MessageBox.Show(this, "Enter a valid email address.", "Check details", MessageBoxButtons.OK, MessageBoxIcon.Information); email.Focus(); return; }
        if (department.SelectedValue is not int departmentId) { MessageBox.Show(this, "Choose a department.", "Check details", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        try
        {
            await repository.SaveAsync(new Student { StudentId = selectedId, FirstName = firstName.Text, LastName = lastName.Text, Email = email.Text, Phone = phone.Text, DateOfBirth = dob.Value, DepartmentId = departmentId, EnrollmentDate = enrollment.Value });
            await LoadStudentsAsync(); ResetForm(); status.Text = "Student record saved.";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task DeleteStudentAsync()
    {
        if (selectedId == 0) { MessageBox.Show(this, "Select a student from the list first.", "No student selected", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show(this, "Delete this student record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { await repository.DeleteAsync(selectedId); await LoadStudentsAsync(); ResetForm(); status.Text = "Student record deleted."; }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SelectCurrentRow()
    {
        if (grid.CurrentRow?.DataBoundItem is not Student student) return;
        selectedId = student.StudentId; firstName.Text = student.FirstName; lastName.Text = student.LastName;
        email.Text = student.Email; phone.Text = student.Phone; dob.Value = student.DateOfBirth < dob.MinDate ? dob.MinDate : student.DateOfBirth;
        enrollment.Value = student.EnrollmentDate < enrollment.MinDate ? enrollment.MinDate : student.EnrollmentDate;
        department.SelectedValue = student.DepartmentId;
    }

    private void ResetForm()
    {
        selectedId = 0; firstName.Clear(); lastName.Clear(); email.Clear(); phone.Clear(); dob.Value = new DateTime(2000, 1, 1); enrollment.Value = DateTime.Today;
        if (department.Items.Count > 0) department.SelectedIndex = 0;
        grid.ClearSelection(); firstName.Focus();
    }

    private void ShowError(Exception ex) => MessageBox.Show(this, $"Could not complete the database operation.\n\n{ex.Message}\n\nCheck SQL Server and STUDENT_DB_CONNECTION.", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
