package dev.xenon.ring

import android.app.Notification
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.PendingIntent
import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.media.AudioAttributes
import android.media.AudioManager
import android.media.MediaPlayer
import android.media.RingtoneManager
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue

// Ringer plays the alarm sound and shows the ringing screen until it's stopped.
object Ringer {
    private const val CHANNEL = "ring"
    private const val NOTICE = 1
    private var player: MediaPlayer? = null

    // What the ringing screen says while ringing, or null.
    var title by mutableStateOf<String?>(null)
        private set

    @Synchronized
    fun start(context: Context, from: String) {
        stop(context)
        val audio = context.getSystemService(AudioManager::class.java)
        audio.setStreamVolume(AudioManager.STREAM_ALARM, audio.getStreamMaxVolume(AudioManager.STREAM_ALARM), 0)
        player = MediaPlayer().apply {
            setAudioAttributes(AudioAttributes.Builder().setUsage(AudioAttributes.USAGE_ALARM).build())
            setDataSource(context, RingtoneManager.getDefaultUri(RingtoneManager.TYPE_ALARM))
            isLooping = true
            prepare()
            start()
        }
        title = if (from.isEmpty()) "Xenon is ringing" else "$from is ringing this phone"

        val notices = context.getSystemService(NotificationManager::class.java)
        notices.createNotificationChannel(
            NotificationChannel(CHANNEL, "Ringing", NotificationManager.IMPORTANCE_HIGH).apply { setSound(null, null) },
        )
        val screen = PendingIntent.getActivity(context, 0, Intent(context, RingingActivity::class.java), PendingIntent.FLAG_IMMUTABLE)
        val stop = PendingIntent.getBroadcast(context, 0, Intent(context, Stop::class.java), PendingIntent.FLAG_IMMUTABLE)
        val notice = Notification.Builder(context, CHANNEL)
            .setSmallIcon(android.R.drawable.ic_lock_idle_alarm)
            .setContentTitle(title)
            .setCategory(Notification.CATEGORY_ALARM)
            .setVisibility(Notification.VISIBILITY_PUBLIC)
            .setFullScreenIntent(screen, true)
            .setContentIntent(screen)
            .setDeleteIntent(stop)
            .addAction(Notification.Action.Builder(null, "Stop", stop).build())
            .build()
        notices.notify(NOTICE, notice)
    }

    @Synchronized
    fun stop(context: Context) {
        player?.release()
        player = null
        title = null
        context.getSystemService(NotificationManager::class.java).cancel(NOTICE)
    }

    class Stop : BroadcastReceiver() {
        override fun onReceive(context: Context, intent: Intent) = stop(context)
    }
}
