using System;
using System.IO;

class Program
{
    static void Main()
    {
        var baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
        var subFolder  = Path.Combine(baseFolder, "SecretPlans");
        Directory.CreateDirectory(subFolder);

        var planPath  = Path.Combine(subFolder, "secret_plan.txt");
        var emailPath = Path.Combine(subFolder, "emailToCaptainA.txt");

        using var reader = new StreamReader(planPath);
        using var writer = new StreamWriter(emailPath);

        writer.WriteLine("To: CapitainAmazing@objectville.net");
        writer.WriteLine("From: Commisioner@objectville.net");
        writer.WriteLine("Subject: Can you save the day... again?");
        writer.WriteLine();
        writer.WriteLine("We've discovered the Swindeler's terrible plan:");

        while (!reader.EndOfStream)
        {
            var lineFromThePlan = reader.ReadLine();
            writer.WriteLine($"The plan -> {lineFromThePlan}");
        }

        writer.WriteLine();
        writer.WriteLine("Can you help us?");
    }
}