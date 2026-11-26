/*
    TreeViewer - Cross-platform software to draw phylogenetic trees
    Copyright (C) 2023  Giorgio Bianchini, University of Bristol
 
    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU Affero General Public License as published by
    the Free Software Foundation, version 3.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU Affero General Public License for more details.

    You should have received a copy of the GNU Affero General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using System;
using System.Collections.Generic;
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;

namespace a64769664d1634fceb7ba18fd9445fcfb
{
    ///<summary>
    /// 此模块添加一个形状来高亮树中的节点。如果树使用矩形坐标绘制，则形状为矩形；如果使用圆形坐标绘制，则形状为“楔形”。
    /// 如果树使用径向坐标绘制，则高亮形状或者跟随所选节点下方叶节点的位置，或者使用这些位置的凸包。
    /// 
    /// 如果希望同时高亮多个节点，则“高亮”模块（Id 为 `28e76a57-6930-4c49-974c-639c104dc4ba`）可能更合适。
    ///</summary>

    public static class MyModule
    {
        public const string Name = "高亮节点";
        public const string HelpText = "高亮树中的一个节点。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.Plotting;
        public const string Id = "64769664-d163-4fce-b7ba-18fd9445fcfb";

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAACTSURBVDhPjZI7EoAgDETR8XQ23oXeQcaeu9h4PTUIyGcNeU1gCDtLlkFVzOuxPcW8uy52DIsc6WXCIAcX1XNfmrOc2Df53Q9aa99U45xL4qwAkTcj2ENyQALRLiIJcHY5geIJtd0/0ZxmBigFlIgoBQK5KFLgbPYSIFKDZOII9JVtqBK+XsnEEcUTwrKLZDZClLoBRj4+97EFOdoAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAADWSURBVEhLtZTBDsMgCIZ16dP1snfxvrRmd99ll71eJw4XElGBrl/SiAcEfqDeCVgfrz0f2/emIt7QmGF5HNikFRxoxvfzDtUMoRWrAuTHfQhhKldKyVcfqUQUlVwLnmogSzQbUKKCRaJiUxlGWCRSIQoAmcOHVxWNk2RKgDMSWZeKpTtFvSmpTZYi6gFIIZGD4/IpMi8a0JusXO1vUBatppWRX8qBc5ASwCJRxFMEtwclMzpFpMHnf9eTAGqkEqlkIbR+UIG18RyX70G3B/+Cq8CqN4NzH3m5XpX1MoTyAAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAADhSURBVFhH7ZY9DsMgDIWhyumy9C7sVYK6c5cuvV6LU4gYSvAfYuGTIkik4Bfbz4o1TNbHa4/L9rtj429pw0EaHNgkGfikrX8/75ANNGX2xAJicOucI5UjhGDz+5ISlLDLoZWBYw9fBmuLHiU4BeTnWLRKwGYKYAuA2sOVbtlUD6B6G9BuQra3KVxlAO3tITaEQNRg/5g2HC5gSasamNkQe+e0+JI7WAPsWSGKjCIOAVol8Gklw54DhQX7/JIRBIiQlICd9oL6GZABzQatMQfRFDBcQHMO9CLPl6sMaPi8gTFfHD5tlSodNYEAAAAASUVORK5CYII=";

        public static Page GetIcon(double scaling)
        {
            byte[] bytes;

            if (scaling <= 1)
            {

                bytes = Convert.FromBase64String(Icon16Base64);
            }
            else if (scaling <= 1.5)
            {
                bytes = Convert.FromBase64String(Icon24Base64);
            }
            else
            {
                bytes = Convert.FromBase64String(Icon32Base64);
            }

            IntPtr imagePtr = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, imagePtr, bytes.Length);

            RasterImage icon;

            try
            {
                icon = new VectSharp.MuPDFUtils.RasterImageStream(imagePtr, bytes.Length, MuPDFCore.InputFileTypes.PNG);
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
            finally
            {
                Marshal.FreeHGlobal(imagePtr);
            }

            Page pag = new Page(16, 16);
            pag.Graphics.DrawRasterImage(0, 0, 16, 16, icon);

            return pag;
        }

        public static List<(string, string)> GetParameters(TreeNode tree)
        {
            List<string> leafNames = tree.GetLeafNames();

            return new List<(string, string)>()
            {
                /// <param name="Node:">
                /// 此参数决定要高亮的节点。如果只选中一个节点，则高亮该节点；如果选中多个节点，则高亮它们的最近共同祖先（LCA）。
                /// 节点根据其 `Name` 选择。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),

                ("Appearance", "Group:4"),

                /// <param name="Stroke colour:">
                /// 此颜色用于描边高亮形状的轮廓。
                /// </param>
                ( "Stroke colour:", "Colour:[0,0,0,0]" ),
                
                /// <param name="Stroke thickness:">
                /// 高亮形状轮廓的粗细。
                /// </param>
                ( "Stroke thickness:", "NumericUpDown:1[\"0\",\"Infinity\"]" ),
                
                /// <param name="Line dash:">
                /// 绘制高亮形状轮廓时使用的线条虚线。
                /// </param>
                ( "Line dash:", "Dash:[0,0,0]"),
                
                /// <param name="Fill colour:">
                /// 此颜色用于填充高亮形状。
                /// </param>
                ( "Fill colour:", "Colour:[128,185,217,255]" ),

                ( "Margins", "Group:4" ),

                /// <param name="Left:">
                /// 高亮形状的左边距。如果树使用圆形坐标绘制，则此边距对应于内半径。
                /// 
                /// 如果树使用径向坐标绘制，则此设置无效。
                /// </param>
                ( "Left:", "NumericUpDown:5[\"-Infinity\",\"Infinity\"]" ),
                
                /// <param name="Top:">
                /// 高亮形状的上边距。如果树使用圆形坐标绘制，则此边距对应于起始角度。
                /// 
                /// 如果树使用径向坐标绘制，则此设置无效。
                /// </param>
                ( "Top:", "NumericUpDown:5[\"-Infinity\",\"Infinity\"]" ),
                
                /// <param name="Right:">
                /// 高亮形状的右边距。如果树使用圆形坐标绘制，则此边距对应于外半径。
                /// 
                /// 如果树使用径向坐标绘制，则此设置无效。
                /// </param>
                ( "Right:", "NumericUpDown:5[\"-Infinity\",\"Infinity\"]" ),
                
                /// <param name="Bottom:">
                /// 高亮形状的下边距。如果树使用圆形坐标绘制，则此边距对应于结束角度。
                /// 
                /// 如果树使用径向坐标绘制，则此设置无效。
                /// </param>
                ( "Bottom:", "NumericUpDown:5[\"-Infinity\",\"Infinity\"]" ),

                ( "Radial coordinates", "Group:3" ),
                
                /// <param name="Mode:">
                /// 决定在径向坐标绘制的树中绘制高亮形状所用的算法。如果选定值为 `Leaf points`，则高亮路径紧密包络所选节点的后代，
                /// 且无法指定边距（因为路径可能不是凸的）。如果选定值为 `Convex hull`，则改用所选节点下方所有点的坐标凸包。
                /// 此时可以指定边距。
                /// 
                /// 如果树不是使用径向坐标绘制，则此设置无效。
                /// </param>
                ( "Mode:", "ComboBox:1[\"Leaf points\",\"Convex hull\"]" ),
                
                /// <param name="Margin:">
                /// 在径向坐标绘制的树中高亮所选节点后代的凸包时使用的边距。
                /// 如果树不是使用径向坐标绘制，或者[模式](#模式)设置为 `Leaf points`，则此参数不可用。
                /// 
                /// 如果树不是使用径向坐标绘制，则此设置无效。
                /// </param>
                ( "Margin:", "NumericUpDown:5[\"0\",\"Infinity\"]" ),
                
                /// <param name="Margin balance:">
                /// <![CDATA[
                /// 此参数决定应用于凸包的边距平衡。如果参数值为 0.5，则节点根侧和叶侧的边距相同。
                /// 如果值 &lt; 0.5，则节点根侧的边距大于叶侧；如果值 &gt; 0.5，则节点叶侧的边距大于根侧。
                /// 例如，当希望靠近树梢的一侧具有较大边距，而所选节点自身位置的边距较小时，调整此参数会很有用
                /// （可能是因为附近有其他枝，容易造成混淆）。
                /// 
                /// 如果树不是使用径向坐标绘制，则此设置无效。
                /// ]]>
                /// </param>
                ( "Margin balance:", "Slider:0.5[\"0\",\"1\"]" ),
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>();


            if ((int)currentParameterValues["Mode:"] == 0)
            {
                controlStatus["Margin:"] = ControlStatus.Hidden;
                controlStatus["Margin balance:"] = ControlStatus.Hidden;
            }
            else
            {
                controlStatus["Margin:"] = ControlStatus.Enabled;
                controlStatus["Margin balance:"] = ControlStatus.Enabled;
            }


            return true;
        }


        public static Point[] PlotAction(TreeNode tree, Dictionary<string, object> parameterValues, Dictionary<string, Point> coordinates, Graphics graphics)
        {
            string[] nodeElements = (string[])parameterValues["Node:"];

            TreeNode node = tree.GetLastCommonAncestor(nodeElements);

            if (node == null)
            {
                throw new Exception("找不到请求的节点！如果更改了某些节点的 Name，请重新选择该节点！");
            }


            Colour stroke = (Colour)parameterValues["Stroke colour:"];
            Colour fill = (Colour)parameterValues["Fill colour:"];
            double lineWidth = (double)parameterValues["Stroke thickness:"];
            LineDash dash = (LineDash)parameterValues["Line dash:"];
            double marginLeft = (double)parameterValues["Left:"];
            double marginRight = (double)parameterValues["Right:"];
            double marginTop = (double)parameterValues["Top:"];
            double marginBottom = (double)parameterValues["Bottom:"];

            bool convexHull = (int)parameterValues["Mode:"] == 1;
            double margin = (double)parameterValues["Margin:"];
            double marginBalance = 1 - (double)parameterValues["Margin balance:"];


            double ptMinX = double.MaxValue;
            double ptMaxX = double.MinValue;
            double ptMinY = double.MaxValue;
            double ptMaxY = double.MinValue;

            bool anyMaxMin = false;

            void updateMaxMin(Point pt)
            {
                anyMaxMin = true;
                ptMinX = Math.Min(ptMinX, pt.X);
                ptMaxX = Math.Max(ptMaxX, pt.X);
                ptMinY = Math.Min(ptMinY, pt.Y);
                ptMaxY = Math.Max(ptMaxY, pt.Y);
            }

            GraphicsPath pth = new GraphicsPath();

            if (fill.A > 0 || (stroke.A > 0 && lineWidth > 0))
            {

                if (coordinates.TryGetValue("95b61284-b870-48b9-b51c-3276f7d89df1", out Point scale))
                {
                    // Radial coordinates

                    if (node.Children.Count == 0)
                    {
                        pth.Arc(coordinates[node.Id], margin, 0, 2 * Math.PI);
                        pth.Close();
                    }
                    else
                    {
                        Point nodePoint = coordinates[node.Id];

                        List<Point> points = new List<Point>();

                        double maxDistance = double.MinValue;

                        if (convexHull)
                        {
                            foreach (TreeNode child in node.GetChildrenRecursiveLazy())
                            {
                                Point pt = coordinates[child.Id];
                                points.Add(pt);

                                maxDistance = Math.Max(maxDistance, new Point(pt.X - nodePoint.X, pt.Y - nodePoint.Y).Modulus());
                            }

                            points = CreateConvexHull(points);
                        }
                        else
                        {
                            margin = 0;
                            points.Add(nodePoint);
                            foreach (TreeNode leaf in node.GetLeaves())
                            {
                                points.Add(coordinates[leaf.Id]);
                            }
                        }

                        if (margin > 0)
                        {
                            List<Point> pathWithMargin = new List<Point>();

                            for (int i = 0; i < points.Count; i++)
                            {
                                Point start = points[i];
                                Point end = points[(i + 1) % points.Count];

                                Point direction = new Point(end.X - start.X, end.Y - start.Y);
                                double length = direction.Modulus();

                                direction = new Point(direction.X / length, direction.Y / length);
                                Point normal = new Point(direction.Y, -direction.X);

                                double startDistance = Math.Sqrt((start.X - nodePoint.X) * (start.X - nodePoint.X) + (start.Y - nodePoint.Y) * (start.Y - nodePoint.Y));
                                double endDistance = Math.Sqrt((end.X - nodePoint.X) * (end.X - nodePoint.X) + (end.Y - nodePoint.Y) * (end.Y - nodePoint.Y));

                                double startWeight = Math.Min(1, ((1 - marginBalance) * (1 - startDistance / maxDistance) + marginBalance * startDistance / maxDistance) / Math.Max(marginBalance, 1 - marginBalance));
                                double endWeight = Math.Min(1, ((1 - marginBalance) * (1 - endDistance / maxDistance) + marginBalance * endDistance / maxDistance) / Math.Max(marginBalance, 1 - marginBalance));

                                pathWithMargin.Add(new Point(start.X + normal.X * margin * startWeight, start.Y + normal.Y * margin * startWeight));
                                pathWithMargin.Add(new Point(end.X + normal.X * margin * endWeight, end.Y + normal.Y * margin * endWeight));
                            }



                            for (int i = 0; i < pathWithMargin.Count; i += 2)
                            {
                                if (i == 0)
                                {
                                    pth.MoveTo(pathWithMargin[i]);
                                    pth.LineTo(pathWithMargin[i + 1]);

                                    updateMaxMin(pathWithMargin[i]);
                                    updateMaxMin(pathWithMargin[i + 1]);
                                }
                                else
                                {
                                    Point previousDirection = new Point(pathWithMargin[i - 1].X - pathWithMargin[i - 2].X, pathWithMargin[i - 1].Y - pathWithMargin[i - 2].Y);
                                    double prevDirMod = previousDirection.Modulus();
                                    previousDirection = new Point(previousDirection.X / prevDirMod, previousDirection.Y / prevDirMod);

                                    Point currentDirection = new Point(pathWithMargin[i + 1].X - pathWithMargin[i].X, pathWithMargin[i + 1].Y - pathWithMargin[i].Y);
                                    double currDirMod = currentDirection.Modulus();
                                    currentDirection = new Point(currentDirection.X / currDirMod, currentDirection.Y / currDirMod);

                                    double t = ((pathWithMargin[i].X - pathWithMargin[i - 2].X) * currentDirection.Y - (pathWithMargin[i].Y - pathWithMargin[i - 2].Y) * currentDirection.X) / (previousDirection.X * currentDirection.Y - previousDirection.Y * currentDirection.X);

                                    Point vertex = new Point(pathWithMargin[i - 2].X + t * previousDirection.X, pathWithMargin[i - 2].Y + t * previousDirection.Y);

                                    pth.CubicBezierTo(vertex, vertex, pathWithMargin[i]);
                                    pth.LineTo(pathWithMargin[i + 1]);

                                    updateMaxMin(vertex);
                                    updateMaxMin(pathWithMargin[i]);
                                    updateMaxMin(pathWithMargin[i + 1]);
                                }

                                if (i == pathWithMargin.Count - 2)
                                {
                                    Point previousDirection = new Point(pathWithMargin[i + 1].X - pathWithMargin[i].X, pathWithMargin[i + 1].Y - pathWithMargin[i].Y);
                                    double prevDirMod = previousDirection.Modulus();
                                    previousDirection = new Point(previousDirection.X / prevDirMod, previousDirection.Y / prevDirMod);

                                    Point currentDirection = new Point(pathWithMargin[1].X - pathWithMargin[0].X, pathWithMargin[1].Y - pathWithMargin[0].Y);
                                    double currDirMod = currentDirection.Modulus();
                                    currentDirection = new Point(currentDirection.X / currDirMod, currentDirection.Y / currDirMod);

                                    double t = ((pathWithMargin[0].X - pathWithMargin[i].X) * currentDirection.Y - (pathWithMargin[0].Y - pathWithMargin[i].Y) * currentDirection.X) / (previousDirection.X * currentDirection.Y - previousDirection.Y * currentDirection.X);

                                    Point vertex = new Point(pathWithMargin[i].X + t * previousDirection.X, pathWithMargin[i].Y + t * previousDirection.Y);

                                    pth.CubicBezierTo(vertex, vertex, pathWithMargin[0]);

                                    updateMaxMin(vertex);
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < points.Count; i++)
                            {
                                pth.LineTo(points[i]);
                                updateMaxMin(points[i]);
                            }
                        }
                        pth.Close();
                    }
                }
                else if (coordinates.TryGetValue("68e25ec6-5911-4741-8547-317597e1b792", out scale))
                {
                    // Rectangular coordinates

                    double scaleMod = scale.Modulus();
                    scale = new Point(scale.X / scaleMod, scale.Y / scaleMod);
                    Point perpScale = new Point(-scale.Y, scale.X);
                    Point nodePoint = coordinates[node.Id];

                    double minX = double.MaxValue;
                    double minY = double.MaxValue;
                    double maxX = double.MinValue;
                    double maxY = double.MinValue;

                    foreach (TreeNode child in node.GetChildrenRecursiveLazy())
                    {
                        Point pt = coordinates[child.Id];
                        double x = (pt.X - nodePoint.X) * scale.X + (pt.Y - nodePoint.Y) * scale.Y;
                        double y = (pt.X - nodePoint.X) * perpScale.X + (pt.Y - nodePoint.Y) * perpScale.Y;

                        minX = Math.Min(minX, x);
                        minY = Math.Min(minY, y);
                        maxX = Math.Max(maxX, x);
                        maxY = Math.Max(maxY, y);
                    }

                    minX -= marginLeft;
                    minY -= marginTop;
                    maxX += marginRight;
                    maxY += marginBottom;

                    pth.MoveTo(nodePoint.X + minX * scale.X + minY * perpScale.X, nodePoint.Y + minX * scale.Y + minY * perpScale.Y);
                    pth.LineTo(nodePoint.X + maxX * scale.X + minY * perpScale.X, nodePoint.Y + maxX * scale.Y + minY * perpScale.Y);
                    pth.LineTo(nodePoint.X + maxX * scale.X + maxY * perpScale.X, nodePoint.Y + maxX * scale.Y + maxY * perpScale.Y);
                    pth.LineTo(nodePoint.X + minX * scale.X + maxY * perpScale.X, nodePoint.Y + minX * scale.Y + maxY * perpScale.Y);
                    pth.Close();

                    updateMaxMin(new Point(nodePoint.X + minX * scale.X + minY * perpScale.X, nodePoint.Y + minX * scale.Y + minY * perpScale.Y));
                    updateMaxMin(new Point(nodePoint.X + maxX * scale.X + minY * perpScale.X, nodePoint.Y + maxX * scale.Y + minY * perpScale.Y));
                    updateMaxMin(new Point(nodePoint.X + maxX * scale.X + maxY * perpScale.X, nodePoint.Y + maxX * scale.Y + maxY * perpScale.Y));
                    updateMaxMin(new Point(nodePoint.X + minX * scale.X + maxY * perpScale.X, nodePoint.Y + minX * scale.Y + maxY * perpScale.Y));
                }
                else if (coordinates.TryGetValue("92aac276-3af7-4506-a263-7220e0df5797", out scale))
                {
                    // Circular coordinates

                    List<TreeNode> leaves = node.GetLeaves();

                    Point p1 = coordinates[leaves[0].Id];
                    Point p2 = coordinates[leaves[^1].Id];

                    double minR = double.MaxValue;
                    double maxR = 0;

                    foreach (TreeNode child in node.GetChildrenRecursiveLazy())
                    {
                        Point pt = coordinates[child.Id];
                        double r = pt.Modulus();
                        double theta = Math.Atan2(pt.Y, pt.X);

                        minR = Math.Min(minR, r);
                        maxR = Math.Max(maxR, r);

                        updateMaxMin(coordinates[child.Id]);
                        updateMaxMin(new Point((r - marginLeft) * Math.Cos(theta), (r - marginLeft) * Math.Sin(theta)));
                        updateMaxMin(new Point((r + marginRight) * Math.Cos(theta), (r + marginRight) * Math.Sin(theta)));
                    }

                    double d1 = Math.Atan2(p1.Y, p1.X);
                    double d2 = Math.Atan2(p2.Y, p2.X);

                    if (d2 < d1)
                    {
                        d2 += 2 * Math.PI;
                    }

                    while (d1 < 0)
                    {
                        d1 += 2 * Math.PI;
                        d2 += 2 * Math.PI;
                    }

                    if (d2 > d1 + 2 * Math.PI)
                    {
                        d1 = 0.0001;
                        d2 = 2 * Math.PI + 0.0001;
                    }

                    minR -= marginLeft;
                    maxR += marginRight;
                    d1 -= marginTop / ((minR + maxR) * 0.5);
                    d2 += marginBottom / ((minR + maxR) * 0.5);

                    pth.MoveTo(minR * Math.Cos(d1), minR * Math.Sin(d1));
                    pth.Arc(new Point(0, 0), minR, d1, d2);
                    pth.LineTo(maxR * Math.Cos(d2), maxR * Math.Sin(d2));
                    pth.Arc(new Point(0, 0), maxR, d2, d1);
                    pth.Close();

                    updateMaxMin(new Point(minR * Math.Cos(d1), minR * Math.Sin(d1)));
                    updateMaxMin(new Point(maxR * Math.Cos(d1), maxR * Math.Sin(d1)));
                    updateMaxMin(new Point(maxR * Math.Cos(d2), maxR * Math.Sin(d2)));
                    updateMaxMin(new Point(minR * Math.Cos(d2), minR * Math.Sin(d2)));
                }


                if (fill.A > 0)
                {
                    graphics.FillPath(pth, fill, tag: node.Id);
                }

                if (stroke.A > 0 && lineWidth > 0)
                {
                    graphics.StrokePath(pth, stroke, lineWidth, lineJoin: LineJoins.Round, lineDash: dash, tag: node.Id);
                }
            }


            if (anyMaxMin)
            {
                return new Point[] { new Point(ptMinX - lineWidth, ptMinY - lineWidth), new Point(ptMaxX + lineWidth, ptMaxY + lineWidth) };
            }
            else
            {
                return new Point[] { new Point(), new Point() };
            }
        }

        private static bool Equal(this Point p1, Point p2)
        {
            return p1.X == p2.X && p1.Y == p2.Y;
        }

        private static double Determinant(Point p1, Point p2, Point x)
        {
            return (p2.X - p1.X) * (x.Y - p1.Y) - (p2.Y - p1.Y) * (x.X - p1.X);
        }

        private static bool IsCompatible(Point p1, Point p2, List<Point> points)
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (Determinant(p1, p2, points[i]) < 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static List<Point> CreateConvexHull(List<Point> points)
        {
            List<Point> workingPoints = new List<Point>(points);
            workingPoints.Sort((a, b) => a.X == b.X ? a.Y.CompareTo(b.Y) : (a.X > b.X ? 1 : -1));

            List<Point> actualPoints = new List<Point>(workingPoints.Count);

            for (int i = 0; i < workingPoints.Count; i++)
            {
                if (actualPoints.Count == 0 || !actualPoints[^1].Equal(workingPoints[i]))
                {
                    actualPoints.Add(workingPoints[i]);
                }
            }

            workingPoints = actualPoints;

            List<Point> hull = new List<Point>() { workingPoints[0] };

            bool closed = false;

            while (!closed)
            {
                Point currentEnd = hull[^1];

                for (int i = 0; i < workingPoints.Count; i++)
                {
                    if (!currentEnd.Equal(workingPoints[i]))
                    {
                        if (IsCompatible(currentEnd, workingPoints[i], points))
                        {
                            hull.Add(workingPoints[i]);
                            break;
                        }
                    }
                }

                closed = hull[0].Equal(hull[^1]);
            }

            hull.RemoveAt(hull.Count - 1);

            return hull;
        }
    }
}

