namespace NotepadApp
{
    partial class AnaForm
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

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            dosyaMenu = new ToolStripMenuItem();
            yeniNotMenu = new ToolStripMenuItem();
            kaydetMenu = new ToolStripMenuItem();
            silMenu = new ToolStripMenuItem();
            ayirici1 = new ToolStripSeparator();
            disaAktarMenu = new ToolStripMenuItem();
            ayirici2 = new ToolStripSeparator();
            yukleMenu = new ToolStripMenuItem();
            farkliKaydetMenu = new ToolStripMenuItem();
            ayirici3 = new ToolStripSeparator();
            cikisMenu = new ToolStripMenuItem();
            bicimMenu = new ToolStripMenuItem();
            kalinMenu = new ToolStripMenuItem();
            italikMenu = new ToolStripMenuItem();
            altiCiziliMenu = new ToolStripMenuItem();
            yardimMenu = new ToolStripMenuItem();
            hakkindaMenu = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            durumLabel = new ToolStripStatusLabel();
            notSayisiLabel = new ToolStripStatusLabel();
            splitContainer = new SplitContainer();
            solTablo = new TableLayoutPanel();
            aramaTextBox = new TextBox();
            kategoriFiltreComboBox = new ComboBox();
            notlarListBox = new ListBox();
            sagTablo = new TableLayoutPanel();
            baslikLabel = new Label();
            baslikTextBox = new TextBox();
            kategoriLabel = new Label();
            kategoriComboBox = new ComboBox();
            icerikRichTextBox = new RichTextBox();
            tarihLabel = new Label();
            butonPaneli = new FlowLayoutPanel();
            yeniButton = new Button();
            kaydetButton = new Button();
            silButton = new Button();
            disaAktarButton = new Button();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            solTablo.SuspendLayout();
            sagTablo.SuspendLayout();
            butonPaneli.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip
            //
            menuStrip.Items.AddRange(new ToolStripItem[] { dosyaMenu, bicimMenu, yardimMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(984, 24);
            menuStrip.TabIndex = 0;
            //
            // dosyaMenu
            //
            dosyaMenu.DropDownItems.AddRange(new ToolStripItem[] { yeniNotMenu, kaydetMenu, silMenu, ayirici1, disaAktarMenu, ayirici2, yukleMenu, farkliKaydetMenu, ayirici3, cikisMenu });
            dosyaMenu.Name = "dosyaMenu";
            dosyaMenu.Text = "&Dosya";
            //
            // yeniNotMenu
            //
            yeniNotMenu.Name = "yeniNotMenu";
            yeniNotMenu.ShortcutKeys = Keys.Control | Keys.N;
            yeniNotMenu.Text = "&Yeni Not";
            yeniNotMenu.Click += YeniNot_Click;
            //
            // kaydetMenu
            //
            kaydetMenu.Name = "kaydetMenu";
            kaydetMenu.ShortcutKeys = Keys.Control | Keys.S;
            kaydetMenu.Text = "Notu &Kaydet";
            kaydetMenu.Click += Kaydet_Click;
            //
            // silMenu
            //
            silMenu.Name = "silMenu";
            silMenu.ShortcutKeys = Keys.Control | Keys.D;
            silMenu.Text = "Notu &Sil";
            silMenu.Click += Sil_Click;
            //
            // disaAktarMenu
            //
            disaAktarMenu.Name = "disaAktarMenu";
            disaAktarMenu.ShortcutKeys = Keys.Control | Keys.E;
            disaAktarMenu.Text = "Notu .txt Olarak &Dışa Aktar...";
            disaAktarMenu.Click += DisaAktar_Click;
            //
            // yukleMenu
            //
            yukleMenu.Name = "yukleMenu";
            yukleMenu.ShortcutKeys = Keys.Control | Keys.O;
            yukleMenu.Text = "Not Dosyası &Aç (JSON)...";
            yukleMenu.Click += Yukle_Click;
            //
            // farkliKaydetMenu
            //
            farkliKaydetMenu.Name = "farkliKaydetMenu";
            farkliKaydetMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            farkliKaydetMenu.Text = "Not Dosyasını &Farklı Kaydet (JSON)...";
            farkliKaydetMenu.Click += FarkliKaydet_Click;
            //
            // cikisMenu
            //
            cikisMenu.Name = "cikisMenu";
            cikisMenu.Text = "Çı&kış";
            cikisMenu.Click += Cikis_Click;
            //
            // bicimMenu
            //
            bicimMenu.DropDownItems.AddRange(new ToolStripItem[] { kalinMenu, italikMenu, altiCiziliMenu });
            bicimMenu.Name = "bicimMenu";
            bicimMenu.Text = "&Biçim";
            //
            // kalinMenu
            //
            kalinMenu.Name = "kalinMenu";
            kalinMenu.ShortcutKeys = Keys.Control | Keys.B;
            kalinMenu.Text = "Kalın";
            kalinMenu.Click += Kalin_Click;
            //
            // italikMenu
            //
            italikMenu.Name = "italikMenu";
            italikMenu.ShortcutKeys = Keys.Control | Keys.I;
            italikMenu.Text = "İtalik";
            italikMenu.Click += Italik_Click;
            //
            // altiCiziliMenu
            //
            altiCiziliMenu.Name = "altiCiziliMenu";
            altiCiziliMenu.ShortcutKeys = Keys.Control | Keys.U;
            altiCiziliMenu.Text = "Altı Çizili";
            altiCiziliMenu.Click += AltiCizili_Click;
            //
            // yardimMenu
            //
            yardimMenu.DropDownItems.AddRange(new ToolStripItem[] { hakkindaMenu });
            yardimMenu.Name = "yardimMenu";
            yardimMenu.Text = "&Yardım";
            //
            // hakkindaMenu
            //
            hakkindaMenu.Name = "hakkindaMenu";
            hakkindaMenu.Text = "Hakkında";
            hakkindaMenu.Click += Hakkinda_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { durumLabel, notSayisiLabel });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(984, 22);
            statusStrip.TabIndex = 2;
            //
            // durumLabel
            //
            durumLabel.Name = "durumLabel";
            durumLabel.Spring = true;
            durumLabel.Text = "Hazır";
            durumLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // notSayisiLabel
            //
            notSayisiLabel.Name = "notSayisiLabel";
            notSayisiLabel.Text = "0 not";
            //
            // splitContainer
            //
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 24);
            splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            splitContainer.Panel1.Controls.Add(solTablo);
            splitContainer.Panel1MinSize = 220;
            //
            // splitContainer.Panel2
            //
            splitContainer.Panel2.Controls.Add(sagTablo);
            splitContainer.Size = new Size(984, 615);
            splitContainer.SplitterDistance = 320;
            splitContainer.TabIndex = 1;
            //
            // solTablo
            //
            solTablo.ColumnCount = 1;
            solTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            solTablo.Controls.Add(aramaTextBox, 0, 0);
            solTablo.Controls.Add(kategoriFiltreComboBox, 0, 1);
            solTablo.Controls.Add(notlarListBox, 0, 2);
            solTablo.Dock = DockStyle.Fill;
            solTablo.Location = new Point(0, 0);
            solTablo.Name = "solTablo";
            solTablo.Padding = new Padding(6);
            solTablo.RowCount = 3;
            solTablo.RowStyles.Add(new RowStyle());
            solTablo.RowStyles.Add(new RowStyle());
            solTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            solTablo.Size = new Size(320, 615);
            solTablo.TabIndex = 0;
            //
            // aramaTextBox
            //
            aramaTextBox.Dock = DockStyle.Fill;
            aramaTextBox.Name = "aramaTextBox";
            aramaTextBox.PlaceholderText = "🔍 Başlık, içerik veya kategoride ara...";
            aramaTextBox.TabIndex = 0;
            aramaTextBox.TextChanged += Filtre_Degisti;
            //
            // kategoriFiltreComboBox
            //
            kategoriFiltreComboBox.Dock = DockStyle.Fill;
            kategoriFiltreComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            kategoriFiltreComboBox.Name = "kategoriFiltreComboBox";
            kategoriFiltreComboBox.TabIndex = 1;
            kategoriFiltreComboBox.SelectedIndexChanged += Filtre_Degisti;
            //
            // notlarListBox
            //
            notlarListBox.Dock = DockStyle.Fill;
            notlarListBox.IntegralHeight = false;
            notlarListBox.ItemHeight = 15;
            notlarListBox.Name = "notlarListBox";
            notlarListBox.TabIndex = 2;
            notlarListBox.SelectedIndexChanged += NotlarListBox_SelectedIndexChanged;
            //
            // sagTablo
            //
            sagTablo.ColumnCount = 2;
            sagTablo.ColumnStyles.Add(new ColumnStyle());
            sagTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sagTablo.Controls.Add(baslikLabel, 0, 0);
            sagTablo.Controls.Add(baslikTextBox, 1, 0);
            sagTablo.Controls.Add(kategoriLabel, 0, 1);
            sagTablo.Controls.Add(kategoriComboBox, 1, 1);
            sagTablo.Controls.Add(icerikRichTextBox, 0, 2);
            sagTablo.Controls.Add(tarihLabel, 0, 3);
            sagTablo.Controls.Add(butonPaneli, 0, 4);
            sagTablo.SetColumnSpan(icerikRichTextBox, 2);
            sagTablo.SetColumnSpan(tarihLabel, 2);
            sagTablo.SetColumnSpan(butonPaneli, 2);
            sagTablo.Dock = DockStyle.Fill;
            sagTablo.Location = new Point(0, 0);
            sagTablo.Name = "sagTablo";
            sagTablo.Padding = new Padding(6);
            sagTablo.RowCount = 5;
            sagTablo.RowStyles.Add(new RowStyle());
            sagTablo.RowStyles.Add(new RowStyle());
            sagTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sagTablo.RowStyles.Add(new RowStyle());
            sagTablo.RowStyles.Add(new RowStyle());
            sagTablo.Size = new Size(660, 615);
            sagTablo.TabIndex = 0;
            //
            // baslikLabel
            //
            baslikLabel.Anchor = AnchorStyles.Left;
            baslikLabel.AutoSize = true;
            baslikLabel.Name = "baslikLabel";
            baslikLabel.Text = "Başlık:";
            //
            // baslikTextBox
            //
            baslikTextBox.Dock = DockStyle.Fill;
            baslikTextBox.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            baslikTextBox.MaxLength = 200;
            baslikTextBox.Name = "baslikTextBox";
            baslikTextBox.PlaceholderText = "Not başlığı";
            baslikTextBox.TabIndex = 0;
            baslikTextBox.TextChanged += Editor_Degisti;
            //
            // kategoriLabel
            //
            kategoriLabel.Anchor = AnchorStyles.Left;
            kategoriLabel.AutoSize = true;
            kategoriLabel.Name = "kategoriLabel";
            kategoriLabel.Text = "Kategori:";
            //
            // kategoriComboBox
            //
            kategoriComboBox.Dock = DockStyle.Fill;
            kategoriComboBox.Name = "kategoriComboBox";
            kategoriComboBox.TabIndex = 1;
            kategoriComboBox.TextChanged += Editor_Degisti;
            //
            // icerikRichTextBox
            //
            icerikRichTextBox.AcceptsTab = true;
            icerikRichTextBox.Dock = DockStyle.Fill;
            icerikRichTextBox.Font = new Font("Segoe UI", 11F);
            icerikRichTextBox.Name = "icerikRichTextBox";
            icerikRichTextBox.TabIndex = 2;
            icerikRichTextBox.Text = "";
            icerikRichTextBox.TextChanged += Editor_Degisti;
            //
            // tarihLabel
            //
            tarihLabel.AutoSize = true;
            tarihLabel.ForeColor = SystemColors.GrayText;
            tarihLabel.Margin = new Padding(3, 6, 3, 3);
            tarihLabel.Name = "tarihLabel";
            tarihLabel.Text = "Yeni not";
            //
            // butonPaneli
            //
            butonPaneli.AutoSize = true;
            butonPaneli.Controls.Add(yeniButton);
            butonPaneli.Controls.Add(kaydetButton);
            butonPaneli.Controls.Add(silButton);
            butonPaneli.Controls.Add(disaAktarButton);
            butonPaneli.Dock = DockStyle.Fill;
            butonPaneli.Name = "butonPaneli";
            butonPaneli.TabIndex = 3;
            //
            // yeniButton
            //
            yeniButton.AutoSize = true;
            yeniButton.Name = "yeniButton";
            yeniButton.Padding = new Padding(8, 2, 8, 2);
            yeniButton.TabIndex = 0;
            yeniButton.Text = "Yeni Not";
            yeniButton.Click += YeniNot_Click;
            //
            // kaydetButton
            //
            kaydetButton.AutoSize = true;
            kaydetButton.Name = "kaydetButton";
            kaydetButton.Padding = new Padding(8, 2, 8, 2);
            kaydetButton.TabIndex = 1;
            kaydetButton.Text = "Kaydet";
            kaydetButton.Click += Kaydet_Click;
            //
            // silButton
            //
            silButton.AutoSize = true;
            silButton.Name = "silButton";
            silButton.Padding = new Padding(8, 2, 8, 2);
            silButton.TabIndex = 2;
            silButton.Text = "Sil";
            silButton.Click += Sil_Click;
            //
            // disaAktarButton
            //
            disaAktarButton.AutoSize = true;
            disaAktarButton.Name = "disaAktarButton";
            disaAktarButton.Padding = new Padding(8, 2, 8, 2);
            disaAktarButton.TabIndex = 3;
            disaAktarButton.Text = ".txt Dışa Aktar";
            disaAktarButton.Click += DisaAktar_Click;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(splitContainer);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(700, 450);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            solTablo.ResumeLayout(false);
            solTablo.PerformLayout();
            sagTablo.ResumeLayout(false);
            sagTablo.PerformLayout();
            butonPaneli.ResumeLayout(false);
            butonPaneli.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem dosyaMenu;
        private ToolStripMenuItem yeniNotMenu;
        private ToolStripMenuItem kaydetMenu;
        private ToolStripMenuItem silMenu;
        private ToolStripSeparator ayirici1;
        private ToolStripMenuItem disaAktarMenu;
        private ToolStripSeparator ayirici2;
        private ToolStripMenuItem yukleMenu;
        private ToolStripMenuItem farkliKaydetMenu;
        private ToolStripSeparator ayirici3;
        private ToolStripMenuItem cikisMenu;
        private ToolStripMenuItem bicimMenu;
        private ToolStripMenuItem kalinMenu;
        private ToolStripMenuItem italikMenu;
        private ToolStripMenuItem altiCiziliMenu;
        private ToolStripMenuItem yardimMenu;
        private ToolStripMenuItem hakkindaMenu;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel durumLabel;
        private ToolStripStatusLabel notSayisiLabel;
        private SplitContainer splitContainer;
        private TableLayoutPanel solTablo;
        private TextBox aramaTextBox;
        private ComboBox kategoriFiltreComboBox;
        private ListBox notlarListBox;
        private TableLayoutPanel sagTablo;
        private Label baslikLabel;
        private TextBox baslikTextBox;
        private Label kategoriLabel;
        private ComboBox kategoriComboBox;
        private RichTextBox icerikRichTextBox;
        private Label tarihLabel;
        private FlowLayoutPanel butonPaneli;
        private Button yeniButton;
        private Button kaydetButton;
        private Button silButton;
        private Button disaAktarButton;
    }
}
