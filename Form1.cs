using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PC_QuickCheck
{
    public partial class Form1 : Form
    {
        // Farbpalette (zentral, damit man sie leicht ändern kann)
        private static readonly Color FarbeHintergrund = ColorTranslator.FromHtml("#121212");
        private static readonly Color FarbeKarte = ColorTranslator.FromHtml("#1E1E1E");
        private static readonly Color FarbeText = ColorTranslator.FromHtml("#E8E8E8");
        private static readonly Color FarbeNebentext = ColorTranslator.FromHtml("#9AA0A6");
        private static readonly Color FarbeAkzent = ColorTranslator.FromHtml("#3B82F6");
        private static readonly Color FarbeWarnung = ColorTranslator.FromHtml("#EF4444");
        private readonly Button btnAktualisieren;
        private readonly Button btnSpeichern;
        private readonly TextBox txtAusgabe;
        private readonly Label lblComputerName = new Label();
        private readonly Label lblWindows = new Label();
        private readonly SystemInfoService systemInfo = new SystemInfoService();
        private readonly DriveInfoService driveService = new DriveInfoService();
        private readonly ReportExporter exporter = new ReportExporter();

        public Form1()
        {
            // Fenster
            Text = "PC-QuickCheck";
            ClientSize = new Size(760, 520);
            MinimumSize = new Size(640, 420);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = FarbeHintergrund;
            ForeColor = FarbeText;
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(24);


            // Titel
            var lblTitel = new Label
            {
                Text = "PC-QuickCheck",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = FarbeText,
                AutoSize = true,
                Location = new Point(24, 20)
            };    // <-- HIER ENDET DER TITEL-BLOCK

            // Computer-Karte
            Panel kartePc = ErstelleKarte(24, 70, 712, 80);

            lblComputerName.Text = "";
            lblComputerName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblComputerName.ForeColor = FarbeText;
            lblComputerName.AutoSize = true;
            lblComputerName.Location = new Point(16, 12);

            lblWindows.Text = "";
            lblWindows.Font = new Font("Segoe UI", 9F);
            lblWindows.ForeColor = FarbeNebentext;
            lblWindows.AutoSize = true;
            lblWindows.Location = new Point(16, 46);

            kartePc.Controls.Add(lblComputerName);
            kartePc.Controls.Add(lblWindows);

           

                    // Textfeld (vorläufig, wird in den nächsten Schritten durch Karten ersetzt)
                    txtAusgabe = new TextBox
                    {
                        Location = new Point(24, 166),
                        Size = new Size(712, 250),
                        Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                        Multiline = true,
                        ScrollBars = ScrollBars.Vertical,
                        ReadOnly = true,
                        BorderStyle = BorderStyle.None,
                        BackColor = FarbeKarte,
                        ForeColor = FarbeText,
                        Font = new Font("Consolas", 10F)
                    };

            // Buttons
            btnAktualisieren = ErstelleButton("Aktualisieren", false);
            btnAktualisieren.Location = new Point(436, 440);
            btnAktualisieren.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAktualisieren.Click += (_, _) => LadeSystemInfos();

            btnSpeichern = ErstelleButton("Bericht speichern", true);
            btnSpeichern.Location = new Point(586, 440);
            btnSpeichern.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSpeichern.Click += (_, _) => SpeichereBericht();

            Controls.Add(lblTitel);
            Controls.Add(txtAusgabe);
            Controls.Add(btnAktualisieren);
            Controls.Add(btnSpeichern); }

            private void LadeSystemInfos()
        {
            lblComputerName.Text = systemInfo.GetComputerName();
            lblWindows.Text = $"{systemInfo.GetWindowsVersion()} · Build {systemInfo.GetWindowsBuildNumber()}";
            txtAusgabe.Text = HoleSystemText();
        }
        // Erstellt einen flachen Button im modernen Stil.
        // hauptButton = true: blau gefüllt. false: dunkle Karte.
        private Button ErstelleButton(string text, bool hauptButton)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = hauptButton ? FarbeAkzent : FarbeKarte,
                ForeColor = FarbeText,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }
        // Erstellt eine dunkle Karte (Panel) mit Innenabstand.
        private Panel ErstelleKarte(int x, int y, int breite, int hoehe)
        {
            return new Panel
            {
                Location = new Point(x, y),
                Size = new Size(breite, hoehe),
                BackColor = FarbeKarte,
                Padding = new Padding(16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
        }

        private string HoleSystemText()
        {
            var sb = new StringBuilder();
            var warnungen = new List<string>();

            sb.AppendLine("=== COMPUTERINFORMATIONEN ===");
            sb.AppendLine($"Computername: {systemInfo.GetComputerName()}");
            sb.AppendLine($"Windows: {systemInfo.GetWindowsVersion()} (Build {systemInfo.GetWindowsBuildNumber()})");
            sb.AppendLine($"Benutzer: {Environment.UserName}");
            sb.AppendLine($"CPU-Kerne: {Environment.ProcessorCount}");
            sb.AppendLine($"Laufzeit: {TimeSpan.FromMilliseconds(Environment.TickCount64):dd\\.hh\\:mm}");
            sb.AppendLine();

            sb.AppendLine("=== LAUFWERKE ===");
            List<DriveStatus> laufwerke = driveService.GetFixedDrives();

            if (laufwerke.Count == 0)
            {
                sb.AppendLine("Keine festen Laufwerke gefunden.");
            }

            foreach (DriveStatus d in laufwerke)
            {
                sb.AppendLine($"{d.DriveLetter} -> {d.FreeSpaceGB:F1} GB frei von {d.TotalSizeGB:F1} GB (belegt: {d.UsedSpaceGB:F1} GB)");

                if (d.HasWarning)
                {
                    warnungen.Add($"Weniger als {DriveStatus.WarningLimitGB} GB frei auf {d.DriveLetter} ({d.FreeSpaceGB:F1} GB)");
                }
            }
            sb.AppendLine();

            sb.AppendLine("=== WARNUNGEN ===");
            if (warnungen.Count == 0)
            {
                sb.AppendLine("Keine Warnungen.");
            }
            else
            {
                foreach (string w in warnungen)
                {
                    sb.AppendLine("WARNUNG: " + w);
                }
            }

            return sb.ToString();
        }

        private void SpeichereBericht()
        {
            string berichtText = exporter.CreateReportText(systemInfo, driveService.GetFixedDrives());

            bool gespeichert = exporter.ExportReport(berichtText, out string fehler);

            if (gespeichert)
            {
                MessageBox.Show("Der Bericht wurde gespeichert.", "Bericht gespeichert");
            }
            else if (fehler != "")
            {
                MessageBox.Show("Der Bericht konnte nicht gespeichert werden:\n" + fehler,
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Ist fehler leer, hat der Benutzer nur auf Abbrechen geklickt. Dann zeigen wir nichts an.
        }
    }
}