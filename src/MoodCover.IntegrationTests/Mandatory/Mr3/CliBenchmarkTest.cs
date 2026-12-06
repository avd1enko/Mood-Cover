using MoodCover.IntegrationTests.Support;

namespace MoodCover.IntegrationTests.Mandatory.Mr3;

/// <summary>
/// Интеграционные тесты MR3: запускают собранный исполняемый файл в
/// benchmark-режиме и проверяют отчёт.
///
/// Многопоточный рендер «в памяти» проверяется юнит-тестами в
/// <c>MoodCover.Tests.Mandatory.Mr3.MultithreadingTest</c>.
/// </summary>
public class CliBenchmarkTest
{
    [Fact(DisplayName = "Benchmark-отчёт создан и содержит строки для 1/2/4/8 потоков")]
    public void BenchmarkReportHasAllThreadCounts()
    {
        string tempDir = Directory.CreateTempSubdirectory().FullName;

        try
        {
            CliRunner.Run(workingDirectory: tempDir, stdin: null,
                args: ["benchmark", "--threads", "1,2,4,8", "--output", "benchmark.md",
                    "--width", "64", "--height", "64"]);

            string[] lines = File.ReadAllLines(Path.Combine(tempDir, "benchmark.md"));
            string[] threadCounts = ["1", "2", "4", "8"];

            foreach (string threadCount in threadCounts)
            {
                Assert.Contains(lines, line =>
                {
                    string[] columns = line.Split('|', StringSplitOptions.TrimEntries);
                    return (columns.Length >= 5 && columns[1] == threadCount && columns[2] != "" && columns[3] != ""); 
                });
            }
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}