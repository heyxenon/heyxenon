package dev.xenon.tools.tv

import android.app.Activity
import android.content.Context
import android.util.Log
import androidx.activity.ComponentActivity
import androidx.activity.result.contract.ActivityResultContracts.StartActivityForResult
import dev.xenon.XenonApp
import dev.xenon.sharing.captureIntent
import kotlin.concurrent.thread
import org.json.JSONObject

// FireTv is a Fire TV's screen and remote, which its tools use in place of an
// accessibility service.
class FireTv(context: Context) {
    val remote = FireRemote(context)
    val screen = TvScreen(context)

    // shown is what an action leaves on the TV once it settles: its picture, while xenon may see it.
    fun shown(): JSONObject {
        Thread.sleep(SETTLE_MS)
        return if (screen.seen) JSONObject().put("picture", screen.picture()) else JSONObject()
    }

    companion object {
        private const val SETTLE_MS = 700L

        fun on(context: Context) = context.packageManager.hasSystemFeature(FireRemote.FIRE_TV)
    }
}

// TvPairing asks to see the TV, then pairs the remote by reading its PIN, so
// the person only answers Android's question. Make it before the activity starts.
class TvPairing(private val activity: ComponentActivity) {
    private val asking = activity.registerForActivityResult(StartActivityForResult()) { result ->
        val tv = XenonApp.app.fireTv ?: return@registerForActivityResult
        val grant = result.data
        if (result.resultCode == Activity.RESULT_OK && grant != null) tv.screen.allow(result.resultCode, grant)
        pair(tv)
    }

    fun start() {
        val tv = XenonApp.app.fireTv ?: return
        if (tv.screen.seen) pair(tv) else asking.launch(activity.captureIntent())
    }

    private fun pair(tv: FireTv) {
        if (!tv.screen.seen || tv.remote.paired) return
        thread { runCatching { tv.remote.pair(tv.screen::pin) }.onFailure { Log.w("xenon", "the TV's remote didn't pair", it) } }
    }

    companion object {
        const val PAIR = "dev.xenon.PAIR_TV"
    }
}
