package dev.xenon.accessibility

import android.content.Context
import android.content.Intent
import android.content.pm.PackageInstaller
import android.net.Uri
import android.os.Build
import android.provider.Settings
import dev.xenon.Allowance
import dev.xenon.shared.R

// Android 13 blocks Accessibility for apps installed from a file until App info allows it, so the row says how.
fun presserAllowance(context: Context): Allowance {
    val restricted = context.installedFromFile()
    val about = if (restricted) R.string.presser_restricted else R.string.presser_about
    return Allowance(R.string.presser_turn_on_line, about, { Presser.current != null }) {
        val screen = if (restricted) {
            Intent(Settings.ACTION_APPLICATION_DETAILS_SETTINGS, Uri.fromParts("package", context.packageName, null))
        } else {
            Intent(Settings.ACTION_ACCESSIBILITY_SETTINGS)
        }
        context.startActivity(screen.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK))
    }
}

private fun Context.installedFromFile() = Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU &&
    packageManager.getInstallSourceInfo(packageName).packageSource in listOf(PackageInstaller.PACKAGE_SOURCE_LOCAL_FILE, PackageInstaller.PACKAGE_SOURCE_DOWNLOADED_FILE)
