namespace TheSimpsonApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        this.pnlTop = new System.Windows.Forms.Panel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.btnSearch = new System.Windows.Forms.Button();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.lblSearch = new System.Windows.Forms.Label();
        this.dgvCharacters = new System.Windows.Forms.DataGridView();
        this.pbCharacter = new System.Windows.Forms.PictureBox();
        this.pnlRight = new System.Windows.Forms.Panel();
        this.lblPhotoTitle = new System.Windows.Forms.Label();
        this.pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCharacters)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.pbCharacter)).BeginInit();
        this.pnlRight.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlTop
        // 
        this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
        this.pnlTop.Controls.Add(this.lblStatus);
        this.pnlTop.Controls.Add(this.btnSearch);
        this.pnlTop.Controls.Add(this.txtSearch);
        this.pnlTop.Controls.Add(this.lblSearch);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Size = new System.Drawing.Size(950, 75);
        this.pnlTop.TabIndex = 0;
        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
        this.lblStatus.Location = new System.Drawing.Point(12, 47);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(182, 15);
        this.lblStatus.TabIndex = 3;
        this.lblStatus.Text = "Cargando datos desde la API...";
        // 
        // btnSearch
        // 
        this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
        this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSearch.FlatAppearance.BorderSize = 0;
        this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSearch.ForeColor = System.Drawing.Color.White;
        this.btnSearch.Location = new System.Drawing.Point(340, 14);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(100, 26);
        this.btnSearch.TabIndex = 2;
        this.btnSearch.Text = "Buscar";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
        // 
        // txtSearch
        // 
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtSearch.Location = new System.Drawing.Point(135, 14);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.Size = new System.Drawing.Size(199, 25);
        this.txtSearch.TabIndex = 1;
        // 
        // lblSearch
        // 
        this.lblSearch.AutoSize = true;
        this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
        this.lblSearch.Location = new System.Drawing.Point(12, 18);
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Size = new System.Drawing.Size(117, 17);
        this.lblSearch.TabIndex = 0;
        this.lblSearch.Text = "Buscar Personaje:";
        // 
        // dgvCharacters
        // 
        this.dgvCharacters.AllowUserToAddRows = false;
        this.dgvCharacters.AllowUserToDeleteRows = false;
        this.dgvCharacters.BackgroundColor = System.Drawing.Color.White;
        this.dgvCharacters.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this.dgvCharacters.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        this.dgvCharacters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this.dgvCharacters.DefaultCellStyle = dataGridViewCellStyle2;
        this.dgvCharacters.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvCharacters.EnableHeadersVisualStyles = false;
        this.dgvCharacters.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
        this.dgvCharacters.Location = new System.Drawing.Point(0, 75);
        this.dgvCharacters.MultiSelect = false;
        this.dgvCharacters.Name = "dgvCharacters";
        this.dgvCharacters.ReadOnly = true;
        this.dgvCharacters.RowHeadersVisible = false;
        this.dgvCharacters.RowTemplate.Height = 25;
        this.dgvCharacters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvCharacters.Size = new System.Drawing.Size(680, 500);
        this.dgvCharacters.TabIndex = 1;
        this.dgvCharacters.SelectionChanged += new System.EventHandler(this.DgvCharacters_SelectionChanged);
        // 
        // pbCharacter
        // 
        this.pbCharacter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
        | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.pbCharacter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
        this.pbCharacter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pbCharacter.Location = new System.Drawing.Point(15, 38);
        this.pbCharacter.Name = "pbCharacter";
        this.pbCharacter.Size = new System.Drawing.Size(240, 310);
        this.pbCharacter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pbCharacter.TabIndex = 2;
        this.pbCharacter.TabStop = false;
        // 
        // pnlRight
        // 
        this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
        this.pnlRight.Controls.Add(this.lblPhotoTitle);
        this.pnlRight.Controls.Add(this.pbCharacter);
        this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
        this.pnlRight.Location = new System.Drawing.Point(680, 75);
        this.pnlRight.Name = "pnlRight";
        this.pnlRight.Size = new System.Drawing.Size(270, 500);
        this.pnlRight.TabIndex = 3;
        // 
        // lblPhotoTitle
        // 
        this.lblPhotoTitle.AutoSize = true;
        this.lblPhotoTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPhotoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
        this.lblPhotoTitle.Location = new System.Drawing.Point(15, 14);
        this.lblPhotoTitle.Name = "lblPhotoTitle";
        this.lblPhotoTitle.Size = new System.Drawing.Size(58, 17);
        this.lblPhotoTitle.TabIndex = 3;
        this.lblPhotoTitle.Text = "Imagen:";
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(950, 575);
        this.Controls.Add(this.dgvCharacters);
        this.Controls.Add(this.pnlRight);
        this.Controls.Add(this.pnlTop);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "The Simpsons - API Explorer";
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCharacters)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.pbCharacter)).EndInit();
        this.pnlRight.ResumeLayout(false);
        this.pnlRight.PerformLayout();
        this.ResumeLayout(false);

    }

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.DataGridView dgvCharacters;
    private System.Windows.Forms.PictureBox pbCharacter;
    private System.Windows.Forms.Panel pnlRight;
    private System.Windows.Forms.Label lblPhotoTitle;
}
