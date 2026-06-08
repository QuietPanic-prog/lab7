namespace StringCompressorGUI;

partial class Form1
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.tabControl1 = new System.Windows.Forms.TabControl();
        this.tabPageQuick = new System.Windows.Forms.TabPage();
        this.tabPageArchive = new System.Windows.Forms.TabPage();
        
        // Tab 1 controls
        this.txtQuickInput = new System.Windows.Forms.TextBox();
        this.txtQuickOutput = new System.Windows.Forms.TextBox();
        this.btnQuickCompress = new System.Windows.Forms.Button();
        this.btnQuickDecompress = new System.Windows.Forms.Button();
        this.lblQuickInput = new System.Windows.Forms.Label();
        this.lblQuickOutput = new System.Windows.Forms.Label();
        this.lblQuickStats = new System.Windows.Forms.Label();

        // Tab 2 controls
        this.lstArchiveDocs = new System.Windows.Forms.ListBox();
        this.lblArchiveStats = new System.Windows.Forms.Label();
        this.grpAddDoc = new System.Windows.Forms.GroupBox();
        this.txtDocName = new System.Windows.Forms.TextBox();
        this.txtDocContent = new System.Windows.Forms.TextBox();
        this.btnDocAdd = new System.Windows.Forms.Button();
        this.lblDocName = new System.Windows.Forms.Label();
        this.lblDocContent = new System.Windows.Forms.Label();
        this.grpExtract = new System.Windows.Forms.GroupBox();
        this.btnDocExtract = new System.Windows.Forms.Button();
        this.btnDocRemove = new System.Windows.Forms.Button();
        this.txtDocExtracted = new System.Windows.Forms.TextBox();
        this.lblDocExtracted = new System.Windows.Forms.Label();

        this.tabControl1.SuspendLayout();
        this.tabPageQuick.SuspendLayout();
        this.tabPageArchive.SuspendLayout();
        this.grpAddDoc.SuspendLayout();
        this.grpExtract.SuspendLayout();
        this.SuspendLayout();

        // tabControl1
        this.tabControl1.Controls.Add(this.tabPageQuick);
        this.tabControl1.Controls.Add(this.tabPageArchive);
        this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl1.Location = new System.Drawing.Point(0, 0);
        this.tabControl1.Name = "tabControl1";
        this.tabControl1.SelectedIndex = 0;
        this.tabControl1.Size = new System.Drawing.Size(784, 461);
        this.tabControl1.TabIndex = 0;

        // tabPageQuick
        this.tabPageQuick.Controls.Add(this.lblQuickStats);
        this.tabPageQuick.Controls.Add(this.lblQuickOutput);
        this.tabPageQuick.Controls.Add(this.lblQuickInput);
        this.tabPageQuick.Controls.Add(this.btnQuickDecompress);
        this.tabPageQuick.Controls.Add(this.btnQuickCompress);
        this.tabPageQuick.Controls.Add(this.txtQuickOutput);
        this.tabPageQuick.Controls.Add(this.txtQuickInput);
        this.tabPageQuick.Location = new System.Drawing.Point(4, 24);
        this.tabPageQuick.Name = "tabPageQuick";
        this.tabPageQuick.Padding = new System.Windows.Forms.Padding(10);
        this.tabPageQuick.Size = new System.Drawing.Size(776, 433);
        this.tabPageQuick.TabIndex = 0;
        this.tabPageQuick.Text = "Быстрое сжатие / распаковка";
        this.tabPageQuick.UseVisualStyleBackColor = true;

        // txtQuickInput
        this.txtQuickInput.Location = new System.Drawing.Point(13, 33);
        this.txtQuickInput.Multiline = true;
        this.txtQuickInput.Name = "txtQuickInput";
        this.txtQuickInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtQuickInput.Size = new System.Drawing.Size(750, 140);
        this.txtQuickInput.TabIndex = 0;

        // txtQuickOutput
        this.txtQuickOutput.Location = new System.Drawing.Point(13, 237);
        this.txtQuickOutput.Multiline = true;
        this.txtQuickOutput.Name = "txtQuickOutput";
        this.txtQuickOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtQuickOutput.Size = new System.Drawing.Size(750, 140);
        this.txtQuickOutput.TabIndex = 1;

        // btnQuickCompress
        this.btnQuickCompress.Location = new System.Drawing.Point(13, 182);
        this.btnQuickCompress.Name = "btnQuickCompress";
        this.btnQuickCompress.Size = new System.Drawing.Size(150, 30);
        this.btnQuickCompress.TabIndex = 2;
        this.btnQuickCompress.Text = "Сжать ⬇️";
        this.btnQuickCompress.UseVisualStyleBackColor = true;
        this.btnQuickCompress.Click += new System.EventHandler(this.btnQuickCompress_Click);

        // btnQuickDecompress
        this.btnQuickDecompress.Location = new System.Drawing.Point(180, 182);
        this.btnQuickDecompress.Name = "btnQuickDecompress";
        this.btnQuickDecompress.Size = new System.Drawing.Size(150, 30);
        this.btnQuickDecompress.TabIndex = 3;
        this.btnQuickDecompress.Text = "Распаковать ⬆️";
        this.btnQuickDecompress.UseVisualStyleBackColor = true;
        this.btnQuickDecompress.Click += new System.EventHandler(this.btnQuickDecompress_Click);

        // lblQuickInput
        this.lblQuickInput.AutoSize = true;
        this.lblQuickInput.Location = new System.Drawing.Point(13, 12);
        this.lblQuickInput.Name = "lblQuickInput";
        this.lblQuickInput.Size = new System.Drawing.Size(95, 15);
        this.lblQuickInput.TabIndex = 4;
        this.lblQuickInput.Text = "Исходный текст:";

        // lblQuickOutput
        this.lblQuickOutput.AutoSize = true;
        this.lblQuickOutput.Location = new System.Drawing.Point(13, 219);
        this.lblQuickOutput.Name = "lblQuickOutput";
        this.lblQuickOutput.Size = new System.Drawing.Size(117, 15);
        this.lblQuickOutput.TabIndex = 5;
        this.lblQuickOutput.Text = "Результат:";

        // lblQuickStats
        this.lblQuickStats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblQuickStats.ForeColor = System.Drawing.Color.DarkSlateGray;
        this.lblQuickStats.Location = new System.Drawing.Point(13, 385);
        this.lblQuickStats.Name = "lblQuickStats";
        this.lblQuickStats.Size = new System.Drawing.Size(750, 23);
        this.lblQuickStats.TabIndex = 6;
        this.lblQuickStats.Text = "Исходная длина: 0 | Сжатая длина: 0 | Коэффициент сжатия: 0.0%";

        // tabPageArchive
        this.tabPageArchive.Controls.Add(this.grpExtract);
        this.tabPageArchive.Controls.Add(this.grpAddDoc);
        this.tabPageArchive.Controls.Add(this.lblArchiveStats);
        this.tabPageArchive.Controls.Add(this.lstArchiveDocs);
        this.tabPageArchive.Location = new System.Drawing.Point(4, 24);
        this.tabPageArchive.Name = "tabPageArchive";
        this.tabPageArchive.Padding = new System.Windows.Forms.Padding(10);
        this.tabPageArchive.Size = new System.Drawing.Size(776, 433);
        this.tabPageArchive.TabIndex = 1;
        this.tabPageArchive.Text = "Менеджер архива";
        this.tabPageArchive.UseVisualStyleBackColor = true;

        // lstArchiveDocs
        this.lstArchiveDocs.FormattingEnabled = true;
        this.lstArchiveDocs.ItemHeight = 15;
        this.lstArchiveDocs.Location = new System.Drawing.Point(13, 34);
        this.lstArchiveDocs.Name = "lstArchiveDocs";
        this.lstArchiveDocs.Size = new System.Drawing.Size(260, 319);
        this.lstArchiveDocs.TabIndex = 0;

        // lblArchiveStats
        this.lblArchiveStats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblArchiveStats.ForeColor = System.Drawing.Color.DarkSlateGray;
        this.lblArchiveStats.Location = new System.Drawing.Point(13, 365);
        this.lblArchiveStats.Name = "lblArchiveStats";
        this.lblArchiveStats.Size = new System.Drawing.Size(260, 58);
        this.lblArchiveStats.TabIndex = 1;
        this.lblArchiveStats.Text = "Документов в архиве: 0\r\nСредний коэф. сжатия: 0.0%";

        // grpAddDoc
        this.grpAddDoc.Controls.Add(this.lblDocContent);
        this.grpAddDoc.Controls.Add(this.lblDocName);
        this.grpAddDoc.Controls.Add(this.btnDocAdd);
        this.grpAddDoc.Controls.Add(this.txtDocContent);
        this.grpAddDoc.Controls.Add(this.txtDocName);
        this.grpAddDoc.Location = new System.Drawing.Point(290, 24);
        this.grpAddDoc.Name = "grpAddDoc";
        this.grpAddDoc.Size = new System.Drawing.Size(473, 190);
        this.grpAddDoc.TabIndex = 2;
        this.grpAddDoc.TabStop = false;
        this.grpAddDoc.Text = "Добавление документа";

        // txtDocName
        this.txtDocName.Location = new System.Drawing.Point(110, 22);
        this.txtDocName.Name = "txtDocName";
        this.txtDocName.Size = new System.Drawing.Size(347, 23);
        this.txtDocName.TabIndex = 0;

        // txtDocContent
        this.txtDocContent.Location = new System.Drawing.Point(110, 56);
        this.txtDocContent.Multiline = true;
        this.txtDocContent.Name = "txtDocContent";
        this.txtDocContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDocContent.Size = new System.Drawing.Size(347, 85);
        this.txtDocContent.TabIndex = 1;

        // btnDocAdd
        this.btnDocAdd.Location = new System.Drawing.Point(110, 150);
        this.btnDocAdd.Name = "btnDocAdd";
        this.btnDocAdd.Size = new System.Drawing.Size(150, 30);
        this.btnDocAdd.TabIndex = 2;
        this.btnDocAdd.Text = "Добавить ➕";
        this.btnDocAdd.UseVisualStyleBackColor = true;
        this.btnDocAdd.Click += new System.EventHandler(this.btnDocAdd_Click);

        // lblDocName
        this.lblDocName.AutoSize = true;
        this.lblDocName.Location = new System.Drawing.Point(15, 25);
        this.lblDocName.Name = "lblDocName";
        this.lblDocName.Size = new System.Drawing.Size(69, 15);
        this.lblDocName.TabIndex = 3;
        this.lblDocName.Text = "Имя файла:";

        // lblDocContent
        this.lblDocContent.AutoSize = true;
        this.lblDocContent.Location = new System.Drawing.Point(15, 59);
        this.lblDocContent.Name = "lblDocContent";
        this.lblDocContent.Size = new System.Drawing.Size(84, 15);
        this.lblDocContent.TabIndex = 4;
        this.lblDocContent.Text = "Содержимое:";

        // grpExtract
        this.grpExtract.Controls.Add(this.lblDocExtracted);
        this.grpExtract.Controls.Add(this.txtDocExtracted);
        this.grpExtract.Controls.Add(this.btnDocRemove);
        this.grpExtract.Controls.Add(this.btnDocExtract);
        this.grpExtract.Location = new System.Drawing.Point(290, 220);
        this.grpExtract.Name = "grpExtract";
        this.grpExtract.Size = new System.Drawing.Size(473, 203);
        this.grpExtract.TabIndex = 3;
        this.grpExtract.TabStop = false;
        this.grpExtract.Text = "Работа с архивом";

        // btnDocExtract
        this.btnDocExtract.Location = new System.Drawing.Point(15, 22);
        this.btnDocExtract.Name = "btnDocExtract";
        this.btnDocExtract.Size = new System.Drawing.Size(150, 30);
        this.btnDocExtract.TabIndex = 0;
        this.btnDocExtract.Text = "Извлечь выбранный";
        this.btnDocExtract.UseVisualStyleBackColor = true;
        this.btnDocExtract.Click += new System.EventHandler(this.btnDocExtract_Click);

        // btnDocRemove
        this.btnDocRemove.Location = new System.Drawing.Point(180, 22);
        this.btnDocRemove.Name = "btnDocRemove";
        this.btnDocRemove.Size = new System.Drawing.Size(150, 30);
        this.btnDocRemove.TabIndex = 1;
        this.btnDocRemove.Text = "Удалить выбранный ❌";
        this.btnDocRemove.UseVisualStyleBackColor = true;
        this.btnDocRemove.Click += new System.EventHandler(this.btnDocRemove_Click);

        // txtDocExtracted
        this.txtDocExtracted.Location = new System.Drawing.Point(15, 87);
        this.txtDocExtracted.Multiline = true;
        this.txtDocExtracted.Name = "txtDocExtracted";
        this.txtDocExtracted.ReadOnly = true;
        this.txtDocExtracted.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDocExtracted.Size = new System.Drawing.Size(442, 100);
        this.txtDocExtracted.TabIndex = 2;

        // lblDocExtracted
        this.lblDocExtracted.AutoSize = true;
        this.lblDocExtracted.Location = new System.Drawing.Point(15, 66);
        this.lblDocExtracted.Name = "lblDocExtracted";
        this.lblDocExtracted.Size = new System.Drawing.Size(127, 15);
        this.lblDocExtracted.TabIndex = 3;
        this.lblDocExtracted.Text = "Распакованный текст:";

        // Form1
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(784, 461);
        this.Controls.Add(this.tabControl1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "String Compressor & Archive Manager (ЛР №7)";
        this.tabControl1.ResumeLayout(false);
        this.tabPageQuick.ResumeLayout(false);
        this.tabPageQuick.PerformLayout();
        this.tabPageArchive.ResumeLayout(false);
        this.grpAddDoc.ResumeLayout(false);
        this.grpAddDoc.PerformLayout();
        this.grpExtract.ResumeLayout(false);
        this.grpExtract.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPageQuick;
    private System.Windows.Forms.TabPage tabPageArchive;
    private System.Windows.Forms.TextBox txtQuickInput;
    private System.Windows.Forms.TextBox txtQuickOutput;
    private System.Windows.Forms.Button btnQuickCompress;
    private System.Windows.Forms.Button btnQuickDecompress;
    private System.Windows.Forms.Label lblQuickInput;
    private System.Windows.Forms.Label lblQuickOutput;
    private System.Windows.Forms.Label lblQuickStats;
    private System.Windows.Forms.ListBox lstArchiveDocs;
    private System.Windows.Forms.Label lblArchiveStats;
    private System.Windows.Forms.GroupBox grpAddDoc;
    private System.Windows.Forms.TextBox txtDocName;
    private System.Windows.Forms.TextBox txtDocContent;
    private System.Windows.Forms.Button btnDocAdd;
    private System.Windows.Forms.Label lblDocName;
    private System.Windows.Forms.Label lblDocContent;
    private System.Windows.Forms.GroupBox grpExtract;
    private System.Windows.Forms.Button btnDocExtract;
    private System.Windows.Forms.Button btnDocRemove;
    private System.Windows.Forms.TextBox txtDocExtracted;
    private System.Windows.Forms.Label lblDocExtracted;
}
