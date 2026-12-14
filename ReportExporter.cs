using System.Text;

namespace PC_QuickCheck;

// Erstellt den TXT-Bericht und speichert ihn.

public class ReportExporter

{

    // Baut den Berichtstext aus den Computerinformationen und den Laufwerken.

    public string CreateReportText(SystemInfoService systemInfo, List<DriveStatus> drives)

    {

        var sb = new StringBuilder();

        sb.AppendLine("PC-QuickCheck");

        sb.AppendLine("=============");

        sb.AppendLine($"Export: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");

        sb.AppendLine();

        sb.AppendLine($"Computername: {systemInfo.GetComputerName()}");

        sb.AppendLine($"Windows-Version: {systemInfo.GetWindowsVersion()} (Build {systemInfo.GetWindowsBuildNumber()})");

        sb.AppendLine();

        sb.AppendLine("Laufwerke:");

        if (drives.Count == 0)

        {

            sb.AppendLine("Keine festen Laufwerke gefunden.");

        }

        foreach (DriveStatus drive in drives)

        {

            sb.AppendLine($"- {drive.DriveLetter}");

            sb.AppendLine($"    Gesamt:  {drive.TotalSizeGB:F1} GB");

            sb.AppendLine($"    Frei:    {drive.FreeSpaceGB:F1} GB");

            sb.AppendLine($"    Belegt:  {drive.UsedSpaceGB:F1} GB");

            if (drive.HasWarning)

            {

                sb.AppendLine($"    WARNUNG: Auf {drive.DriveLetter} sind weniger als {DriveStatus.WarningLimitGB} GB frei!");

            }

        }

        return sb.ToString();

    }

    // Öffnet den Speichern-Dialog und speichert den Bericht.

    // Rückgabe: true = gespeichert, false = abgebrochen oder Fehler.

    // Bei einem Fehler steht die Meldung in errorMessage.

    public bool ExportReport(string reportText, out string errorMessage)

    {

        errorMessage = "";

        try

        {

            using (var dialog = new SaveFileDialog())

            {

                dialog.Title = "Bericht speichern";

                dialog.Filter = "Textdatei (*.txt)|*.txt";

                dialog.FileName = $"PC-QuickCheck_{DateTime.Now:yyyy-MM-dd_HH-mm}.txt";

                if (dialog.ShowDialog() != DialogResult.OK)

                {

                    // Benutzer hat abgebrochen: kein Fehler.

                    return false;

                }

                File.WriteAllText(dialog.FileName, reportText, Encoding.UTF8);

                return true;

            }

        }

        catch (Exception ex)

        {

            errorMessage = ex.Message;

            return false;

        }

    }

}
