plugins {
    id("com.android.library")
}

android {
    namespace = "dev.xenon.shared"
    compileSdk = 37

    defaultConfig {
        minSdk = 26
    }
}

dependencies {
    // Each app bundles shared/libxenon itself; see app/build.gradle.kts.
    compileOnly(files("../app/libs/xenon.aar"))
    implementation(platform("androidx.compose:compose-bom:2026.09.00"))
    implementation("androidx.compose.runtime:runtime")
    // Types used by the generated design/Look.kt.
    implementation("androidx.compose.animation:animation-core")
    implementation("androidx.compose.ui:ui-graphics")
    implementation("androidx.compose.ui:ui-unit")
    implementation("androidx.activity:activity:1.13.0")
    implementation("androidx.core:core:1.18.0")
    implementation("androidx.lifecycle:lifecycle-process:2.9.4")
}

// cmd/design writes the look, icons and words from common/ before each build; they
// aren't checked in. Gradle skips it when nothing it reads has changed.
val design = tasks.register<Exec>("design") {
    workingDir = file("../../shared/libxenon")
    commandLine("go", "run", "./cmd/design")
    inputs.dir("../../common/look")
    inputs.dir("../../common/icons")
    inputs.dir("../../common/words")
    inputs.dir("../../shared/libxenon/cmd/design")
    outputs.files("src/main/kotlin/dev/xenon/design/Look.kt", "src/main/kotlin/dev/xenon/design/Words.kt")
    outputs.files("src/main/res/values/colors.xml", "src/main/res/values-night/colors.xml")
    outputs.files(fileTree("src/main/res/drawable") { include("icon_*.xml") })
    outputs.files(fileTree("src/main/res") { include("values*/words.xml") }, "src/main/res/xml/locales_config.xml")
    outputs.file("src/debug/res/values-en-rXA/words.xml")
}
tasks.named("preBuild") { dependsOn(design) }
