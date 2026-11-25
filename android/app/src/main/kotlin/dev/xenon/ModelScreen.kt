package dev.xenon

import androidx.activity.compose.BackHandler
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.imePadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.text.input.rememberTextFieldState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material3.Button
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.ExposedDropdownMenuAnchorType
import androidx.compose.material3.ExposedDropdownMenuBox
import androidx.compose.material3.ExposedDropdownMenuDefaults
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedSecureTextField
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Text
import androidx.compose.material3.TopAppBar
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.stringResource
import dev.xenon.design.Space
import dev.xenon.shared.R
import org.json.JSONArray
import org.json.JSONObject

// ModelScreen picks the model xenon thinks with and takes its API key.
// back is null when there's nothing to go back to, before any model is picked.
@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun ModelScreen(
    call: (name: String, args: String) -> String,
    back: (() -> Unit)?,
    onPicked: (Model) -> Unit,
) {
    if (back != null) BackHandler(onBack = back)
    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text(stringResource(R.string.model_title)) },
                navigationIcon = { if (back != null) BackButton(back) },
            )
        },
    ) { padding ->
        ModelForm(call, onPicked, Modifier.padding(padding))
    }
}

@Composable
private fun BackButton(back: () -> Unit) {
    IconButton(onClick = back) {
        Icon(Icons.AutoMirrored.Filled.ArrowBack, stringResource(R.string.back))
    }
}

// ModelForm keeps the provider and model across a rotation, but not the
// key, which stays out of saved state.
@Composable
private fun ModelForm(call: (name: String, args: String) -> String, onPicked: (Model) -> Unit, modifier: Modifier) {
    val providers = remember { JSONArray(call("models", "{}")).objects() }
    var providerId by rememberSaveable { mutableStateOf<String?>(null) }
    var modelId by rememberSaveable { mutableStateOf<String?>(null) }
    val key = rememberTextFieldState()
    val provider = providers.find { it.getString("id") == providerId }
    val models = provider?.getJSONArray("models")?.objects().orEmpty()
    val model = models.find { it.getString("id") == modelId }
    val picked = if (provider != null && model != null && key.text.isNotBlank()) {
        Model(provider.getString("id"), model.getString("id"), key.text.toString())
    } else {
        null
    }
    Column(
        modifier.imePadding().verticalScroll(rememberScrollState()).padding(horizontal = Space.l, vertical = Space.s),
        verticalArrangement = Arrangement.spacedBy(Space.l),
    ) {
        Text(stringResource(R.string.model_about), color = MaterialTheme.colorScheme.onSurfaceVariant)
        Choice(stringResource(R.string.model_provider), providers, provider) {
            providerId = it.getString("id")
            modelId = null
        }
        Choice(stringResource(R.string.model_model), models, model) { modelId = it.getString("id") }
        OutlinedSecureTextField(
            key,
            Modifier.fillMaxWidth(),
            label = { Text(stringResource(R.string.model_key)) },
            supportingText = { Text(stringResource(R.string.model_key_kept)) },
        )
        Button(onClick = { picked?.let(onPicked) }, Modifier.align(Alignment.End), enabled = picked != null) {
            Text(stringResource(R.string.model_save))
        }
    }
}

// Choice is a field that opens a menu of options, each a JSON object with a
// "name". It is disabled while there are no options.
@OptIn(ExperimentalMaterial3Api::class)
@Composable
private fun Choice(label: String, options: List<JSONObject>, chosen: JSONObject?, onChoose: (JSONObject) -> Unit) {
    var open by remember { mutableStateOf(false) }
    val enabled = options.isNotEmpty()
    ExposedDropdownMenuBox(expanded = open, onExpandedChange = { open = it && enabled }) {
        OutlinedTextField(
            chosen?.getString("name").orEmpty(),
            onValueChange = {},
            Modifier.fillMaxWidth().menuAnchor(ExposedDropdownMenuAnchorType.PrimaryNotEditable, enabled),
            enabled = enabled,
            readOnly = true,
            singleLine = true,
            label = { Text(label) },
            trailingIcon = { ExposedDropdownMenuDefaults.TrailingIcon(expanded = open) },
        )
        ExposedDropdownMenu(expanded = open, onDismissRequest = { open = false }) {
            for (option in options) {
                DropdownMenuItem(
                    text = { Text(option.getString("name")) },
                    onClick = {
                        onChoose(option)
                        open = false
                    },
                    contentPadding = ExposedDropdownMenuDefaults.ItemContentPadding,
                )
            }
        }
    }
}

private fun JSONArray.objects() = List(length()) { getJSONObject(it) }
