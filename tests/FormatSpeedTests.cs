using System;
using System.Globalization;
using System.Threading;

namespace NetSpeedLite.Tests
{
    // Tiny dependency-free test runner, compiled with the same csc.exe as the app:
    //   csc /out:bin\FormatSpeedTests.exe tests\FormatSpeedTests.cs src\NetworkMonitor.cs
    public static class FormatSpeedTests
    {
        private static int _failures;

        private static void Expect(string actual, string expected, string label)
        {
            if (actual != expected)
            {
                _failures++;
                Console.WriteLine("FAIL {0}: expected \"{1}\", got \"{2}\"", label, expected, actual);
            }
            else
            {
                Console.WriteLine("ok   {0}: {1}", label, actual);
            }
        }

        public static int Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            const double KB = 1024.0;
            const double MB = 1024.0 * 1024.0;

            Expect(NetworkMonitor.FormatSpeed(0), "0.0 KB/s", "zero");
            Expect(NetworkMonitor.FormatSpeed(-5), "0.0 KB/s", "negative clamps to zero");
            Expect(NetworkMonitor.FormatSpeed(double.NaN), "0.0 KB/s", "NaN clamps to zero");
            Expect(NetworkMonitor.FormatSpeed(512.3 * KB), "512.3 KB/s", "kilobytes");
            Expect(NetworkMonitor.FormatSpeed(999.9 * KB), "999.9 KB/s", "largest KB/s");
            Expect(NetworkMonitor.FormatSpeed(1000 * KB), "0.98 MB/s", "rolls over before 1000 KB/s");
            Expect(NetworkMonitor.FormatSpeed(1023.9 * KB), "1.00 MB/s", "never shows 1023.9 KB/s");
            Expect(NetworkMonitor.FormatSpeed(24.85 * MB), "24.85 MB/s", "two decimals under 100");
            Expect(NetworkMonitor.FormatSpeed(99.999 * MB), "100.0 MB/s", "one decimal from 100");
            Expect(NetworkMonitor.FormatSpeed(1023.9 * MB), "1.00 GB/s", "never shows 1023.99 MB/s");

            Expect(NetworkMonitor.FormatSpeed(124987.5, true), "999.9 Kbps", "largest Kbps");
            Expect(NetworkMonitor.FormatSpeed(125000.0, true), "1.00 Mbps", "1 Mbps");
            Expect(NetworkMonitor.FormatSpeed(125000000.0, true), "1.00 Gbps", "1 Gbps");

            // Width guard: no result may be longer than the strings MainForm measures.
            int maxLen = "999.9 KB/s".Length;
            for (double v = 0; v < 5e10; v = v * 1.37 + 1)
            {
                string a = NetworkMonitor.FormatSpeed(v, false);
                string b = NetworkMonitor.FormatSpeed(v, true);
                if (a.Length > maxLen || b.Length > maxLen)
                {
                    _failures++;
                    Console.WriteLine("FAIL width at {0}: \"{1}\" / \"{2}\"", v, a, b);
                }
            }

            Console.WriteLine(_failures == 0 ? "All tests passed." : _failures + " test(s) failed.");
            return _failures == 0 ? 0 : 1;
        }
    }
}
