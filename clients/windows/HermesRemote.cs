using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

class HermesRemote {
    // OpenSSH passes a single command to the login shell.
    static string ShellQuote(string value) {
        return "'" + value.Replace("'", "'\\''") + "'";
    }

    // Quote that command as one Windows argv element, including embedded quotes.
    static string WindowsQuote(string command) {
        return "\"" + Regex.Replace(command, @"(\\*)""", match =>
            new string('\\', 2 * match.Groups[1].Length + 1) + "\"") + "\"";
    }

    static int Main(string[] args) {
        var command = new StringBuilder("cd \"$HOME/hermes-ops\" && export PATH=\"$HOME/.local/bin:$PATH\" && exec \"$HOME/.local/bin/hermes\"");
        foreach (string arg in args) command.Append(" ").Append(ShellQuote(arg));
        bool tty = !Console.IsInputRedirected && !Console.IsOutputRedirected;
        string options = (tty ? "-t " : "-T ") +
            "-o StrictHostKeyChecking=yes -o ConnectTimeout=15 -o ServerAliveInterval=30 -- hermes_ts ";
        var ssh = Path.Combine(Environment.SystemDirectory, "OpenSSH", "ssh.exe");
        try {
            using (var child = Process.Start(new ProcessStartInfo(ssh, options + WindowsQuote(command.ToString())) {
                UseShellExecute = false
            })) {
                child.WaitForExit();
                return child.ExitCode;
            }
        } catch (Exception e) {
            Console.Error.WriteLine("Cannot launch SSH: " + e.Message);
            return 1;
        }
    }
}
