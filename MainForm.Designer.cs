using System.Windows.Forms;
namespace MineSweeperProject6
{
    partial class MainForm : Form
    {
        // Control declarations
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.ComboBox cmbThemes;

        private void InitializeComponent()
        {
            // Instantiate controls
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.cmbThemes = new System.Windows.Forms.ComboBox();

            // flowLayoutPanel1
            this.flowLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(480, 480);
            this.flowLayoutPanel1.TabIndex = 0;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(510, 50);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.Text = "Save";

            // btnLoad
            this.btnLoad.Location = new System.Drawing.Point(510, 100);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 30);
            this.btnLoad.Text = "Load";

            // cmbThemes
            this.cmbThemes.Location = new System.Drawing.Point(510, 150);
            this.cmbThemes.Name = "cmbThemes";
            this.cmbThemes.Size = new System.Drawing.Size(120, 21);
            this.cmbThemes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Add controls to form
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.cmbThemes);

            // Form properties
            this.ClientSize = new System.Drawing.Size(650, 510);
            this.Text = "MineSweeper with Extensions";
        }
    }
}