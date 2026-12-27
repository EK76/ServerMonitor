using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
       if (args.Length > 0 && int.TryParse(args[0], out int value))  
          switch(value)    
          {
          case 1:
            RunBash("sudo systemctl restart temperaturestatus.service");
            break;
          case 2:
            RunBash("sudo reboot");
            break;
          case 3:
            RunBash("sudo shutdown now");
            break;
          case 4:
            RunBash("""
                echo "  Reboot time: $(date -d "$(uptime -s)" +"%d-%m-%Y %H:%M")" &&
                echo "  Uptime time: $(uptime -p | cut -c4-)" &&
                df -h / | awk 'NR==2 {print "  Storage, Free:", $4, "Used:", $5}'
           """);
            break;
          case 5:
            RunBash("""apt list --upgradable 2>/dev/null | grep -v "Listing..." | cut -d/ -f1 | sort -u | wc -l""");
            break;
          case 6:
            RunBash("sudo apt-get update && sudo apt-get full-upgrade -y");
            break;
          case 7:
            RunBash("hostname -I");
            break;
        }
    }

    static void RunBash(string command)
    {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "/bin/bash",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        psi.ArgumentList.Add("-c");
        psi.ArgumentList.Add(command);

        using Process process = Process.Start(psi)!;

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();

        Console.WriteLine(output);

        if (!string.IsNullOrWhiteSpace(error))
            Console.Error.WriteLine(error);
    }
}