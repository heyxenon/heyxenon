package dev.xenon.tools.apps

import android.content.ActivityNotFoundException
import android.content.Context
import android.content.Intent
import android.content.pm.ResolveInfo
import android.net.Uri
import dev.xenon.devices.failure
import dev.xenon.tools.Tool
import dev.xenon.tools.screen.ScreenAccess
import dev.xenon.tools.screen.ScreenService
import dev.xenon.tools.tv.FireTv
import org.json.JSONObject

// OpenLink opens a link in the app that handles it, or in the app named.
// On a Fire TV, fireTv opens it without screen control, which Fire OS doesn't allow.
class OpenLink(private val context: Context, private val fireTv: FireTv? = null) : Tool {
    override val name = "open_link"

    // Screen control also lets xenon open a link from the background.
    override val needs = if (fireTv == null) listOf(ScreenAccess) else emptyList()

    override fun run(args: JSONObject): JSONObject {
        if (fireTv != null) {
            open(args)
            return fireTv.shown()
        }
        val screen = ScreenService.ready()
        val app = open(args).activityInfo.packageName
        return screen.shown(app, screen.appName(app)).json()
    }

    // open starts the link and returns what opens it, which is Android's chooser when several apps can.
    private fun open(args: JSONObject): ResolveInfo {
        val link = Intent(Intent.ACTION_VIEW, Uri.parse(args.getString("url")))
            // An app already open shows the link, not where it was.
            .addFlags(Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_CLEAR_TASK)
        args.optString("app").takeIf { it.isNotEmpty() }?.let { link.setPackage(context.findApp(it).activityInfo.packageName) }
        val opens = context.packageManager.resolveActivity(link, 0) ?: throw failure("tools.no_app_for_link")
        try {
            context.startActivity(link)
        } catch (_: ActivityNotFoundException) {
            throw failure("tools.no_app_for_link")
        }
        return opens
    }
}
