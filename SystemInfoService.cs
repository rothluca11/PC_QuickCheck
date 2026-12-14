using System.Runtime.InteropServices;

namespace PC_QuickCheck;

// Liest Informationen über den Computer und Windows aus.
public class SystemInfoService
{
    // Gibt den Namen des Computers zurück, z. B. "LAPTOP-VON-LUCA".
    public string GetComputerName()
    {
        try
        {
            return Environment.MachineName;
        }
        catch (Exception)
        {
            return "Unbekannt";
        }
    }

    // Gibt die Windows-Version als Text zurück,
    // z. B. "Microsoft Windows 11 Pro" (je nach Gerät).
    // Gibt die Windows-Version als Text zurück, z. B. "Windows 11".
    public string GetWindowsVersion()
    {
        try
        {
            int build = Environment.OSVersion.Version.Build;

            // Ab Build 22000 ist es Windows 11.
            if (build >= 22000)
            {
                return "Windows 11";
            }

            return "Windows 10";
        }
        catch (Exception)
        {
            return "Unbekannt";
        }
    }

    // Gibt die Windows-Buildnummer zurück, z. B. "26100".
    public string GetWindowsBuildNumber()
    {
        try
        {
            return Environment.OSVersion.Version.Build.ToString();
        }
        catch (Exception)
        {
            return "Unbekannt";
        }
    }
}