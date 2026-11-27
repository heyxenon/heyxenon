# shared

What every xenon app shares: the Go library in `libxenon`, and xenon's look and icons. The look and icons have one source each, here, and `libxenon/cmd/design` writes them into each app's own files, so Android, Wear OS, iPhone, Mac, Linux and Windows look the same.

The generated files are checked in. Each says at its top that it's generated; don't edit one by hand, because the next run overwrites it.

## Regenerate

After changing anything in `look` or `icons`, run from `shared/libxenon`:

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
