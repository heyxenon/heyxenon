package dev.xenon

import android.app.Notification
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.PendingIntent
import android.app.Service
import android.content.Intent
import android.content.pm.ServiceInfo
import android.os.IBinder
import androidx.core.app.ServiceCompat
import dev.xenon.shared.R

// Running keeps the app's process, and with it the app's Xenon, alive while no
// screen is open.
class Running : Service() {
    override fun onStartCommand(intent: Intent?, flags: Int, startId: Int): Int {
        ServiceCompat.startForeground(this, Notices.RUNNING, notification(), ServiceInfo.FOREGROUND_SERVICE_TYPE_SPECIAL_USE)
        return START_STICKY
    }

    override fun onBind(intent: Intent): IBinder? = null

    // notification is the ongoing notice Android requires while the service runs.
    private fun notification(): Notification {
        val channel = NotificationChannel(CHANNEL, getString(R.string.running_channel), NotificationManager.IMPORTANCE_LOW)
        getSystemService(NotificationManager::class.java).createNotificationChannel(channel)
        val app = Intent(Intent.ACTION_MAIN).addCategory(Intent.CATEGORY_LAUNCHER).setPackage(packageName)
        val open = PendingIntent.getActivity(this, 0, app, PendingIntent.FLAG_IMMUTABLE)
        return Notification.Builder(this, CHANNEL)
            .setSmallIcon(android.R.drawable.presence_online)
            .setContentTitle(getString(R.string.running))
            .setContentText(getString(R.string.running_why))
            .setContentIntent(open)
            .build()
    }

    private companion object {
        const val CHANNEL = "running"
    }
}
