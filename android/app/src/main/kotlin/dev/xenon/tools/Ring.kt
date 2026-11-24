package dev.xenon.tools

import android.content.Context
import dev.xenon.ring.Ringer
import org.json.JSONObject

class Ring(private val context: Context) : Tool {
    override val name = "ring"

    override fun run(args: JSONObject): JSONObject {
        Ringer.start(context, args.optString("from"))
        return JSONObject()
    }
}
