using System;
using System.Windows;
using System.Windows.Media;

namespace Gui26TermProjectOnepieceDb;

public sealed class EastBlueBackdrop : FrameworkElement
{
    private const double SceneWidth = 1080;
    private const double SceneHeight = 174;
    private const double Horizon = 86;
    private static readonly DrawingBrush Scene = CreateScene();

    protected override void OnRender(DrawingContext drawingContext)
    {
        drawingContext.DrawRectangle(Scene, null, new Rect(RenderSize));
    }

    private static DrawingBrush CreateScene()
    {
        var drawing = new DrawingGroup();
        using (DrawingContext context = drawing.Open())
        {
            context.DrawRectangle(
                Gradient("#197BC5", "#B6EDF7"),
                null, new Rect(0, 0, SceneWidth, Horizon + 1));

            context.DrawEllipse(
                new RadialGradientBrush(Color.FromArgb(175, 255, 242, 186), Colors.Transparent),
                null, new Point(805, 15), 105, 70);
            context.DrawEllipse(Brush("#FFF3CA"), null, new Point(805, 15), 8, 8);

            DrawCloud(context, 360, 45, 0.72);
            DrawCloud(context, 612, 52, 1.03);
            DrawCloud(context, 965, 40, 0.9);
            DrawCloud(context, 790, 72, 0.38);

            context.DrawRectangle(
                Gradient("#428DBD", "#07527E"),
                null, new Rect(0, Horizon, SceneWidth, SceneHeight - Horizon));

            DrawShape(context, "#739FA9",
                "M 932,86 C 950,82 970,82 982,76 C 991,71 1001,74 1009,70 C 1019,67 1028,78 1040,78 C 1059,78 1067,83 1080,82 L 1080,86 Z");
            DrawWaves(context);
            DrawBoat(context);
        }

        var scene = new DrawingBrush(drawing)
        {
            Stretch = Stretch.UniformToFill,
            ViewboxUnits = BrushMappingMode.Absolute,
            Viewbox = new Rect(0, 0, SceneWidth, SceneHeight)
        };
        scene.Freeze();
        return scene;
    }

    private static void DrawCloud(DrawingContext context, double x, double y, double scale)
    {
        context.PushTransform(new MatrixTransform(scale, 0, 0, scale, x, y));
        Brush shade = Brush("#C3E1F0");
        Brush light = Brush("#F5FCFF");

        context.DrawEllipse(shade, null, new Point(0, 2), 49, 8);
        context.DrawEllipse(light, null, new Point(-29, 0), 21, 7);
        context.DrawEllipse(light, null, new Point(-12, -7), 19, 12);
        context.DrawEllipse(light, null, new Point(9, -12), 20, 17);
        context.DrawEllipse(light, null, new Point(30, -1), 21, 9);
        context.Pop();
    }

    private static void DrawWaves(DrawingContext context)
    {
        var random = new Random(23);
        var reflection = new RadialGradientBrush(
            Color.FromArgb(180, 156, 249, 246), Colors.Transparent);
        context.DrawEllipse(reflection, null, new Point(805, 128), 150, 41);

        for (int i = 0; i < 440; i++)
        {
            double depth = random.NextDouble();
            double y = Horizon + depth * depth * (SceneHeight - Horizon);
            double x = random.NextDouble() * SceneWidth;
            double length = (3 + random.NextDouble() * 24) * (0.35 + depth);
            bool inReflection = Math.Abs(x - 805) < 35 + depth * 120;
            Color color = inReflection
                ? Color.FromArgb((byte)random.Next(75, 196), 226, 255, 244)
                : Color.FromArgb((byte)random.Next(25, 108), 116, 230, 244);

            var wave = new StreamGeometry();
            using (StreamGeometryContext shape = wave.Open())
            {
                shape.BeginFigure(new Point(x, y), false, false);
                shape.BezierTo(new Point(x + length * 0.34, y - depth * 2),
                    new Point(x + length * 0.7, y + depth), new Point(x + length, y),
                    true, false);
            }

            context.DrawGeometry(null, new Pen(new SolidColorBrush(color), 0.5 + depth), wave);
        }
    }

    private static void DrawBoat(DrawingContext context)
    {
        DrawShape(context, "#603B31", "M 908,87 Q 935,90 961,84 L 954,93 Q 929,99 916,94 Z");
        DrawShape(context, "#D39459", "M 912,88 Q 938,89 959,85 L 956,88 Q 934,93 914,91 Z");
        DrawShape(context, "#584333", "M 934,55 L 937,55 L 937,89 L 934,89 Z");
        DrawShape(context, "#F7E4B6", "M 933,59 Q 921,64 918,77 Q 925,75 933,76 Z");
        DrawShape(context, "#FFF5D5", "M 938,60 Q 952,64 953,82 Q 945,80 938,81 Z");
        DrawShape(context, "#AB3C2E", "M 935,54 L 935,47 Q 942,49 948,48 L 943,52 Z");
    }

    private static void DrawShape(DrawingContext context, string color, string geometry)
    {
        context.DrawGeometry(Brush(color), null, Geometry.Parse(geometry));
    }

    private static LinearGradientBrush Gradient(string top, string bottom) =>
        new(Brush(top).Color, Brush(bottom).Color, new Point(0, 0), new Point(0, 1));

    private static SolidColorBrush Brush(string color) =>
        new((Color)ColorConverter.ConvertFromString(color));
}
