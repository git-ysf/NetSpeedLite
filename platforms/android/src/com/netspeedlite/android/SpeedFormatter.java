package com.netspeedlite.android;

import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.Typeface;
import android.graphics.drawable.Icon;

import java.util.Locale;

/**
 * Formats network speeds, byte totals, and renders live status-bar speed icons.
 */
public final class SpeedFormatter {

    private SpeedFormatter() {
    }

    public static final class FormattedSpeed {
        public final String value;
        public final String unit;

        public FormattedSpeed(String value, String unit) {
            this.value = value;
            this.unit = unit;
        }

        public String full() {
            return value + " " + unit;
        }
    }

    private static final String[] BYTE_RATE_UNITS = {"KB/s", "MB/s", "GB/s", "TB/s"};
    private static final String[] BIT_RATE_UNITS = {"Kbps", "Mbps", "Gbps", "Tbps"};

    /**
     * Formats a rate given in bytes per second into either Bytes/s or Bits/s.
     * The number is always at most four characters (for example "999",
     * "99.9" or "9.99"), so it fits the status-bar icon without being cut:
     * a reading moves to the next unit before it would show 1000 or more.
     */
    public static FormattedSpeed formatRate(long bytesPerSec, boolean useBits) {
        long clamped = Math.max(0L, bytesPerSec);
        if (useBits) {
            double bits = clamped * 8.0;
            if (bits < 999.5) {
                return new FormattedSpeed(String.format(Locale.US, "%.0f", bits), "bps");
            }
            return scaled(bits / 1000.0, 1000.0, BIT_RATE_UNITS);
        } else {
            if (clamped < 1000L) {
                return new FormattedSpeed(String.valueOf(clamped), "B/s");
            }
            return scaled(clamped / 1024.0, 1024.0, BYTE_RATE_UNITS);
        }
    }

    private static FormattedSpeed scaled(double value, double step, String[] units) {
        int unit = 0;
        while (value >= 999.5 && unit < units.length - 1) {
            value /= step;
            unit++;
        }
        return new FormattedSpeed(formatCompact(value), units[unit]);
    }

    /**
     * Formats cumulative byte count into a human-readable string.
     */
    public static String formatBytes(long bytes) {
        long clamped = Math.max(0L, bytes);
        if (clamped < 1024L) {
            return clamped + " B";
        } else if (clamped < 1024L * 1024L) {
            return formatCompact(clamped / 1024.0) + " KB";
        } else if (clamped < 1024L * 1024L * 1024L) {
            return formatCompact(clamped / (1024.0 * 1024.0)) + " MB";
        } else {
            return String.format(Locale.US, "%.2f GB", clamped / (1024.0 * 1024.0 * 1024.0));
        }
    }

    private static String formatCompact(double val) {
        // Compare against the rounding points so 99.96 prints "100", not "100.0".
        if (val >= 99.95) {
            return String.format(Locale.US, "%.0f", val);
        } else if (val >= 9.995) {
            return String.format(Locale.US, "%.1f", val);
        } else {
            return String.format(Locale.US, "%.2f", val);
        }
    }

    /**
     * Renders a crisp 96x96 monochrome status-bar icon displaying the current speed.
     */
    public static Icon createSpeedNotificationIcon(long totalBytesPerSec, boolean useBits) {
        FormattedSpeed speed = formatRate(totalBytesPerSec, useBits);
        String topText = speed.value;
        if (topText.length() > 4) {
            topText = topText.substring(0, 4);
        }
        String bottomText = speed.unit;

        final int size = 96;
        Bitmap bitmap = Bitmap.createBitmap(size, size, Bitmap.Config.ARGB_8888);
        Canvas canvas = new Canvas(bitmap);

        Paint valuePaint = new Paint(Paint.ANTI_ALIAS_FLAG);
        valuePaint.setColor(Color.WHITE);
        valuePaint.setTypeface(Typeface.create(Typeface.SANS_SERIF, Typeface.BOLD));
        valuePaint.setTextAlign(Paint.Align.CENTER);
        valuePaint.setTextSize(topText.length() <= 3 ? 42f : 34f);

        Paint unitPaint = new Paint(Paint.ANTI_ALIAS_FLAG);
        unitPaint.setColor(Color.WHITE);
        unitPaint.setTypeface(Typeface.create(Typeface.SANS_SERIF, Typeface.BOLD));
        unitPaint.setTextAlign(Paint.Align.CENTER);
        unitPaint.setTextSize(26f);

        canvas.drawText(topText, size / 2f, 46f, valuePaint);
        canvas.drawText(bottomText, size / 2f, 82f, unitPaint);

        return Icon.createWithBitmap(bitmap);
    }
}
