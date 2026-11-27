package dev.xenon.accessibility

import android.content.Context
import dev.xenon.Allowance

// Presser is never on in the Play build, as Play allows Accessibility mainly
// for tools that help people with disabilities: this phone doesn't press on
// itself there, and the others press on it through a Bluetooth buddy.
class Presser private constructor() {
    fun press(input: String) = Unit

    fun share() = Unit

    companion object {
        val current: Presser? = null
    }
}

// The Play build has no remote control to turn on.
fun presserAllowance(context: Context): Allowance? = null
