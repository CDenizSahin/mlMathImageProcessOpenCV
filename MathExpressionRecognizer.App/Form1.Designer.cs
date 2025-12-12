namespace MathExpressionRecognizer.App;

partial class Form1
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

    private MenuStrip menuStrip1;
    private ToolStripMenuItem işlemlerToolStripMenuItem;
    private ToolStripMenuItem griTonlamaToolStripMenuItem;
    private ToolStripMenuItem bulanıklaştırToolStripMenuItem;
    private ToolStripMenuItem kenarTespitiToolStripMenuItem;
    private ToolStripMenuItem yüzTanımaToolStripMenuItem;
    private ToolStripMenuItem orijinalGösterToolStripMenuItem;
    private ToolStripMenuItem kaydetToolStripMenuItem;
    private SaveFileDialog saveFileDialog1;

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private System.Windows.Forms.PictureBox pictureBoxInput;
    private System.Windows.Forms.Button btnLoadImage;
    private System.Windows.Forms.Button btnRecognize;
    private System.Windows.Forms.TextBox txtResult;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;

    private void InitializeComponent()
    {
        this.pictureBoxInput = new System.Windows.Forms.PictureBox();
        this.btnLoadImage = new System.Windows.Forms.Button();
        this.btnRecognize = new System.Windows.Forms.Button();
        this.txtResult = new System.Windows.Forms.TextBox();
        this.label1 = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.btnClear = new System.Windows.Forms.Button();
        this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.işlemlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.griTonlamaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.bulanıklaştırToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kenarTespitiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yüzTanımaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.orijinalGösterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxInput)).BeginInit();
        this.menuStrip1.SuspendLayout();
        this.SuspendLayout();
        // 
        // pictureBoxInput
        // 
        this.pictureBoxInput.BackColor = System.Drawing.Color.White;
        this.pictureBoxInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pictureBoxInput.Location = new System.Drawing.Point(12, 41);
        this.pictureBoxInput.Name = "pictureBoxInput";
        this.pictureBoxInput.Size = new System.Drawing.Size(500, 300);
        this.pictureBoxInput.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBoxInput.TabIndex = 0;
        this.pictureBoxInput.TabStop = false;
        // 
        // btnLoadImage
        // 
        this.btnLoadImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
        this.btnLoadImage.FlatAppearance.BorderSize = 0;
        this.btnLoadImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLoadImage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnLoadImage.ForeColor = System.Drawing.Color.White;
        this.btnLoadImage.Location = new System.Drawing.Point(12, 347);
        this.btnLoadImage.Name = "btnLoadImage";
        this.btnLoadImage.Size = new System.Drawing.Size(150, 40);
        this.btnLoadImage.TabIndex = 1;
        this.btnLoadImage.Text = "Resim Yükle";
        this.btnLoadImage.UseVisualStyleBackColor = false;
        this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
        // 
        // btnRecognize
        // 
        this.btnRecognize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
        this.btnRecognize.FlatAppearance.BorderSize = 0;
        this.btnRecognize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRecognize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnRecognize.ForeColor = System.Drawing.Color.White;
        this.btnRecognize.Location = new System.Drawing.Point(362, 347);
        this.btnRecognize.Name = "btnRecognize";
        this.btnRecognize.Size = new System.Drawing.Size(150, 40);
        this.btnRecognize.TabIndex = 2;
        this.btnRecognize.Text = "Tanımla";
        this.btnRecognize.UseVisualStyleBackColor = false;
        this.btnRecognize.Click += new System.EventHandler(this.btnRecognize_Click);
        // 
        // txtResult
        // 
        this.txtResult.BackColor = System.Drawing.Color.White;
        this.txtResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtResult.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtResult.Location = new System.Drawing.Point(532, 41);
        this.txtResult.Multiline = true;
        this.txtResult.Name = "txtResult";
        this.txtResult.ReadOnly = true;
        this.txtResult.Size = new System.Drawing.Size(400, 300);
        this.txtResult.TabIndex = 3;
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.label1.Location = new System.Drawing.Point(12, 19);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(92, 19);
        this.label1.TabIndex = 4;
        this.label1.Text = "Giriş Görseli:";
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.label2.Location = new System.Drawing.Point(532, 19);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(56, 19);
        this.label2.TabIndex = 5;
        this.label2.Text = "Sonuç:";
        // 
        // btnClear
        // 
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Location = new System.Drawing.Point(187, 347);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(150, 40);
        this.btnClear.TabIndex = 6;
        this.btnClear.Text = "Temizle";
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        // 
        // openFileDialog1
        // 
        this.openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*";
        this.openFileDialog1.Title = "Matematiksel İfade İçeren Görsel Seçin";
        // 
        // menuStrip1
        // 
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.işlemlerToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(944, 24);
        this.menuStrip1.TabIndex = 7;
        this.menuStrip1.Text = "menuStrip1";
        // 
        // işlemlerToolStripMenuItem
        // 
        this.işlemlerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.griTonlamaToolStripMenuItem,
            this.bulanıklaştırToolStripMenuItem,
            this.kenarTespitiToolStripMenuItem,
            this.yüzTanımaToolStripMenuItem,
            this.orijinalGösterToolStripMenuItem,
            this.kaydetToolStripMenuItem});
        this.işlemlerToolStripMenuItem.Name = "işlemlerToolStripMenuItem";
        this.işlemlerToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
        this.işlemlerToolStripMenuItem.Text = "İşlemler";
        // 
        // griTonlamaToolStripMenuItem
        // 
        this.griTonlamaToolStripMenuItem.Name = "griTonlamaToolStripMenuItem";
        this.griTonlamaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.griTonlamaToolStripMenuItem.Text = "Gri Tonlama";
        this.griTonlamaToolStripMenuItem.Click += new System.EventHandler(this.griTonlamaToolStripMenuItem_Click);
        // 
        // bulanıklaştırToolStripMenuItem
        // 
        this.bulanıklaştırToolStripMenuItem.Name = "bulanıklaştırToolStripMenuItem";
        this.bulanıklaştırToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.bulanıklaştırToolStripMenuItem.Text = "Bulanıklaştır";
        this.bulanıklaştırToolStripMenuItem.Click += new System.EventHandler(this.bulanıklaştırToolStripMenuItem_Click);
        // 
        // kenarTespitiToolStripMenuItem
        // 
        this.kenarTespitiToolStripMenuItem.Name = "kenarTespitiToolStripMenuItem";
        this.kenarTespitiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kenarTespitiToolStripMenuItem.Text = "Kenar Tespiti";
        this.kenarTespitiToolStripMenuItem.Click += new System.EventHandler(this.kenarTespitiToolStripMenuItem_Click);
        // 
        // yüzTanımaToolStripMenuItem
        // 
        this.yüzTanımaToolStripMenuItem.Name = "yüzTanımaToolStripMenuItem";
        this.yüzTanımaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yüzTanımaToolStripMenuItem.Text = "Yüz Tanıma";
        this.yüzTanımaToolStripMenuItem.Click += new System.EventHandler(this.yüzTanımaToolStripMenuItem_Click);
        // 
        // orijinalGösterToolStripMenuItem
        // 
        this.orijinalGösterToolStripMenuItem.Name = "orijinalGösterToolStripMenuItem";
        this.orijinalGösterToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.orijinalGösterToolStripMenuItem.Text = "Orijinali Göster";
        this.orijinalGösterToolStripMenuItem.Click += new System.EventHandler(this.orijinalGösterToolStripMenuItem_Click);
        // 
        // kaydetToolStripMenuItem
        // 
        this.kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
        this.kaydetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kaydetToolStripMenuItem.Text = "Kaydet";
        this.kaydetToolStripMenuItem.Click += new System.EventHandler(this.kaydetToolStripMenuItem_Click);
        // 
        // saveFileDialog1
        // 
        this.saveFileDialog1.Filter = "JPEG Image|*.jpg|PNG Image|*.png|BMP Image|*.bmp";
        this.saveFileDialog1.Title = "Resmi Kaydet";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(944, 425);
        this.Controls.Add(this.menuStrip1);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.txtResult);
        this.Controls.Add(this.btnRecognize);
        this.Controls.Add(this.btnLoadImage);
        this.Controls.Add(this.pictureBoxInput);
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Matematiksel İfade Tanıma Uygulaması";
        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxInput)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
