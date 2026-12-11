package com.netspeedlite.android;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;

/**
 * Starts the network speed monitor service on device boot, and again after the
 * app is updated (an update stops the running service), if enabled in preferences.
 */
public class BootReceiver extends BroadcastReceiver {
    @Override
    public void onReceive(Context context, Intent intent) {
        String action = intent != null ? intent.getAction() : null;
        if (Intent.ACTION_BOOT_COMPLETED.equals(action)
                || Intent.ACTION_MY_PACKAGE_REPLACED.equals(action)) {
            if (ThemeManager.isAutoStartEnabled(context)) {
                Intent serviceIntent = new Intent(context, SpeedMonitorService.class);
                context.startForegroundService(serviceIntent);
            }
        }
    }
}
