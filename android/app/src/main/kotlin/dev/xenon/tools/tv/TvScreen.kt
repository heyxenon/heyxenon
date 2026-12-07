package dev.xenon.tools.tv

import android.annotation.SuppressLint
import android.content.Context
import android.content.Intent
import android.graphics.Bitmap
import android.graphics.PixelFormat
import android.hardware.display.DisplayManager
import android.hardware.display.VirtualDisplay
import android.media.ImageReader
import android.media.projection.MediaProjection
import android.media.projection.MediaProjectionManager
import android.os.Handler
import android.os.HandlerThread
import android.util.Base64
import android.util.DisplayMetrics
import android.view.Display
import com.google.android.gms.tasks.Tasks
import com.google.mlkit.vision.common.InputImage
import com.google.mlkit.vision.text.TextRecognition
import com.google.mlkit.vision.text.latin.TextRecognizerOptions
import dev.xenon.access.Setting
import dev.xenon.devices.failure
import dev.xenon.shared.R
import java.io.ByteArrayOutputStream
import java.util.concurrent.CompletableFuture
import java.util.concurrent.TimeUnit
import org.json.JSONObject

// TvScreen sees a Fire TV's screen through Android's screen capture, which the
// person allows once while xenon runs, as Fire OS has no screenshots for apps.
class TvScreen(private val context: Context) {
    private class Seeing(val projection: MediaProjection, val display: VirtualDisplay, val handler: Handler)

    @Volatile private var seeing: Seeing? = null

    val seen get() = seeing != null

    val access = Setting(pairing(context), R.string.access_tv_screen) { seen }

    @SuppressLint("WrongConstant")
    fun allow(resultCode: Int, grant: Intent) {
        if (seeing != null) return
        val projection = context.getSystemService(MediaProjectionManager::class.java).getMediaProjection(resultCode, grant) ?: return
        val handler = Handler(HandlerThread("tv-screen").apply { start() }.looper)
        projection.registerCallback(object : MediaProjection.Callback() {
            override fun onStop() {
                seeing = null
            }
        }, handler)
        val (width, height) = size()
        val display = projection.createVirtualDisplay("xenon", width, height, DENSITY, DisplayManager.VIRTUAL_DISPLAY_FLAG_AUTO_MIRROR, null, null, handler) ?: return
        seeing = Seeing(projection, display, handler)
    }

    // picture is the screen as the screen tools return it.
    fun picture(): JSONObject {
        val jpeg = ByteArrayOutputStream()
        frame().compress(Bitmap.CompressFormat.JPEG, QUALITY, jpeg)
        return JSONObject().put("type", "image/jpeg").put("data", Base64.encodeToString(jpeg.toByteArray(), Base64.NO_WRAP))
    }

    // pin reads the remote's pairing PIN off the screen.
    fun pin(): String {
        val words = Tasks.await(TextRecognition.getClient(TextRecognizerOptions.DEFAULT_OPTIONS).process(InputImage.fromBitmap(frame(), 0)))
        return PIN.find(words.text)?.value ?: throw failure("tools.no_pin_shown")
    }

    // frame draws the screen once into a reader, as the display draws nothing in between.
    @SuppressLint("WrongConstant")
    @Synchronized
    private fun frame(): Bitmap {
        val now = seeing ?: throw failure("tools.tv_unseen")
        val (width, height) = size()
        val reader = ImageReader.newInstance(width, height, PixelFormat.RGBA_8888, 2)
        val frame = CompletableFuture<Bitmap>()
        reader.setOnImageAvailableListener({ ready ->
            ready.acquireLatestImage()?.use { image ->
                val plane = image.planes[0]
                val padded = Bitmap.createBitmap(plane.rowStride / plane.pixelStride, height, Bitmap.Config.ARGB_8888)
                padded.copyPixelsFromBuffer(plane.buffer)
                frame.complete(Bitmap.createBitmap(padded, 0, 0, width, height))
            }
        }, now.handler)
        now.display.resize(width, height, DENSITY)
        now.display.surface = reader.surface
        return try {
            frame.get(FRAME_WAIT_MS, TimeUnit.MILLISECONDS)
        } finally {
            now.display.surface = null
            reader.close()
        }
    }

    @Suppress("DEPRECATION")
    private fun size(): Pair<Int, Int> {
        val metrics = DisplayMetrics().also { context.getSystemService(DisplayManager::class.java).getDisplay(Display.DEFAULT_DISPLAY).getRealMetrics(it) }
        val scale = LONGEST_SIDE.toFloat() / maxOf(metrics.widthPixels, metrics.heightPixels)
        return (metrics.widthPixels * scale).toInt() to (metrics.heightPixels * scale).toInt()
    }

    private companion object {
        const val LONGEST_SIDE = 1280
        const val DENSITY = 160
        const val QUALITY = 70
        const val FRAME_WAIT_MS = 3_000L
        val PIN = Regex("""\b\d{4}\b""")
    }
}
