namespace NhomNghienCuuManager;

partial class MainForm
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
        this.panelSidebar = new System.Windows.Forms.Panel();
        this.btnDangXuat = new System.Windows.Forms.Button();
        this.btnThamGia = new System.Windows.Forms.Button();
        this.btnNhomNC = new System.Windows.Forms.Button();
        this.btnDeAn = new System.Windows.Forms.Button();
        this.btnNhanVien = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.panelTop = new System.Windows.Forms.Panel();
        this.lblCurrentPage = new System.Windows.Forms.Label();
        this.lblServerInfo = new System.Windows.Forms.Label();
        this.panelContent = new System.Windows.Forms.Panel();
        this.panelSidebar.SuspendLayout();
        this.panelTop.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelSidebar
        // 
        this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
        this.panelSidebar.Controls.Add(this.btnDangXuat);
        this.panelSidebar.Controls.Add(this.btnThamGia);
        this.panelSidebar.Controls.Add(this.btnNhomNC);
        this.panelSidebar.Controls.Add(this.btnDeAn);
        this.panelSidebar.Controls.Add(this.btnNhanVien);
        this.panelSidebar.Controls.Add(this.lblTitle);
        this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this.panelSidebar.Location = new System.Drawing.Point(0, 0);
        this.panelSidebar.Name = "panelSidebar";
        this.panelSidebar.Size = new System.Drawing.Size(250, 700);
        this.panelSidebar.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(20, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(210, 50);
        this.lblTitle.MaximumSize = new System.Drawing.Size(210, 0);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "QUẢN LÝ NHÓM NGHIÊN CỨU";
        // 
        // btnNhanVien
        // 
        this.btnNhanVien.FlatAppearance.BorderSize = 0;
        this.btnNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNhanVien.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.btnNhanVien.ForeColor = System.Drawing.Color.White;
        this.btnNhanVien.Location = new System.Drawing.Point(0, 100);
        this.btnNhanVien.Name = "btnNhanVien";
        this.btnNhanVien.Size = new System.Drawing.Size(250, 50);
        this.btnNhanVien.TabIndex = 1;
        this.btnNhanVien.Text = "📋 Quản Lý Nhân Viên";
        this.btnNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNhanVien.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnNhanVien.UseVisualStyleBackColor = true;
        this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
        this.btnNhanVien.MouseEnter += (s, e) => ((Button)s).BackColor = System.Drawing.Color.FromArgb(62, 62, 86);
        this.btnNhanVien.MouseLeave += (s, e) => ((Button)s).BackColor = System.Drawing.Color.Transparent;
        // 
        // btnDeAn
        // 
        this.btnDeAn.FlatAppearance.BorderSize = 0;
        this.btnDeAn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDeAn.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.btnDeAn.ForeColor = System.Drawing.Color.White;
        this.btnDeAn.Location = new System.Drawing.Point(0, 150);
        this.btnDeAn.Name = "btnDeAn";
        this.btnDeAn.Size = new System.Drawing.Size(250, 50);
        this.btnDeAn.TabIndex = 2;
        this.btnDeAn.Text = "📁 Quản Lý Đề Án";
        this.btnDeAn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnDeAn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnDeAn.UseVisualStyleBackColor = true;
        this.btnDeAn.Click += new System.EventHandler(this.btnDeAn_Click);
        this.btnDeAn.MouseEnter += (s, e) => ((Button)s).BackColor = System.Drawing.Color.FromArgb(62, 62, 86);
        this.btnDeAn.MouseLeave += (s, e) => ((Button)s).BackColor = System.Drawing.Color.Transparent;
        // 
        // btnNhomNC
        // 
        this.btnNhomNC.FlatAppearance.BorderSize = 0;
        this.btnNhomNC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNhomNC.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.btnNhomNC.ForeColor = System.Drawing.Color.White;
        this.btnNhomNC.Location = new System.Drawing.Point(0, 200);
        this.btnNhomNC.Name = "btnNhomNC";
        this.btnNhomNC.Size = new System.Drawing.Size(250, 50);
        this.btnNhomNC.TabIndex = 3;
        this.btnNhomNC.Text = "👥 Quản Lý Nhóm NC";
        this.btnNhomNC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNhomNC.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnNhomNC.UseVisualStyleBackColor = true;
        this.btnNhomNC.Click += new System.EventHandler(this.btnNhomNC_Click);
        this.btnNhomNC.MouseEnter += (s, e) => ((Button)s).BackColor = System.Drawing.Color.FromArgb(62, 62, 86);
        this.btnNhomNC.MouseLeave += (s, e) => ((Button)s).BackColor = System.Drawing.Color.Transparent;
        // 
        // btnThamGia
        // 
        this.btnThamGia.FlatAppearance.BorderSize = 0;
        this.btnThamGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnThamGia.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.btnThamGia.ForeColor = System.Drawing.Color.White;
        this.btnThamGia.Location = new System.Drawing.Point(0, 250);
        this.btnThamGia.Name = "btnThamGia";
        this.btnThamGia.Size = new System.Drawing.Size(250, 50);
        this.btnThamGia.TabIndex = 4;
        this.btnThamGia.Text = "🔗 Quản Lý Tham Gia";
        this.btnThamGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnThamGia.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnThamGia.UseVisualStyleBackColor = true;
        this.btnThamGia.Click += new System.EventHandler(this.btnThamGia_Click);
        this.btnThamGia.MouseEnter += (s, e) => ((Button)s).BackColor = System.Drawing.Color.FromArgb(62, 62, 86);
        this.btnThamGia.MouseLeave += (s, e) => ((Button)s).BackColor = System.Drawing.Color.Transparent;
        // 
        // btnDangXuat
        // 
        this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.btnDangXuat.FlatAppearance.BorderSize = 0;
        this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.btnDangXuat.ForeColor = System.Drawing.Color.White;
        this.btnDangXuat.Location = new System.Drawing.Point(0, 650);
        this.btnDangXuat.Name = "btnDangXuat";
        this.btnDangXuat.Size = new System.Drawing.Size(250, 50);
        this.btnDangXuat.TabIndex = 5;
        this.btnDangXuat.Text = "🚪 Đăng Xuất";
        this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnDangXuat.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnDangXuat.UseVisualStyleBackColor = true;
        this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
        this.btnDangXuat.MouseEnter += (s, e) => ((Button)s).BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
        this.btnDangXuat.MouseLeave += (s, e) => ((Button)s).BackColor = System.Drawing.Color.Transparent;
        // 
        // panelTop
        // 
        this.panelTop.BackColor = System.Drawing.Color.White;
        this.panelTop.Controls.Add(this.lblCurrentPage);
        this.panelTop.Controls.Add(this.lblServerInfo);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(250, 0);
        this.panelTop.Name = "panelTop";
        this.panelTop.Size = new System.Drawing.Size(950, 60);
        this.panelTop.TabIndex = 1;
        // 
        // lblCurrentPage
        // 
        this.lblCurrentPage.AutoSize = true;
        this.lblCurrentPage.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblCurrentPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
        this.lblCurrentPage.Location = new System.Drawing.Point(20, 15);
        this.lblCurrentPage.Name = "lblCurrentPage";
        this.lblCurrentPage.Size = new System.Drawing.Size(200, 30);
        this.lblCurrentPage.TabIndex = 0;
        this.lblCurrentPage.Text = "Trang Chủ";
        // 
        // lblServerInfo
        // 
        this.lblServerInfo.AutoSize = true;
        this.lblServerInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblServerInfo.ForeColor = System.Drawing.Color.Gray;
        this.lblServerInfo.Location = new System.Drawing.Point(600, 20);
        this.lblServerInfo.Name = "lblServerInfo";
        this.lblServerInfo.Size = new System.Drawing.Size(300, 15);
        this.lblServerInfo.TabIndex = 1;
        this.lblServerInfo.Text = "Server: . | Database: NhomNghienCuuDB | User: Windows Auth";
        this.lblServerInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        // 
        // panelContent
        // 
        this.panelContent.BackColor = System.Drawing.Color.WhiteSmoke;
        this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelContent.Location = new System.Drawing.Point(250, 60);
        this.panelContent.Name = "panelContent";
        this.panelContent.Size = new System.Drawing.Size(950, 640);
        this.panelContent.TabIndex = 2;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1200, 700);
        this.Controls.Add(this.panelContent);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelSidebar);
        this.Name = "MainForm";
        this.Text = "Quản Lý Nhóm Nghiên Cứu";
        this.panelSidebar.ResumeLayout(false);
        this.panelSidebar.PerformLayout();
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelSidebar;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Button btnNhanVien;
    private System.Windows.Forms.Button btnDeAn;
    private System.Windows.Forms.Button btnNhomNC;
    private System.Windows.Forms.Button btnThamGia;
    private System.Windows.Forms.Button btnDangXuat;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblCurrentPage;
    private System.Windows.Forms.Label lblServerInfo;
    private System.Windows.Forms.Panel panelContent;
}
