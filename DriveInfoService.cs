namespace PC_QuickCheck;

// Erkennt die festen Laufwerke und liest ihren Speicherplatz aus.
public class DriveInfoService
{
    // Gibt eine Liste mit allen festen, bereiten Laufwerken zurück.
    // Bei einem Fehler wird die Liste einfach kleiner, das Programm stürzt nicht ab.
    public List<DriveStatus> GetFixedDrives()
    {
        var result = new List<DriveStatus>();

        DriveInfo[] allDrives;
        try
        {
            allDrives = DriveInfo.GetDrives();
        }
        catch (Exception)
        {
            // Laufwerke konnten gar nicht gelesen werden: leere Liste zurückgeben.
            return result;
        }

        foreach (DriveInfo drive in allDrives)
        {
            try
            {
                // Nur feste Laufwerke (keine USB-Sticks, CD-Laufwerke, Netzlaufwerke)
                if (drive.DriveType != DriveType.Fixed)
                {
                    continue;
                }

                // Nur bereite Laufwerke. Das MUSS vor dem Auslesen der Grösse geprüft werden.
                if (!drive.IsReady)
                {
                    continue;
                }

                string letter = drive.Name.Substring(0, 2); // aus "C:\" wird "C:"
                result.Add(new DriveStatus(letter, drive.TotalSize, drive.AvailableFreeSpace));
            }
            catch (Exception)
            {
                // Dieses eine Laufwerk macht Probleme: überspringen und mit dem nächsten weitermachen.
            }
        }

        return result;
    }
}