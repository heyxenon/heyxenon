import SwiftUI

// Mark is Xenon's mark, as in shared/assets/logo/mark.svg: two waves that
// cross, one blue and one ink.
struct Mark: View {
    let size: CGFloat

    var body: some View {
        // The mark is drawn in a 240-point box with 18-point strokes.
        let stroke = StrokeStyle(lineWidth: 18 * size / 240, lineCap: .round)
        ZStack {
            Wave(rising: true).stroke(Color.markBlue, style: stroke)
            Wave(rising: false).stroke(Color.markInk, style: stroke)
        }
        .frame(width: size, height: size)
        .accessibilityHidden(true)
    }
}

// Wave is one of the mark's strokes. The rising one goes up first.
private struct Wave: Shape {
    let rising: Bool

    func path(in rect: CGRect) -> Path {
        let peak: CGFloat = rising ? 20 : 220
        let trough: CGFloat = rising ? 220 : 20
        var path = Path()
        path.move(to: CGPoint(x: 24, y: 120))
        path.addLine(to: CGPoint(x: 38, y: 120))
        path.addCurve(to: CGPoint(x: 120, y: 120), control1: CGPoint(x: 78, y: 120), control2: CGPoint(x: 84, y: peak))
        path.addCurve(to: CGPoint(x: 202, y: 120), control1: CGPoint(x: 156, y: trough), control2: CGPoint(x: 162, y: 120))
        path.addLine(to: CGPoint(x: 216, y: 120))
        let scale = min(rect.width, rect.height) / 240
        return path.applying(CGAffineTransform(scaleX: scale, y: scale))
    }
}
