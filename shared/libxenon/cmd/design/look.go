package main

import (
	"encoding/json"
	"fmt"
	"os"
	"path/filepath"
	"regexp"
	"strconv"
	"strings"
)

// Look is shared/look/tokens.json: xenon's colours, sizes, font and motion.
type Look struct {
	Colors   Ordered[Color]      `json:"colors"`
	Space    Ordered[int]        `json:"space"`    // points (dp on Android)
	Radius   Ordered[int]        `json:"radius"`   // points
	Target   Ordered[int]        `json:"target"`   // the smallest a control may be on each kind of device
	Size     Ordered[int]        `json:"size"`     // fixed sizes of particular things, such as the quick-ask panel's width
	TextSize Ordered[int]        `json:"textSize"` // points (sp on Android)
	Font     string              `json:"font"`
	Motion   Ordered[int]        `json:"motion"` // milliseconds
	Curves   Ordered[[4]float64] `json:"curves"` // cubic Bézier control points: x1, y1, x2, y2
}

// Color is one colour role, with its shade in light mode and in dark mode.
type Color struct {
	Light Hex `json:"light"`
	Dark  Hex `json:"dark"`
}

// Hex is a colour as CSS writes it, RRGGBB or RRGGBBAA, without the #.
type Hex string

var hexColor = regexp.MustCompile(`^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{8})$`)

func (h *Hex) UnmarshalJSON(data []byte) error {
	var s string
	if err := json.Unmarshal(data, &s); err != nil {
		return err
	}
	if !hexColor.MatchString(s) {
		return fmt.Errorf("%q isn't a colour: write #RRGGBB, or #RRGGBBAA with the opacity last", s)
	}
	*h = Hex(strings.ToUpper(s[1:]))
	return nil
}

// ARGB is the colour as AARRGGBB, the order the apps take.
func (h Hex) ARGB() string {
	if len(h) == 6 {
		return "FF" + string(h)
	}
	return string(h[6:]) + string(h[:6])
}

// Channel returns the colour's red, green or blue byte, by index, as Xcode writes it: 0xFA.
func (h Hex) Channel(index int) string { return "0x" + string(h[2*index:2*index+2]) }

// Alpha returns the colour's opacity from 0 to 1, as Xcode writes it: 0.059.
func (h Hex) Alpha() string {
	if len(h) == 6 {
		return "1.000"
	}
	opacity, _ := strconv.ParseUint(string(h[6:]), 16, 8)
	return strconv.FormatFloat(float64(opacity)/255, 'f', 3, 64)
}

func readLook(root string) (Look, error) {
	var look Look
	f, err := os.Open(filepath.Join(root, "shared/look/tokens.json"))
	if err != nil {
		return look, err
	}
	defer f.Close()
	d := json.NewDecoder(f)
	d.DisallowUnknownFields()
	if err := d.Decode(&look); err != nil {
		return look, fmt.Errorf("shared/look/tokens.json: %w", err)
	}
	for _, color := range look.Colors {
		if color.Value.Light == "" || color.Value.Dark == "" {
			return look, fmt.Errorf("shared/look/tokens.json: %s needs a light and a dark shade", color.Name)
		}
	}
	return look, nil
}

// addLook makes each app's file of colours, spacing, text sizes and motion.
func (g generated) addLook(root string) error {
	look, err := readLook(root)
	if err != nil {
		return err
	}
	for path, template := range map[string]string{
		"android/shared/src/main/kotlin/dev/xenon/design/Look.kt": "Look.kt",
		"apple/Shared/Design/Look.swift":                          "Look.swift",
		"desktop/Design/Look.axaml":                               "Look.axaml",
	} {
		if err := g.render(path, template, look); err != nil {
			return err
		}
	}
	// Apple's colour sets serve what Swift can't reach, such as the iPhone's launch screen.
	for _, color := range look.Colors {
		if err := g.render("apple/Shared/Assets.xcassets/Colors/"+color.Name+".colorset/Contents.json", "colorset.json", color.Value); err != nil {
			return err
		}
	}
	if err := g.render("apple/Shared/Assets.xcassets/Colors/Contents.json", "folder.json", nil); err != nil {
		return err
	}
	// Android picks values-night/ in dark mode.
	if err := g.render("android/shared/src/main/res/values/colors.xml", "colors.xml", shades{look.Colors, false}); err != nil {
		return err
	}
	return g.render("android/shared/src/main/res/values-night/colors.xml", "colors.xml", shades{look.Colors, true})
}

// shades is the data of an Android colours file, one shade of each colour.
type shades struct {
	Colors Ordered[Color]
	Dark   bool
}
