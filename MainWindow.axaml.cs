using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Linq;

namespace Lab9;

public partial class MainWindow : Window {
    private SqliteConnection _db;

    public MainWindow() {
        InitializeComponent();
        InitializeDatabase();
        SetupEventHandlers();
        UpdateRecordCount();
    }

    private void InitializeDatabase() {
        const string dbPath = "records.db";
        var createTable = !File.Exists(dbPath);

        _db = new SqliteConnection($"Data Source={dbPath}");
        _db.Open();

        if (!createTable) return;
        const string createTableSql = """
                                      CREATE TABLE records (
                                          id INTEGER PRIMARY KEY AUTOINCREMENT,
                                          field1 TEXT, field2 TEXT, field3 TEXT,
                                          field4 TEXT, field5 TEXT, field6 TEXT,
                                          field7 TEXT, field8 TEXT, field9 TEXT,
                                          field10 TEXT, field11 TEXT, field12 TEXT,
                                          field13 TEXT, field14 TEXT, field15 TEXT
                                      )
                                      """;
        using var cmd = new SqliteCommand(createTableSql, _db);
        cmd.ExecuteNonQuery();
    }

    private void SetupEventHandlers() {
        SaveButton.Click += SaveButton_Click;
        LoadButton.Click += LoadButton_Click;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e) {
        var fieldValues = new[] {
            Field1TextBox.Text ?? "",
            Field2TextBox.Text ?? "",
            Field3TextBox.Text ?? "",
            Field4TextBox.Text ?? "",
            Field5TextBox.Text ?? "",
            Field6TextBox.Text ?? "",
            Field7TextBox.Text ?? "",
            Field8TextBox.Text ?? "",
            Field9TextBox.Text ?? "",
            Field10TextBox.Text ?? "",
            Field11TextBox.Text ?? "",
            Field12TextBox.Text ?? "",
            Field13TextBox.Text ?? "",
            Field14TextBox.Text ?? "",
            Field15TextBox.Text ?? ""
        };

        var paramNames = string.Join(",", Enumerable.Range(1, 15).Select(i => $"@p{i}"));
        var fieldNames = string.Join(",", Enumerable.Range(1, 15).Select(i => $"field{i}"));

        var insertSql = $"INSERT INTO records ({fieldNames}) VALUES ({paramNames})";

        using (var cmd = new SqliteCommand(insertSql, _db)) {
            for (var i = 0; i < 15; i++)
                cmd.Parameters.AddWithValue($"@p{i + 1}", fieldValues[i]);

            cmd.ExecuteNonQuery();
        }

        UpdateRecordCount();
        ClearForm();
    }

    private void LoadButton_Click(object sender, RoutedEventArgs e) {
        if (RecordNumberBox.Value >= 1) {
            LoadRecord((int)RecordNumberBox.Value);
        }
    }

    private void LoadRecord(int recordId) {
        using var cmd = new SqliteCommand("SELECT * FROM records WHERE id = @id", _db);
        cmd.Parameters.AddWithValue("@id", recordId);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return;
        Field1TextBox.Text = reader.IsDBNull(1) ? "" : reader.GetString(1);
        Field2TextBox.Text = reader.IsDBNull(2) ? "" : reader.GetString(2);
        Field3TextBox.Text = reader.IsDBNull(3) ? "" : reader.GetString(3);
        Field4TextBox.Text = reader.IsDBNull(4) ? "" : reader.GetString(4);
        Field5TextBox.Text = reader.IsDBNull(5) ? "" : reader.GetString(5);
        Field6TextBox.Text = reader.IsDBNull(6) ? "" : reader.GetString(6);
        Field7TextBox.Text = reader.IsDBNull(7) ? "" : reader.GetString(7);
        Field8TextBox.Text = reader.IsDBNull(8) ? "" : reader.GetString(8);
        Field9TextBox.Text = reader.IsDBNull(9) ? "" : reader.GetString(9);
        Field10TextBox.Text = reader.IsDBNull(10) ? "" : reader.GetString(10);
        Field11TextBox.Text = reader.IsDBNull(11) ? "" : reader.GetString(11);
        Field12TextBox.Text = reader.IsDBNull(12) ? "" : reader.GetString(12);
        Field13TextBox.Text = reader.IsDBNull(13) ? "" : reader.GetString(13);
        Field14TextBox.Text = reader.IsDBNull(14) ? "" : reader.GetString(14);
        Field15TextBox.Text = reader.IsDBNull(15) ? "" : reader.GetString(15);
    }

    private void UpdateRecordCount() {
        using var cmd = new SqliteCommand("SELECT COUNT(*) FROM records", _db);
        var count = cmd.ExecuteScalar();
        RecordCountText.Text = $"Ilość wpisów w bazie: {count}";
    }

    private void ClearForm() {
        Field1TextBox.Text = "";
        Field2TextBox.Text = "";
        Field3TextBox.Text = "";
        Field4TextBox.Text = "";
        Field5TextBox.Text = "";
        Field6TextBox.Text = "";
        Field7TextBox.Text = "";
        Field8TextBox.Text = "";
        Field9TextBox.Text = "";
        Field10TextBox.Text = "";
        Field11TextBox.Text = "";
        Field12TextBox.Text = "";
        Field13TextBox.Text = "";
        Field14TextBox.Text = "";
        Field15TextBox.Text = "";
    }
}