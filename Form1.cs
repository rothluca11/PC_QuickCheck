using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PC_QuickCheck
{
    public partial class Form1 : Form
    {
        // Farbpalette
        private static readonly Color FarbeHintergrund = ColorTranslator.FromHtml("#121212");
        private static readonly Color FarbeKarte = ColorTranslator.FromHtml("#1E1E1E");
        private static readonly Color FarbeText = ColorTranslator.FromHtml("#E8E8E8");
        private static readonly Color FarbeNebentext = ColorTranslator.FromHtml("#9AA0A6");
        private static readonly Color FarbeAkzent = ColorTranslator.FromHtml("#3B82F6");
        private static readonly Color FarbeWarnung = ColorTranslator.FromHtml("#EF4444");
        private static readonly Color FarbeBalkenHintergrund = ColorTranslator.FromHtml("#2D2D2D");

        // Unsere Logik-Klassen
        private readonly SystemInfoService systemInfo = new SystemInfoService();
        private readonly DriveInfoService driveService = new DriveInfoService();
        private readonly ReportExporter exporter = new ReportExporter();

        // Elemente der Oberfläche
        private readonly Label lblComputerName = new Label();
        private readonly Label lblWindows = new Label();
        private readonly Label lblStatus = new Label();
        private readonly FlowLayoutPanel pnlLaufwerke = new FlowLayoutPanel();
        private readonly Button btnAktualisieren;
        private readonly Button btnSpeichern;

        public Form1()
        {
            // Fenster
            Text = "PC-QuickCheck";
            ClientSize = new Size(760, 560);
            MinimumSize = new Size(640, 460);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = FarbeHintergrund;
            ForeColor = FarbeText;
            Font = new Font("Segoe UI", 10F);

            // Titel
            var lblTitel = new Label
            {
                Text = "PC-QuickCheck",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = FarbeText,
                AutoSize = true,
                Location = new Point(24, 20)
            };

            // Computer-Karte
            Panel kartePc = ErstelleKarte(24, 70, 712, 84);

            lblComputerName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblComputerName.ForeColor = FarbeText;
            lblComputerName.AutoSize = true;
            lblComputerName.Location = new Point(16, 12);

            lblWindows.Font = new Font("Segoe UI", 9F);
            lblWindows.ForeColor = FarbeNebentext;
            lblWindows.AutoSize = true;
            lblWindows.Location = new Point(16, 48);

            kartePc.Controls.Add(lblComputerName);
            kartePc.Controls.Add(lblWindows);

            // Überschrift Laufwerke
            var lblLaufwerke = new Label
            {
                Text = "Laufwerke",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = FarbeNebentext,
                AutoSize = true,
                Location = new Point(24, 172)
            };

            // Bereich für die Laufwerkskarten
            pnlLaufwerke.Location = new Point(24, 202);
            pnlLaufwerke.Size = new Size(712, 290);
            pnlLaufwerke.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLaufwerke.FlowDirection = FlowDirection.TopDown;
            pnlLaufwerke.WrapContents = false;
            pnlLaufwerke.AutoScroll = true;
            pnlLaufwerke.BackColor = FarbeHintergrund;
            pnlLaufwerke.Resize += (_, _) =>
            {
                foreach (Control karte in pnlLaufwerke.Controls)
                {
                    karte.Width = pnlLaufwerke.ClientSize.Width - 8;
                }
            };

            // Statusanzeige
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = FarbeNebentext;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.Location = new Point(24, 520);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Buttons
            btnAktualisieren = ErstelleButton("Aktualisieren", false);
            btnAktualisieren.Location = new Point(416, 506);
            btnAktualisieren.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAktualisieren.Click += (_, _) => LadeSystemInfos();

            btnSpeichern = ErstelleButton("Bericht speichern", true);
            btnSpeichern.Location = new Point(576, 506);
            btnSpeichern.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSpeichern.Click += (_, _) => SpeichereBericht();

            Controls.Add(lblTitel);
            Controls.Add(kartePc);
            Controls.Add(lblLaufwerke);
            Controls.Add(pnlLaufwerke);
            Controls.Add(lblStatus);
            Controls.Add(btnAktualisieren);
            Controls.Add(btnSpeichern);

            LadeSystemInfos();
        }

        // Holt alle Daten neu und baut die Anzeige auf.
        private void LadeSystemInfos()
        {
            lblComputerName.Text = systemInfo.GetComputerName();
            lblWindows.Text = $"{systemInfo.GetWindowsVersion()} · Build {systemInfo.GetWindowsBuildNumber()}" +
                              $"   |   Benutzer: {Environment.UserName}" +
                              $"   |   {Environment.ProcessorCount} CPU-Kerne";

            pnlLaufwerke.Controls.Clear();
            List<DriveStatus> laufwerke = driveService.GetFixedDrives();

            if (laufwerke.Count == 0)
            {
                var lblLeer = new Label
                {
                    Text = "Keine festen Laufwerke gefunden.",
                    ForeColor = FarbeNebentext,
                    AutoSize = true
                };
                pnlLaufwerke.Controls.Add(lblLeer);
            }

            foreach (DriveStatus laufwerk in laufwerke)
            {
                pnlLaufwerke.Controls.Add(ErstelleLaufwerksKarte(laufwerk));
            }

            lblStatus.Text = $"Letzte Aktualisierung: {DateTime.Now:HH:mm:ss}";
        }

        // Erstellt eine Karte mit Balken für ein Laufwerk.
        private Panel ErstelleLaufwerksKarte(DriveStatus laufwerk)
        {
            Color farbe = laufwerk.HasWarning ? FarbeWarnung : FarbeAkzent;

            var karte = new Panel
            {
                Size = new Size(pnlLaufwerke.ClientSize.Width - 8, 110),
                BackColor = FarbeKarte,
                Margin = new Padding(0, 0, 0, 12)
            };

            var lblBuchstabe = new Label
            {
                Text = laufwerk.DriveLetter,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = FarbeText,
                AutoSize = true,
                Location = new Point(16, 12)
            };

            var lblFrei = new Label
            {
                Text = $"{laufwerk.FreeSpaceGB:F1} GB frei",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = farbe,
                AutoSize = false,
                Size = new Size(220, 28),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(karte.Width - 236, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // Balken: dunkler Hintergrund mit farbiger Füllung für den belegten Anteil
            var balkenHintergrund = new Panel
            {
                Location = new Point(16, 52),
                Size = new Size(karte.Width - 32, 10),
                BackColor = FarbeBalkenHintergrund,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            double anteil = 0;
            if (laufwerke_istGueltig(laufwerk))
            {
                anteil = (double)laufwerk.UsedSpaceBytes / laufwerk.TotalSizeBytes;
            }

            var balkenFuellung = new Panel
            {
                Dock = DockStyle.Left,
                BackColor = farbe,
                Width = (int)(balkenHintergrund.Width * anteil)
            };
            balkenHintergrund.Controls.Add(balkenFuellung);
            balkenHintergrund.Resize += (_, _) =>
            {
                balkenFuellung.Width = (int)(balkenHintergrund.Width * anteil);
            };

            var lblDetails = new Label
            {
                Text = $"{laufwerk.UsedSpaceGB:F1} GB belegt von {laufwerk.TotalSizeGB:F1} GB",
                Font = new Font("Segoe UI", 9F),
                ForeColor = FarbeNebentext,
                AutoSize = true,
                Location = new Point(16, 72)
            };

            karte.Controls.Add(lblBuchstabe);
            karte.Controls.Add(lblFrei);
            karte.Controls.Add(balkenHintergrund);
            karte.Controls.Add(lblDetails);

            if (laufwerk.HasWarning)
            {
                var lblWarnung = new Label
                {
                    Text = $"Warnung: weniger als {DriveStatus.WarningLimitGB} GB frei",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = FarbeWarnung,
                    AutoSize = true,
                    Location = new Point(16, 88)
                };
                karte.Controls.Add(lblWarnung);
            }

            return karte;
        }

        // Verhindert eine Division durch 0.
        private bool laufwerke_istGueltig(DriveStatus laufwerk)
        {
            return laufwerk.TotalSizeBytes > 0;
        }

        // Erstellt eine dunkle Karte (Panel).
        private Panel ErstelleKarte(int x, int y, int breite, int hoehe)
        {
            return new Panel
            {
                Location = new Point(x, y),
                Size = new Size(breite, hoehe),
                BackColor = FarbeKarte,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
        }

        // Erstellt einen flachen Button im modernen Stil.
        private Button ErstelleButton(string text, bool hauptButton)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(160, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = hauptButton ? FarbeAkzent : FarbeKarte,
                ForeColor = FarbeText,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        // Bericht speichern (über unseren ReportExporter mit Speichern-Dialog)
        private void SpeichereBericht()
        {
            string berichtText = exporter.CreateReportText(systemInfo, driveService.GetFixedDrives());
            bool gespeichert = exporter.ExportReport(berichtText, out string fehler);

            if (gespeichert)
            {
                lblStatus.Text = "Bericht gespeichert.";
            }
            else if (fehler != "")
            {
                MessageBox.Show("Der Bericht konnte nicht gespeichert werden:\n" + fehler,
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Ist fehler leer, hat der Benutzer nur auf Abbrechen geklickt.
        }
    }
}