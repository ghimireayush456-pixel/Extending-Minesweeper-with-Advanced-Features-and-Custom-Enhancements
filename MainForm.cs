using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Text.Json;

public partial class MainForm : Form
{
    private Dictionary<string, Theme> themes;
    private Theme currentTheme;
    private Board currentBoard;
    private List<Button> cellButtons;

    // Controls
    private FlowLayoutPanel flowLayoutPanel1;
    private Button btnSave;
    private Button btnLoad;
    private ComboBox cmbThemes;

    public MainForm()
    {
        InitializeComponent();

        InitializeThemes();
        PopulateThemeDropdown();
        ApplyTheme("Classic");
        currentBoard = new Board(8, 8, 10);
        InitializeGameGrid();

        this.btnSave.Click += btnSave_Click;
        this.btnLoad.Click += btnLoad_Click;
        this.cmbThemes.SelectedIndexChanged += cmbThemes_SelectedIndexChanged;
    }

    private void InitializeComponent()
    {
        // Initialize controls
        this.flowLayoutPanel1 = new FlowLayoutPanel();
        this.btnSave = new Button();
        this.btnLoad = new Button();
        this.cmbThemes = new ComboBox();

        // flowLayoutPanel1
        this.flowLayoutPanel1.Location = new Point(12, 12);
        this.flowLayoutPanel1.Size = new Size(480, 480);
        this.flowLayoutPanel1.Name = "flowLayoutPanel1";

        // btnSave
        this.btnSave.Location = new Point(510, 50);
        this.btnSave.Size = new Size(75, 30);
        this.btnSave.Text = "Save";

        // btnLoad
        this.btnLoad.Location = new Point(510, 100);
        this.btnLoad.Size = new Size(75, 30);
        this.btnLoad.Text = "Load";

        // cmbThemes
        this.cmbThemes.Location = new Point(510, 150);
        this.cmbThemes.Size = new Size(120, 21);
        this.cmbThemes.DropDownStyle = ComboBoxStyle.DropDownList;

        // Add controls
        this.Controls.Add(this.flowLayoutPanel1);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnLoad);
        this.Controls.Add(this.cmbThemes);

        // Form settings
        this.ClientSize = new Size(650, 510);
        this.Text = "MineSweeper with Extensions";
    }

    private void InitializeThemes()
    {
        // Replace null with actual images if available
        byte[] flagIconBytes = null; // Example: ImageToByteArray(Properties.Resources.FlagIcon);
        byte[] seasonalFlagBytes = null; // Example: ImageToByteArray(Properties.Resources.SeasonalFlag);

        themes = new Dictionary<string, Theme>
        {
            { "Classic", new Theme(Color.LightGray, Color.White, flagIconBytes, "Arial", 10f) },
            { "Dark Mode", new Theme(Color.Black, Color.DarkGray, flagIconBytes, "Arial", 10f) },
            { "Seasonal", new Theme(Color.LightPink, Color.LightYellow, seasonalFlagBytes, "Comic Sans MS", 12f) }
        };
    }

    private void PopulateThemeDropdown()
    {
        cmbThemes.Items.Clear();
        foreach (var themeName in themes.Keys)
        {
            cmbThemes.Items.Add(themeName);
        }
        if (cmbThemes.Items.Count > 0)
            cmbThemes.SelectedIndex = 0; // Default selection
    }

    private void ApplyTheme(string themeName)
    {
        if (themes.ContainsKey(themeName))
        {
            currentTheme = themes[themeName];
            this.BackColor = currentTheme.GetBackgroundColor();
            RefreshGameGrid();
        }
    }

    private void RefreshGameGrid()
    {
        if (cellButtons == null) return;
        foreach (var btn in cellButtons)
        {
            btn.BackColor = currentTheme.GetCellColor();
            btn.Font = new Font(currentTheme.FontName, currentTheme.FontSize);
        }
    }

    private void InitializeGameGrid()
    {
        cellButtons = new List<Button>();
        flowLayoutPanel1.Controls.Clear();

        for (int r = 0; r < currentBoard.Rows; r++)
        {
            for (int c = 0; c < currentBoard.Columns; c++)
            {
                Button btn = new Button();
                btn.Width = 30;
                btn.Height = 30;
                btn.Tag = r * currentBoard.Columns + c;
                btn.BackColor = currentTheme.GetCellColor();
                btn.Font = new Font(currentTheme.FontName, currentTheme.FontSize);
                btn.Click += CellButton_Click;
                flowLayoutPanel1.Controls.Add(btn);
                cellButtons.Add(btn);
            }
        }
    }

    private void CellButton_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        int index = (int)btn.Tag;
        MessageBox.Show($"Clicked cell index: {index}");
        // Implement your reveal logic here
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        SaveGame();
    }

    private void btnLoad_Click(object sender, EventArgs e)
    {
        LoadGame();
    }

    private void SaveGame()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(currentBoard, options);
            File.WriteAllText("savegame.json", jsonString);
            MessageBox.Show("Game saved successfully!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error saving game: " + ex.Message);
        }
    }

    private void LoadGame()
    {
        try
        {
            if (File.Exists("savegame.json"))
            {
                string jsonString = File.ReadAllText("savegame.json");
                currentBoard = JsonSerializer.Deserialize<Board>(jsonString);
                InitializeGameGrid();
                MessageBox.Show("Game loaded successfully!");
            }
            else
            {
                MessageBox.Show("No saved game found.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error loading game: " + ex.Message);
        }
    }

    private void cmbThemes_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedTheme = cmbThemes.SelectedItem.ToString();
        ApplyTheme(selectedTheme);
    }
}