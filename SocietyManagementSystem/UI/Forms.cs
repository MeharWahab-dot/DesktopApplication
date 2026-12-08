using System;
using System.Drawing;
using System.Windows.Forms;

namespace SocietyManagementSystem
{
    static class AppData
    {
        public static UserService Users = new UserService();
        public static SocietyService Society = new SocietyService();
    }

    static class Ui
    {
        public static Color Back = Color.AliceBlue;
        public static Color Blue = Color.SteelBlue;
        public static Color Dark = Color.MidnightBlue;
        public static Label Label(string text, int x, int y, int width = 180)
        { return new Label { Text = text, Location = new Point(x, y), Size = new Size(width, 28), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Dark, TextAlign = ContentAlignment.MiddleLeft }; }
        public static TextBox TextBox(int x, int y, int width = 260, bool password = false)
        { return new TextBox { Location = new Point(x, y), Size = new Size(width, 30), Font = new Font("Segoe UI", 11), UseSystemPasswordChar = password }; }
        public static Button Button(string text, int x, int y, int width = 180)
        { return new Button { Text = text, Location = new Point(x, y), Size = new Size(width, 42), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand }; }
        public static void Style(Form f, string title, int width = 1000, int height = 650)
        { f.Text = title; f.StartPosition = FormStartPosition.CenterScreen; f.Size = new Size(width, height); f.MinimumSize = new Size(width, height); f.BackColor = Back; f.Font = new Font("Segoe UI", 10); }
        public static Label Heading(string text, int x = 30, int y = 20)
        { return new Label { Text = text, Location = new Point(x, y), Size = new Size(900, 48), Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Dark }; }
        public static DataGridView Grid(int x, int y, int width, int height)
        { return new DataGridView { Location = new Point(x, y), Size = new Size(width, height), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, BackgroundColor = Color.White, RowHeadersVisible = false }; }
    }

    public class Form1 : Form
    {
        TextBox txtUsername, txtPassword;
        public Form1()
        {
            Ui.Style(this, "Society Management System", 900, 600);
            Controls.Add(Ui.Heading("SOCIETY MANAGEMENT SYSTEM", 190, 55));
            Label sub = Ui.Label("LOGIN", 365, 135, 170); sub.Font = new Font("Segoe UI", 17, FontStyle.Bold); sub.ForeColor = Color.White; sub.BackColor = Ui.Blue; sub.TextAlign = ContentAlignment.MiddleCenter; sub.Height = 42; Controls.Add(sub);
            Controls.Add(Ui.Label("Username", 260, 220, 120)); txtUsername = Ui.TextBox(390, 220, 260); Controls.Add(txtUsername);
            Controls.Add(Ui.Label("Password", 260, 280, 120)); txtPassword = Ui.TextBox(390, 280, 260, true); Controls.Add(txtPassword);
            Button login = Ui.Button("LOGIN", 300, 360, 180); login.Click += LoginClick; Controls.Add(login);
            Button signup = Ui.Button("SIGN UP", 510, 360, 180); signup.Click += delegate { using (SignupForm f = new SignupForm()) f.ShowDialog(this); }; Controls.Add(signup);
            Label note = Ui.Label("Create an account first if you are a new user.", 260, 430, 450); note.Font = new Font("Segoe UI", 9); Controls.Add(note);
        }
        void LoginClick(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "") { MessageBox.Show("Enter username and password."); return; }
            if (!AppData.Users.Login(txtUsername.Text.Trim(), txtPassword.Text)) { MessageBox.Show("Invalid username or password."); return; }
            Hide();
            using (RoleForm role = new RoleForm()) role.ShowDialog(this);
            txtPassword.Clear(); Show();
        }
    }

    public class SignupForm : Form
    {
        TextBox txtUsername, txtPassword;
        public SignupForm()
        {
            Ui.Style(this, "Create Account", 650, 480);
            Controls.Add(Ui.Heading("CREATE ACCOUNT", 125, 35));
            Controls.Add(Ui.Label("Username", 80, 140, 160)); txtUsername = Ui.TextBox(250, 140, 280); Controls.Add(txtUsername);
            Controls.Add(Ui.Label("Password", 80, 205, 160)); txtPassword = Ui.TextBox(250, 205, 280, true); Controls.Add(txtPassword);
            Button create = Ui.Button("SIGN UP", 140, 295, 160); create.Click += CreateClick; Controls.Add(create);
            Button back = Ui.Button("BACK", 340, 295, 160); back.Click += delegate { Close(); }; Controls.Add(back);
        }
        void CreateClick(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "") { MessageBox.Show("Enter username and password."); return; }
            if (!AppData.Users.SignUp(txtUsername.Text.Trim(), txtPassword.Text)) { MessageBox.Show("This username already exists."); return; }
            MessageBox.Show("Account created successfully. You can now login."); Close();
        }
    }

    public class RoleForm : Form
    {
        public RoleForm()
        {
            Ui.Style(this, "Select Dashboard", 650, 420);
            Controls.Add(Ui.Heading("SELECT YOUR DASHBOARD", 70, 55));
            Button admin = Ui.Button("ADMIN DASHBOARD", 90, 175, 210); admin.Click += delegate { using (AdminForm f = new AdminForm()) f.ShowDialog(this); Close(); }; Controls.Add(admin);
            Button member = Ui.Button("MEMBER DASHBOARD", 330, 175, 210); member.Click += delegate { using (MemberForm f = new MemberForm()) f.ShowDialog(this); Close(); }; Controls.Add(member);
            Button cancel = Ui.Button("CANCEL", 220, 260, 210); cancel.Click += delegate { Close(); }; Controls.Add(cancel);
        }
    }

    public class AdminForm : Form
    {
        public AdminForm()
        {
            Ui.Style(this, "Admin Dashboard", 900, 650);
            Controls.Add(Ui.Heading("ADMIN DASHBOARD", 250, 45));
            string[] names = { "Add Society", "View Society", "Update Society", "Manage Members", "Manage Events", "Logout" };
            int y = 130;
            foreach (string name in names)
            {
                Button b = Ui.Button(name, 315, y, 270); b.Tag = name; b.Click += MenuClick; Controls.Add(b); y += 68;
            }
        }
        void MenuClick(object sender, EventArgs e)
        {
            string action = (string)((Button)sender).Tag;
            if (action == "Add Society" || action == "Update Society") { using (SocietyForm f = new SocietyForm(action == "Update Society")) f.ShowDialog(this); }
            else if (action == "View Society")
            {
                Society s = AppData.Society.ViewSociety();
                MessageBox.Show(s.added ? "Society: " + s.name + "\nPresident: " + s.president + "\nBudget: " + s.budget : "No society has been added.", "Society Details");
            }
            else if (action == "Manage Members") { using (MemberManagementForm f = new MemberManagementForm()) f.ShowDialog(this); }
            else if (action == "Manage Events") { using (EventManagementForm f = new EventManagementForm()) f.ShowDialog(this); }
            else Close();
        }
    }

    public class MemberForm : Form
    {
        public MemberForm()
        {
            Ui.Style(this, "Member Dashboard", 900, 650);
            Controls.Add(Ui.Heading("MEMBER DASHBOARD", 250, 35));
            Button society = Ui.Button("VIEW SOCIETY", 310, 125, 260); society.Click += delegate { Society s = AppData.Society.ViewSociety(); MessageBox.Show(s.added ? "Society: " + s.name + "\nPresident: " + s.president + "\nBudget: " + s.budget : "No society added."); }; Controls.Add(society);
            Button members = Ui.Button("VIEW MEMBERS", 310, 195, 260); members.Click += delegate { using (MemberManagementForm f = new MemberManagementForm(true)) f.ShowDialog(this); }; Controls.Add(members);
            Button events = Ui.Button("VIEW EVENTS", 310, 265, 260); events.Click += delegate { using (EventManagementForm f = new EventManagementForm(true)) f.ShowDialog(this); }; Controls.Add(events);
            Button logout = Ui.Button("LOGOUT", 310, 335, 260); logout.Click += delegate { Close(); }; Controls.Add(logout);
        }
    }

    public class SocietyForm : Form
    {
        TextBox name, president, budget; bool update;
        public SocietyForm(bool isUpdate)
        {
            update = isUpdate; Ui.Style(this, update ? "Update Society" : "Add Society", 700, 500);
            Controls.Add(Ui.Heading(update ? "UPDATE SOCIETY" : "ADD SOCIETY", 150, 35));
            Controls.Add(Ui.Label("Society Name", 90, 140)); name = Ui.TextBox(270, 140, 300); Controls.Add(name);
            Controls.Add(Ui.Label("President Name", 90, 205)); president = Ui.TextBox(270, 205, 300); Controls.Add(president);
            Controls.Add(Ui.Label("Budget", 90, 270)); budget = Ui.TextBox(270, 270, 300); Controls.Add(budget);
            Society s = AppData.Society.ViewSociety(); if (update && s.added) { name.Text = s.name; president.Text = s.president; budget.Text = s.budget.ToString(); }
            Button save = Ui.Button("SAVE", 160, 355, 160); save.Click += SaveClick; Controls.Add(save);
            Button back = Ui.Button("BACK", 360, 355, 160); back.Click += delegate { Close(); }; Controls.Add(back);
        }
        void SaveClick(object sender, EventArgs e)
        {
            int amount; if (name.Text.Trim() == "" || president.Text.Trim() == "" || !int.TryParse(budget.Text, out amount) || amount < 0) { MessageBox.Show("Enter valid society details and numeric budget."); return; }
            if (update) AppData.Society.UpdateSociety(name.Text.Trim(), president.Text.Trim(), amount); else AppData.Society.AddSociety(name.Text.Trim(), president.Text.Trim(), amount);
            MessageBox.Show("Society saved successfully."); Close();
        }
    }

    public class MemberManagementForm : Form
    {
        TextBox id, name, roll; DataGridView grid; bool viewOnly;
        public MemberManagementForm(bool onlyView = false)
        {
            viewOnly = onlyView; Ui.Style(this, onlyView ? "View Members" : "Manage Members", 1000, 680);
            Controls.Add(Ui.Heading(onlyView ? "SOCIETY MEMBERS" : "MANAGE MEMBERS", 30, 20));
            if (!onlyView)
            {
                Controls.Add(Ui.Label("Member ID", 30, 95, 100)); id = Ui.TextBox(130, 95, 130); Controls.Add(id);
                Controls.Add(Ui.Label("Name", 280, 95, 70)); name = Ui.TextBox(350, 95, 180); Controls.Add(name);
                Controls.Add(Ui.Label("Roll", 550, 95, 60)); roll = Ui.TextBox(610, 95, 180); Controls.Add(roll);
                Button add = Ui.Button("ADD", 30, 145, 130); add.Click += AddClick; Controls.Add(add);
                Button update = Ui.Button("UPDATE SELECTED", 180, 145, 190); update.Click += UpdateClick; Controls.Add(update);
                Button delete = Ui.Button("DELETE SELECTED", 390, 145, 190); delete.Click += DeleteClick; Controls.Add(delete);
            }
            grid = Ui.Grid(30, onlyView ? 100 : 210, 920, onlyView ? 450 : 390); Controls.Add(grid); RefreshGrid();
            Button close = Ui.Button("BACK", 760, 610, 160); close.Click += delegate { Close(); }; Controls.Add(close);
        }
        void RefreshGrid() { grid.DataSource = null; grid.DataSource = AppData.Society.ViewMembers().ConvertAll(m => new { m.id, m.name, m.roll }); }
        bool GetId(out int value) { return int.TryParse(id.Text, out value); }
        void AddClick(object sender, EventArgs e) { int n; if (!GetId(out n) || name.Text.Trim() == "" || roll.Text.Trim() == "") { MessageBox.Show("Enter valid ID, name and roll."); return; } if (!AppData.Society.AddMember(n, name.Text.Trim(), roll.Text.Trim())) { MessageBox.Show("This ID already exists."); return; } RefreshGrid(); Clear(); }
        void UpdateClick(object sender, EventArgs e) { int n; if (!GetId(out n) || name.Text.Trim() == "" || roll.Text.Trim() == "") { MessageBox.Show("Enter member ID and new details."); return; } if (!AppData.Society.UpdateMember(n, name.Text.Trim(), roll.Text.Trim())) MessageBox.Show("Member not found."); else { RefreshGrid(); MessageBox.Show("Member updated."); } }
        void DeleteClick(object sender, EventArgs e) { int n; if (!GetId(out n)) { MessageBox.Show("Enter member ID to delete."); return; } if (!AppData.Society.DeleteMember(n)) MessageBox.Show("Member not found."); else { RefreshGrid(); Clear(); } }
        void Clear() { id.Clear(); name.Clear(); roll.Clear(); }
    }

    public class EventManagementForm : Form
    {
        TextBox title, date, expense, oldTitle; DataGridView grid; bool viewOnly;
        public EventManagementForm(bool onlyView = false)
        {
            viewOnly = onlyView; Ui.Style(this, onlyView ? "View Events" : "Manage Events", 1000, 700);
            Controls.Add(Ui.Heading(onlyView ? "SOCIETY EVENTS" : "MANAGE EVENTS", 30, 20));
            if (!onlyView)
            {
                Controls.Add(Ui.Label("Title", 30, 90, 80)); title = Ui.TextBox(110, 90, 190); Controls.Add(title);
                Controls.Add(Ui.Label("Date (number)", 320, 90, 120)); date = Ui.TextBox(440, 90, 110); Controls.Add(date);
                Controls.Add(Ui.Label("Expense", 570, 90, 80)); expense = Ui.TextBox(650, 90, 130); Controls.Add(expense);
                Controls.Add(Ui.Label("Old title for update/delete", 30, 135, 210)); oldTitle = Ui.TextBox(240, 135, 190); Controls.Add(oldTitle);
                Button add = Ui.Button("ADD EVENT", 30, 185, 150); add.Click += AddClick; Controls.Add(add);
                Button update = Ui.Button("UPDATE EVENT", 200, 185, 170); update.Click += UpdateClick; Controls.Add(update);
                Button delete = Ui.Button("DELETE EVENT", 390, 185, 170); delete.Click += DeleteClick; Controls.Add(delete);
            }
            grid = Ui.Grid(30, onlyView ? 100 : 250, 920, onlyView ? 480 : 350); Controls.Add(grid); RefreshGrid();
            Button close = Ui.Button("BACK", 760, 610, 160); close.Click += delegate { Close(); }; Controls.Add(close);
        }
        void RefreshGrid() { grid.DataSource = null; grid.DataSource = AppData.Society.ViewEvents().ConvertAll(e => new { e.title, e.date, e.expense }); }
        bool Valid(out int d, out int ex) { d = 0; ex = 0; return int.TryParse(date.Text, out d) && int.TryParse(expense.Text, out ex) && d >= 0 && ex >= 0 && title.Text.Trim() != ""; }
        void AddClick(object sender, EventArgs e) { int d, ex; if (!Valid(out d, out ex)) { MessageBox.Show("Enter title and valid numeric date/expense."); return; } if (!AppData.Society.AddEvent(title.Text.Trim(), d, ex)) { MessageBox.Show("An event with this title already exists."); return; } RefreshGrid(); Clear(); }
        void UpdateClick(object sender, EventArgs e) { int d, ex; if (oldTitle.Text.Trim() == "" || !Valid(out d, out ex)) { MessageBox.Show("Enter old title and new event details."); return; } if (!AppData.Society.UpdateEvent(oldTitle.Text.Trim(), title.Text.Trim(), d, ex)) MessageBox.Show("Event not found."); else { RefreshGrid(); MessageBox.Show("Event updated."); Clear(); } }
        void DeleteClick(object sender, EventArgs e) { if (oldTitle.Text.Trim() == "") { MessageBox.Show("Enter the event title in Old title box."); return; } if (!AppData.Society.DeleteEvent(oldTitle.Text.Trim())) MessageBox.Show("Event not found."); else { RefreshGrid(); MessageBox.Show("Event deleted."); Clear(); } }
        void Clear() { title.Clear(); date.Clear(); expense.Clear(); oldTitle.Clear(); }
    }
}
