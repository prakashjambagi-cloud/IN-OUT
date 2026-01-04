using IN_OUT;
using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace MK_IN_OUT
{
    public partial class Login : Form
    {
        string dbFolder = @"C:\JobWorkData\";
        string dbPath;
        string conStr;

        public Login()
        {
            InitializeComponent();

            // Create folder if missing
            if (!Directory.Exists(dbFolder))
                Directory.CreateDirectory(dbFolder);

            dbPath = Path.Combine(dbFolder, "database.db");
            conStr = $@"Data Source={dbPath};Version=3;";

            // Create database & Tables if missing
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);

                using (SQLiteConnection con = new SQLiteConnection(conStr))
                {
                    con.Open();

                  

                    // Users Table
                    string userTable = @"
                    CREATE Table IF NOT EXISTS Users(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT,
                        Password TEXT
                    );";
                    new SQLiteCommand(userTable, con).ExecuteNonQuery();

                    // Party Table
                    string partyTable = @"
                    CREATE Table IF NOT EXISTS Party(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        P_Name TEXT,
                        P_Add TEXT,
                        P_GSTNo TEXT
                    );";
                    new SQLiteCommand(partyTable, con).ExecuteNonQuery();

                    // Job Table
                    string jobTable = @"
                    CREATE Table IF NOT EXISTS Job(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Job_Name TEXT,
                        Description TEXT,
                        Party_Id INTEGER,
                        FOREIGN KEY (Party_Id) REFERENCES Party(Id)
                    );";
                    new SQLiteCommand(jobTable, con).ExecuteNonQuery();

                    // Insert default user if not exists
                    string insertUser = @"
                    INSERT INTO Users (Username, Password)
                    SELECT 'a','a'
                    WHERE NOT EXISTS (SELECT 1 FROM Users);";
                    new SQLiteCommand(insertUser, con).ExecuteNonQuery();

                    // stock in Table

                    string stockIn = @"
                    CREATE Table IF NOT EXISTS Inward(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Job_Id INTEGER,
                        Party_Id INTEGER,
                        ChallanNo TEXT,
                        Narreation TEXT,
                        Qty INTEGER,
                        Date DATETIME,
                        ReferanceNo INTEGER,
                        FOREIGN KEY (Party_Id) REFERENCES Party(Id),
                        FOREIGN KEY (Job_Id) REFERENCES Job(Id)
                    );";
                    new SQLiteCommand(stockIn, con).ExecuteNonQuery();


                    string stockOut = @"
                     CREATE Table IF NOT EXISTS Outward(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Job_Id INTEGER,
                        Party_Id INTEGER,
                        ChallanNo TEXT,
                        Narreation TEXT,
                        Qty INTEGER,
                        Date DATETIME,
                        ReferanceNo INTEGER,
                        MR INTEGER,
                        CR INTEGER,
                        AsItIs INTEGER,
                        RW INTEGER,
                        Ok INTEGER,
                        FOREIGN KEY (Party_Id) REFERENCES Party(Id),
                        FOREIGN KEY (Job_Id) REFERENCES Job(Id)
                    );";
                    new SQLiteCommand(stockOut, con).ExecuteNonQuery();

                    con.Close();
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection con = new SQLiteConnection(conStr))
            {
                con.Open();

                string sql = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                SQLiteCommand cmd = new SQLiteCommand(sql, con);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                con.Close();
            }
        }
    }
}
