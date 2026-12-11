using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text;

namespace NetSpeedLite
{
    public class NetworkSpeedSample
    {
        public double DownloadBytesPerSec { get; set; }
        public double UploadBytesPerSec { get; set; }
        public string DownloadFormatted { get; set; }
        public string UploadFormatted { get; set; }
    }

    public class NetworkMonitor
    {
        private readonly List<NetworkInterface> _cachedInterfaces = new List<NetworkInterface>();
        private long _lastInBytes = 0;
        private long _lastOutBytes = 0;
        private long _lastTimestamp = 0;
        private bool _isFirstSample = true;
        private string _interfaceSignature = "";
        private int _sampleCount = 0;

        public long SessionDownloadBytes { get; private set; }
        public long SessionUploadBytes { get; private set; }
        public double PeakDownloadBytesPerSec { get; private set; }
        public double PeakUploadBytesPerSec { get; private set; }
        public string ActiveAdapterName { get; private set; }

        public NetworkMonitor()
        {
            ActiveAdapterName = "No Active Adapter";
            RefreshInterfaces();
            try
            {
                NetworkChange.NetworkAddressChanged += (s, e) => RefreshInterfaces();
                NetworkChange.NetworkAvailabilityChanged += (s, e) => RefreshInterfaces();
            }
            catch {}
        }

        public void ResetSessionStats()
        {
            SessionDownloadBytes = 0;
            SessionUploadBytes = 0;
            PeakDownloadBytesPerSec = 0;
            PeakUploadBytesPerSec = 0;
        }

        public void RefreshInterfaces()
        {
            lock (_cachedInterfaces)
            {
                _cachedInterfaces.Clear();
                List<NetworkInterface> upInterfaces = new List<NetworkInterface>();
                try
                {
                    NetworkInterface[] all = NetworkInterface.GetAllNetworkInterfaces();
                    foreach (NetworkInterface ni in all)
                    {
                        if (ni.OperationalStatus == OperationalStatus.Up &&
                            ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                            ni.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                        {
                            upInterfaces.Add(ni);
                        }
                    }
                }
                catch {}

                // Count only adapters that route to the internet (they have a default
                // gateway). The same bytes otherwise show up twice: once on a VPN or
                // WireGuard adapter and again on the Wi-Fi/Ethernet adapter carrying it,
                // or on both a Hyper-V/WSL/Docker vEthernet switch and the physical NIC.
                // If no adapter reports a gateway, fall back to every adapter that is up.
                foreach (NetworkInterface ni in upInterfaces)
                {
                    if (HasGateway(ni))
                    {
                        _cachedInterfaces.Add(ni);
                    }
                }
                if (_cachedInterfaces.Count == 0)
                {
                    _cachedInterfaces.AddRange(upInterfaces);
                }

                ActiveAdapterName = _cachedInterfaces.Count > 0
                    ? _cachedInterfaces[0].Name + " · " + _cachedInterfaces[0].Description
                    : "No Active Adapter";

                // Recalibrate only when the set of counted adapters changed. The routine
                // 30-second refresh used to recalibrate every time, which showed
                // 0.0 KB/s for one tick and dropped that second from the session totals.
                StringBuilder signature = new StringBuilder();
                foreach (NetworkInterface ni in _cachedInterfaces)
                {
                    signature.Append(ni.Id).Append('|');
                }
                string newSignature = signature.ToString();
                if (newSignature != _interfaceSignature)
                {
                    _interfaceSignature = newSignature;
                    _isFirstSample = true; // Prevent a false spike when adapters change
                }
            }
        }

        private static bool HasGateway(NetworkInterface ni)
        {
            try
            {
                foreach (GatewayIPAddressInformation gw in ni.GetIPProperties().GatewayAddresses)
                {
                    if (gw != null && gw.Address != null &&
                        !gw.Address.Equals(System.Net.IPAddress.Any) &&
                        !gw.Address.Equals(System.Net.IPAddress.IPv6Any))
                    {
                        return true;
                    }
                }
            }
            catch {}
            return false;
        }

        public NetworkSpeedSample GetCurrentSpeed()
        {
            // Periodically refresh interfaces every 30 samples (30s) in case network changed without OS event
            _sampleCount++;
            if (_sampleCount >= 30)
            {
                _sampleCount = 0;
                RefreshInterfaces();
            }

            long currentIn = 0;
            long currentOut = 0;
            bool recalibrate;

            lock (_cachedInterfaces)
            {
                // Read and clear the flag together with the counters, so an adapter
                // change on another thread cannot pair new counters with old totals.
                recalibrate = _isFirstSample;
                _isFirstSample = false;

                for (int i = 0; i < _cachedInterfaces.Count; i++)
                {
                    try
                    {
                        IPInterfaceStatistics stats = _cachedInterfaces[i].GetIPStatistics();
                        currentIn += stats.BytesReceived;
                        currentOut += stats.BytesSent;
                    }
                    catch {}
                }
            }

            long currentTimestamp = Stopwatch.GetTimestamp();

            if (recalibrate)
            {
                _lastInBytes = currentIn;
                _lastOutBytes = currentOut;
                _lastTimestamp = currentTimestamp;

                return new NetworkSpeedSample
                {
                    DownloadBytesPerSec = 0,
                    UploadBytesPerSec = 0,
                    DownloadFormatted = "0.0 KB/s",
                    UploadFormatted = "0.0 KB/s"
                };
            }

            double elapsedSeconds = (double)(currentTimestamp - _lastTimestamp) / Stopwatch.Frequency;
            if (elapsedSeconds <= 0.05)
            {
                return new NetworkSpeedSample
                {
                    DownloadBytesPerSec = 0,
                    UploadBytesPerSec = 0,
                    DownloadFormatted = "0.0 KB/s",
                    UploadFormatted = "0.0 KB/s"
                };
            }

            long deltaIn = currentIn >= _lastInBytes ? (currentIn - _lastInBytes) : 0;
            long deltaOut = currentOut >= _lastOutBytes ? (currentOut - _lastOutBytes) : 0;

            double inBps = deltaIn / elapsedSeconds;
            double outBps = deltaOut / elapsedSeconds;

            SessionDownloadBytes += deltaIn;
            SessionUploadBytes += deltaOut;
            if (inBps > PeakDownloadBytesPerSec) PeakDownloadBytesPerSec = inBps;
            if (outBps > PeakUploadBytesPerSec) PeakUploadBytesPerSec = outBps;

            _lastInBytes = currentIn;
            _lastOutBytes = currentOut;
            _lastTimestamp = currentTimestamp;

            return new NetworkSpeedSample
            {
                DownloadBytesPerSec = inBps,
                UploadBytesPerSec = outBps,
                DownloadFormatted = FormatSpeed(inBps),
                UploadFormatted = FormatSpeed(outBps)
            };
        }

        // Every speed string is at most "999.9 XB/s" wide: a unit rolls over to the
        // next one before its number reaches 1000, so the taskbar text never grows
        // past the width measured in MainForm.UpdateDpiMetrics.
        private static readonly string[] ByteUnits = { "KB/s", "MB/s", "GB/s", "TB/s" };
        private static readonly string[] BitUnits = { "Kbps", "Mbps", "Gbps", "Tbps" };

        public static string FormatSpeed(double bytesPerSec, bool useBits)
        {
            if (double.IsNaN(bytesPerSec) || double.IsInfinity(bytesPerSec) || bytesPerSec < 0)
            {
                bytesPerSec = 0;
            }

            string[] units = useBits ? BitUnits : ByteUnits;
            double step = useBits ? 1000.0 : 1024.0;
            double value = useBits ? (bytesPerSec * 8.0) / 1000.0 : bytesPerSec / 1024.0;

            int unit = 0;
            while (value >= 999.95 && unit < units.Length - 1)
            {
                value /= step;
                unit++;
            }

            // Kilo units keep one decimal ("512.3 KB/s"). Larger units show two
            // decimals below 100 ("24.85 MB/s") and one above ("512.3 MB/s").
            string number;
            if (unit == 0 || value >= 99.995)
            {
                number = value.ToString("0.0", CultureInfo.CurrentCulture);
            }
            else
            {
                number = value.ToString("0.00", CultureInfo.CurrentCulture);
            }
            return number + " " + units[unit];
        }

        public static string FormatSpeed(double bytesPerSec)
        {
            return FormatSpeed(bytesPerSec, false);
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes < 1024L * 1024L)
            {
                return string.Format("{0:0.0} KB", bytes / 1024.0);
            }
            else if (bytes < 1024L * 1024L * 1024L)
            {
                return string.Format("{0:0.0} MB", bytes / (1024.0 * 1024.0));
            }
            else
            {
                return string.Format("{0:0.00} GB", bytes / (1024.0 * 1024.0 * 1024.0));
            }
        }
    }
}
