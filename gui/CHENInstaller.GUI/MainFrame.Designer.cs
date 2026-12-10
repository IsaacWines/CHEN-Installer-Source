namespace CHENInstaller.GUI;

partial class MainFrame
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        mainTableLayoutPanel = new TableLayoutPanel();
        titlePanel = new Panel();
        titleLabel = new Label();
        midLayoutPanel = new TableLayoutPanel();
        logOutputPanel = new Panel();
        logTextBox = new TextBox();
        softwareCheckPanel = new Panel();
        checkboxPanelLayout = new TableLayoutPanel();
        softwareCheckListBox = new CheckedListBox();
        serverPathLayout = new TableLayoutPanel();
        serverRootTextBox = new TextBox();
        serverLabelPanel = new Panel();
        serverLabel = new Label();
        horizBorderPanel = new Panel();
        buttonPanel = new Panel();
        buttonLayoutPanel = new TableLayoutPanel();
        openLogsButton = new Button();
        refreshButton = new Button();
        installButton = new Button();
        installProgressBar = new ProgressBar();
        mainTableLayoutPanel.SuspendLayout();
        titlePanel.SuspendLayout();
        midLayoutPanel.SuspendLayout();
        logOutputPanel.SuspendLayout();
        softwareCheckPanel.SuspendLayout();
        checkboxPanelLayout.SuspendLayout();
        serverPathLayout.SuspendLayout();
        serverLabelPanel.SuspendLayout();
        buttonPanel.SuspendLayout();
        buttonLayoutPanel.SuspendLayout();
        SuspendLayout();
        // 
        // mainTableLayoutPanel
        // 
        mainTableLayoutPanel.ColumnCount = 1;
        mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainTableLayoutPanel.Controls.Add(titlePanel, 0, 0);
        mainTableLayoutPanel.Controls.Add(midLayoutPanel, 0, 1);
        mainTableLayoutPanel.Controls.Add(buttonPanel, 0, 2);
        mainTableLayoutPanel.Controls.Add(installProgressBar, 0, 3);
        mainTableLayoutPanel.Dock = DockStyle.Fill;
        mainTableLayoutPanel.Location = new Point(0, 0);
        mainTableLayoutPanel.Margin = new Padding(0);
        mainTableLayoutPanel.Name = "mainTableLayoutPanel";
        mainTableLayoutPanel.Padding = new Padding(12);
        mainTableLayoutPanel.RowCount = 4;
        mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        mainTableLayoutPanel.Size = new Size(984, 611);
        mainTableLayoutPanel.TabIndex = 0;
        // 
        // titlePanel
        // 
        titlePanel.BackColor = Color.Silver;
        titlePanel.BorderStyle = BorderStyle.FixedSingle;
        titlePanel.Controls.Add(titleLabel);
        titlePanel.Dock = DockStyle.Fill;
        titlePanel.Location = new Point(15, 15);
        titlePanel.Name = "titlePanel";
        titlePanel.Size = new Size(954, 58);
        titlePanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("JetBrainsMono NF", 32F, FontStyle.Bold, GraphicsUnit.Point, 0);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Margin = new Padding(3);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(952, 56);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "CHEN Installer Tool";
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // midLayoutPanel
        // 
        midLayoutPanel.ColumnCount = 2;
        midLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        midLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        midLayoutPanel.Controls.Add(logOutputPanel, 1, 0);
        midLayoutPanel.Controls.Add(softwareCheckPanel, 0, 0);
        midLayoutPanel.Dock = DockStyle.Fill;
        midLayoutPanel.Location = new Point(12, 76);
        midLayoutPanel.Margin = new Padding(0);
        midLayoutPanel.Name = "midLayoutPanel";
        midLayoutPanel.RowCount = 1;
        midLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        midLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        midLayoutPanel.Size = new Size(960, 427);
        midLayoutPanel.TabIndex = 1;
        // 
        // logOutputPanel
        // 
        logOutputPanel.BackColor = Color.Silver;
        logOutputPanel.BorderStyle = BorderStyle.FixedSingle;
        logOutputPanel.Controls.Add(logTextBox);
        logOutputPanel.Dock = DockStyle.Fill;
        logOutputPanel.Location = new Point(483, 3);
        logOutputPanel.Name = "logOutputPanel";
        logOutputPanel.Padding = new Padding(5);
        logOutputPanel.Size = new Size(474, 421);
        logOutputPanel.TabIndex = 0;
        // 
        // logTextBox
        // 
        logTextBox.BackColor = Color.Silver;
        logTextBox.BorderStyle = BorderStyle.None;
        logTextBox.Dock = DockStyle.Fill;
        logTextBox.Font = new Font("JetBrainsMono NF", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        logTextBox.Location = new Point(5, 5);
        logTextBox.Margin = new Padding(0);
        logTextBox.Multiline = true;
        logTextBox.Name = "logTextBox";
        logTextBox.ReadOnly = true;
        logTextBox.ScrollBars = ScrollBars.Vertical;
        logTextBox.Size = new Size(462, 409);
        logTextBox.TabIndex = 1;
        // 
        // softwareCheckPanel
        // 
        softwareCheckPanel.BackColor = Color.Silver;
        softwareCheckPanel.BorderStyle = BorderStyle.FixedSingle;
        softwareCheckPanel.Controls.Add(checkboxPanelLayout);
        softwareCheckPanel.Dock = DockStyle.Fill;
        softwareCheckPanel.Location = new Point(3, 3);
        softwareCheckPanel.Name = "softwareCheckPanel";
        softwareCheckPanel.Padding = new Padding(5);
        softwareCheckPanel.Size = new Size(474, 421);
        softwareCheckPanel.TabIndex = 0;
        // 
        // checkboxPanelLayout
        // 
        checkboxPanelLayout.ColumnCount = 1;
        checkboxPanelLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        checkboxPanelLayout.Controls.Add(softwareCheckListBox, 0, 2);
        checkboxPanelLayout.Controls.Add(serverPathLayout, 0, 0);
        checkboxPanelLayout.Controls.Add(horizBorderPanel, 0, 1);
        checkboxPanelLayout.Dock = DockStyle.Fill;
        checkboxPanelLayout.Location = new Point(5, 5);
        checkboxPanelLayout.Name = "checkboxPanelLayout";
        checkboxPanelLayout.RowCount = 3;
        checkboxPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        checkboxPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 2F));
        checkboxPanelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        checkboxPanelLayout.Size = new Size(462, 409);
        checkboxPanelLayout.TabIndex = 1;
        // 
        // softwareCheckListBox
        // 
        softwareCheckListBox.BackColor = Color.Silver;
        softwareCheckListBox.BorderStyle = BorderStyle.None;
        softwareCheckListBox.CheckOnClick = true;
        softwareCheckListBox.Dock = DockStyle.Fill;
        softwareCheckListBox.Font = new Font("JetBrainsMono NF", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        softwareCheckListBox.FormattingEnabled = true;
        softwareCheckListBox.Location = new Point(1, 47);
        softwareCheckListBox.Margin = new Padding(1, 5, 1, 1);
        softwareCheckListBox.Name = "softwareCheckListBox";
        softwareCheckListBox.Size = new Size(460, 361);
        softwareCheckListBox.TabIndex = 0;
        // 
        // serverPathLayout
        // 
        serverPathLayout.ColumnCount = 2;
        serverPathLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
        serverPathLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.6666641F));
        serverPathLayout.Controls.Add(serverRootTextBox, 1, 0);
        serverPathLayout.Controls.Add(serverLabelPanel, 0, 0);
        serverPathLayout.Dock = DockStyle.Fill;
        serverPathLayout.Location = new Point(3, 3);
        serverPathLayout.Name = "serverPathLayout";
        serverPathLayout.RowCount = 1;
        serverPathLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        serverPathLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        serverPathLayout.Size = new Size(456, 34);
        serverPathLayout.TabIndex = 1;
        // 
        // serverRootTextBox
        // 
        serverRootTextBox.BackColor = Color.LightGray;
        serverRootTextBox.BorderStyle = BorderStyle.FixedSingle;
        serverRootTextBox.Cursor = Cursors.IBeam;
        serverRootTextBox.Dock = DockStyle.Fill;
        serverRootTextBox.Font = new Font("JetBrainsMono NF", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        serverRootTextBox.Location = new Point(154, 3);
        serverRootTextBox.Name = "serverRootTextBox";
        serverRootTextBox.PlaceholderText = "Optional network share";
        serverRootTextBox.Size = new Size(299, 29);
        serverRootTextBox.TabIndex = 0;
        serverRootTextBox.TextChanged += serverRootTextBox_TextChanged;
        // 
        // serverLabelPanel
        // 
        serverLabelPanel.BorderStyle = BorderStyle.FixedSingle;
        serverLabelPanel.Controls.Add(serverLabel);
        serverLabelPanel.Dock = DockStyle.Fill;
        serverLabelPanel.Location = new Point(1, 1);
        serverLabelPanel.Margin = new Padding(1);
        serverLabelPanel.Name = "serverLabelPanel";
        serverLabelPanel.Size = new Size(149, 32);
        serverLabelPanel.TabIndex = 0;
        // 
        // serverLabel
        // 
        serverLabel.BackColor = Color.LightGray;
        serverLabel.Dock = DockStyle.Fill;
        serverLabel.Location = new Point(0, 0);
        serverLabel.Margin = new Padding(3, 0, 0, 0);
        serverLabel.Name = "serverLabel";
        serverLabel.Size = new Size(147, 30);
        serverLabel.TabIndex = 0;
        serverLabel.Text = "Enter Network Root:";
        serverLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // horizBorderPanel
        // 
        horizBorderPanel.BackColor = Color.Black;
        horizBorderPanel.Dock = DockStyle.Fill;
        horizBorderPanel.Location = new Point(0, 40);
        horizBorderPanel.Margin = new Padding(0);
        horizBorderPanel.Name = "horizBorderPanel";
        horizBorderPanel.Size = new Size(462, 2);
        horizBorderPanel.TabIndex = 2;
        // 
        // buttonPanel
        // 
        buttonPanel.BackColor = Color.Transparent;
        buttonPanel.BorderStyle = BorderStyle.FixedSingle;
        buttonPanel.Controls.Add(buttonLayoutPanel);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.Font = new Font("JetBrainsMono NF", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        buttonPanel.Location = new Point(12, 511);
        buttonPanel.Margin = new Padding(0, 8, 0, 8);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(960, 48);
        buttonPanel.TabIndex = 2;
        // 
        // buttonLayoutPanel
        // 
        buttonLayoutPanel.BackColor = Color.Transparent;
        buttonLayoutPanel.ColumnCount = 3;
        buttonLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
        buttonLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
        buttonLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
        buttonLayoutPanel.Controls.Add(openLogsButton, 2, 0);
        buttonLayoutPanel.Controls.Add(refreshButton, 1, 0);
        buttonLayoutPanel.Controls.Add(installButton, 0, 0);
        buttonLayoutPanel.Dock = DockStyle.Fill;
        buttonLayoutPanel.Location = new Point(0, 0);
        buttonLayoutPanel.Name = "buttonLayoutPanel";
        buttonLayoutPanel.RowCount = 1;
        buttonLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        buttonLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        buttonLayoutPanel.Size = new Size(958, 46);
        buttonLayoutPanel.TabIndex = 0;
        // 
        // openLogsButton
        // 
        openLogsButton.BackColor = Color.Silver;
        openLogsButton.Dock = DockStyle.Fill;
        openLogsButton.FlatStyle = FlatStyle.Flat;
        openLogsButton.Location = new Point(644, 4);
        openLogsButton.Margin = new Padding(6, 4, 6, 4);
        openLogsButton.Name = "openLogsButton";
        openLogsButton.Size = new Size(308, 38);
        openLogsButton.TabIndex = 2;
        openLogsButton.Text = "Open Logs";
        openLogsButton.UseVisualStyleBackColor = false;
        openLogsButton.Click += openLogsButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.Silver;
        refreshButton.Dock = DockStyle.Fill;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Location = new Point(325, 4);
        refreshButton.Margin = new Padding(6, 4, 6, 4);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(307, 38);
        refreshButton.TabIndex = 1;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += refreshButton_Click;
        // 
        // installButton
        // 
        installButton.BackColor = Color.Silver;
        installButton.Dock = DockStyle.Fill;
        installButton.FlatStyle = FlatStyle.Flat;
        installButton.Location = new Point(6, 4);
        installButton.Margin = new Padding(6, 4, 6, 4);
        installButton.Name = "installButton";
        installButton.Size = new Size(307, 38);
        installButton.TabIndex = 0;
        installButton.Text = "Install Selected";
        installButton.UseVisualStyleBackColor = false;
        installButton.Click += installButton_Click;
        // 
        // installProgressBar
        // 
        installProgressBar.BackColor = Color.Silver;
        installProgressBar.Dock = DockStyle.Fill;
        installProgressBar.ForeColor = Color.PaleGreen;
        installProgressBar.Location = new Point(15, 570);
        installProgressBar.Name = "installProgressBar";
        installProgressBar.Size = new Size(954, 26);
        installProgressBar.TabIndex = 3;
        // 
        // MainFrame
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Gray;
        ClientSize = new Size(984, 611);
        Controls.Add(mainTableLayoutPanel);
        Font = new Font("JetBrainsMono NF", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Margin = new Padding(2, 1, 2, 1);
        MinimumSize = new Size(900, 600);
        Name = "MainFrame";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CHEN Installer Tool";
        Load += MainFrame_Load;
        mainTableLayoutPanel.ResumeLayout(false);
        titlePanel.ResumeLayout(false);
        midLayoutPanel.ResumeLayout(false);
        logOutputPanel.ResumeLayout(false);
        logOutputPanel.PerformLayout();
        softwareCheckPanel.ResumeLayout(false);
        checkboxPanelLayout.ResumeLayout(false);
        serverPathLayout.ResumeLayout(false);
        serverPathLayout.PerformLayout();
        serverLabelPanel.ResumeLayout(false);
        buttonPanel.ResumeLayout(false);
        buttonLayoutPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainTableLayoutPanel;
    private Panel titlePanel;
    private Label titleLabel;
    private TableLayoutPanel midLayoutPanel;
    private Panel logOutputPanel;
    private Panel softwareCheckPanel;
    private CheckedListBox softwareCheckListBox;
    private TextBox logTextBox;
    private Panel buttonPanel;
    private TableLayoutPanel buttonLayoutPanel;
    private Button installButton;
    private Button openLogsButton;
    private Button refreshButton;
    private ProgressBar installProgressBar;
    private TableLayoutPanel checkboxPanelLayout;
    private TableLayoutPanel serverPathLayout;
    private Panel serverLabelPanel;
    private Label serverLabel;
    private Panel horizBorderPanel;
    private TextBox serverRootTextBox;
}
