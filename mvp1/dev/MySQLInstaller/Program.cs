using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string installerPath = @"C:\Installers\mysql-installer-community.exe";
        string configFilePath = @"C:\Installers\my.ini";
        string externalProgramPath = @"C:\Installers\MySQLRunning.exe";

        // Run external program BEFORE installing MySQL
        MySQLInstaller.RunExternalProgram(externalProgramPath);
        MySQLInstaller.InstallMySQL(installerPath, configFilePath);
    }
}

public class MySQLInstaller
{
    public static void RunExternalProgram(string programPath)
    {
        if (!File.Exists(programPath))
        {
            Console.WriteLine("❌ External program not found at: " + programPath);
            return;
        }

        var process = new Process();
        process.StartInfo.FileName = programPath;
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;

        process.OutputDataReceived += (sender, args) => Console.WriteLine(args.Data);
        process.ErrorDataReceived += (sender, args) => Console.Error.WriteLine(args.Data);

        try
        {
            Console.WriteLine("🚦 Running external program: MySQLRunning.exe...");
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();
            Console.WriteLine("✅ External program completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("⚠️ Error running external program: " + ex.Message);
        }
    }

    public static void InstallMySQL(string installerPath, string configFilePath)
    {
        if (!File.Exists(installerPath))
        {
            Console.WriteLine("❌ MySQL installer not found at: " + installerPath);
            return;
        }

        if (!File.Exists(configFilePath))
        {
            Console.WriteLine("❌ Configuration file not found at: " + configFilePath);
            return;
        }

        var process = new Process();
        process.StartInfo.FileName = installerPath;
        process.StartInfo.Arguments = $"--config=\"{configFilePath}\" --type=full";
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;

        process.OutputDataReceived += (sender, args) => Console.WriteLine(args.Data);
        process.ErrorDataReceived += (sender, args) => Console.Error.WriteLine(args.Data);

        try
        {
            Console.WriteLine("🚀 Starting MySQL installation...");
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();
            Console.WriteLine("✅ MySQL installation completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("⚠️ Error during installation: " + ex.Message);
        }
    }
}
