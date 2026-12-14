using System;
using System.Collections.Generic;
using System.Text;

namespace PC_QuickCheck;

// Speichert die Informationen von EINEM Laufwerk.

public class DriveStatus

{

    // Ab weniger als 10 GB freiem Speicher gibt es eine Warnung.

    public const double WarningLimitGB = 10;

    // 1 GB = 1024 * 1024 * 1024 Bytes (so rechnet auch Windows).

    private const double BytesPerGB = 1024.0 * 1024.0 * 1024.0;

    // Daten, die beim Erstellen übergeben werden (nur lesbar)

    public string DriveLetter { get; }

    public long TotalSizeBytes { get; }

    public long FreeSpaceBytes { get; }

    // Wird automatisch berechnet

    public long UsedSpaceBytes => TotalSizeBytes - FreeSpaceBytes;

    // Dieselben Werte in GB, für die Anzeige

    public double TotalSizeGB => TotalSizeBytes / BytesPerGB;

    public double FreeSpaceGB => FreeSpaceBytes / BytesPerGB;

    public double UsedSpaceGB => UsedSpaceBytes / BytesPerGB;

    // true = weniger als 10 GB frei = Warnung

    public bool HasWarning => FreeSpaceGB < WarningLimitGB;

    // Konstruktor: Hier werden die Werte beim Erstellen gesetzt.

    public DriveStatus(string driveLetter, long totalSizeBytes, long freeSpaceBytes)

    {

        DriveLetter = driveLetter;

        TotalSizeBytes = totalSizeBytes;

        FreeSpaceBytes = freeSpaceBytes;

    }

}
