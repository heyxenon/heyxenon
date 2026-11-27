# shared

What every xenon app shares: the Go library in `libxenon`, and xenon's look, icons and words. Each has one source here, and `libxenon/cmd/design` writes it into each app's own files, so Android, Wear OS, iPhone, Mac, Linux and Windows look and read the same.

The generated files are checked in. Each says at its top that it's generated; don't edit one by hand, because the next run overwrites it.

## Regenerate

After changing anything in `look`, `icons` or `words`, run from `shared/libxenon`:

```sh
go run ./cmd/design
```

Commit the change and the files it wrote together. To see whether any generated file is out of date, without writing anything, run:

```sh
go run ./cmd/design -check
```

It fails and names the files when one is out of date, so CI can run it.

## What it writes

| Source | Android and Wear OS (`android/shared/src/main`) | iPhone and Mac (`apple/Shared`) | Linux and Windows (`desktop`) |
|---|---|---|---|
| `look/tokens.json` | `kotlin/dev/xenon/design/Look.kt`, `res/values/colors.xml`, `res/values-night/colors.xml` | `Design/Look.swift`, and `Assets.xcassets/Colors/<role>.colorset` for what Swift can't reach, such as the launch screen | `Design/Look.axaml` |
| `icons/<name>.svg` | `res/drawable/icon_<name>.xml` | `Assets.xcassets/Icons/<name>.imageset` | `Design/Icons.axaml` |
| `words/<language>.json` | `res/values*/words.xml`, `res/xml/locales_config.xml`, and the pseudo-language in `android/shared/src/debug` | `Words.xcstrings`, `Design/Words.swift` | `Design/Words.g.cs` |

## Change a colour

Each colour in `look/tokens.json` is a role, named for what it's for, with a shade for light mode and one for dark mode:

```json
"link": {"light": "#265BC4", "dark": "#90B7FF"},
```

Write a colour as `#RRGGBB`, or as `#RRGGBBAA` with the opacity last: `#0000000F` is black at 6 %. Change the shade, then regenerate. To add a role, add a line; every app gets it under the same name.

The apps use a colour by its role:

| App | Light and dark | Example |
|---|---|---|
| Android | `Look.light` or `Look.dark`, picked by the system's dark mode; `@color/<role>` in XML | `Look.light.link` |
| Apple | follows the system's appearance by itself | `Look.link` |
| desktop | follows the system's theme by itself | `{DynamicResource Link}` |

The other groups in `tokens.json` work the same way:
- `space`, `radius`, `target` (the smallest a control may be), `size` (fixed sizes, such as the quick-ask panel's width) and `textSize` are in points, which are dp, or sp for text, on Android.
- `font` is the typeface every app uses.
- `motion` is how long each movement takes, in milliseconds.
- `curves` is how each movement speeds up and slows down, as a cubic Bézier curve: x1, y1, x2, y2.

## Add an icon

The icons are [Fluent UI System Icons](https://github.com/microsoft/fluentui-system-icons) (MIT License, in `icons/LICENSE`), at 20 px, Regular.

1. Find the icon in Fluent's [icon catalogue](https://react.fluentui.dev/?path=/docs/icons-catalog--docs). In Fluent's repo, its file is `assets/<Icon Name>/SVG/ic_fluent_<icon_name>_20_regular.svg`.
2. Save that file as `icons/<name>.svg`. The name says what the icon means in xenon, in lower case with hyphens, such as `send` or `chevron-right`.
3. Add it to `icons/icons.json` with its Fluent name: `"chevron-right": {"fluent": "Chevron Right"}`. Add `"mirrored": true` if it points along the line of text, as arrows do, so it flips in right-to-left languages.
4. Regenerate.

The generator takes only the icon's `<path>` outlines, and refuses an SVG with anything else that draws.

The apps draw an icon by its name, in the colour around it:

| App | Example |
|---|---|
| Android | `Icon(painterResource(dev.xenon.shared.R.drawable.icon_chevron_right), contentDescription)` |
| Apple | `Image("chevron-right")` |
| desktop | `<PathIcon Data="{StaticResource IconChevronRight}" />` |

## Add or change a word

Every word an app shows is in `words/en.json`, in groups:

```json
"chat": {
  "send": "Send",
  "failed": "xenon couldn't finish that: {why}",
  "tools": "{count, plural, one {Used # tool} other {Used # tools}}"
}
```

- Write "xenon" in lower case, even at the start of a sentence.
- Write whole sentences. Never build one in code from smaller words, because other languages order words differently. A sentence with something in it, such as a device's name, has a hole for it: `{device}`.
- A word with a number is a plural, in [ICU MessageFormat](https://unicode-org.github.io/icu/userguide/format_parse/messages/): the plural covers the whole text, `#` is the number, and `other` is required. Other languages add the forms they need, such as Polish's `few` and `many`.
- Don't put any other braces in a word.

Regenerate, then use the word by its group and key:

| App | Example |
|---|---|
| Android | `stringResource(R.string.chat_failed, why)`, `pluralStringResource(R.plurals.chat_tools, count, count)`, with `R` from `dev.xenon.shared` |
| Apple | `Words.Chat.failed(why)`, `Words.Chat.tools(count)` |
| desktop | `Words.Chat.Failed(why)`, `Words.Chat.Tools(count)` |

Each app passes a word's holes in the order English first uses them, with a plural's number first.

Go sends what it tells the person as a word's key and its holes by name, such as `{"word": "chat.offline", "args": {"device": "Mac"}}`. The apps say it with `Words.format(context, key, args)` on Android, `Words.format(key, args)` on Apple and `Words.Format(key, args)` on desktop; a key the word list lacks shows as itself.

## Translations

A developer writes only English: the words a feature shows go into `words/en.json` with that feature. Nobody writes a translation by hand. [i18nexus](https://i18nexus.com) machine-translates every new word into every language when it's pushed, people correct its translations there only when they want to, and pulling brings them back as `words/<language>.json`.

The i18nexus project is made with the next-intl library, so its words are ICU MessageFormat in one JSON file per language.

1. To add a language, add it to the project in i18nexus.
2. Pull the translations, which writes `words/<language>.json`, such as `de.json` or `pt-BR.json`, then regenerate:

   ```sh
   go run ./cmd/design i18n pull
   go run ./cmd/design
   ```

After adding or changing English words, push them so i18nexus translates them too:

```sh
go run ./cmd/design i18n push
```

Push adds and updates words but doesn't delete them; delete a word removed from `en.json` in i18nexus too.

Both commands read the project's API key from `I18NEXUS_API_KEY`, and push also needs a personal access token with the "import strings" permission in `I18NEXUS_PERSONAL_ACCESS_TOKEN`. Set them in your shell only; never write either into a file in the repo.

A language that lacks a word shows it in English. The generator refuses a translation that isn't a word in `en.json`, or that fills in different holes.

## Find text that isn't translated

Debug builds have a pseudo-language: English with every letter accented, about 40 % longer, and in brackets, such as `[Šéñð ~~]`. Any plain English on screen in it doesn't come from the word list, and any text cut off before its `]` doesn't fit.

| App | How to switch to it |
|---|---|
| Android | With Developer options on, choose English (XA) in the system's languages. |
| Apple | Xcode's own: Edit Scheme, Run, Options, App Language, Accented Pseudolanguage or Double-Length Pseudolanguage. |
| desktop | Run it with `XENON_LANGUAGE=en-XA`. |
