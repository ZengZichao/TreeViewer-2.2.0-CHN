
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
using System.Linq;
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;

namespace BranchExtensions
{
    /// <summary>
    /// 此模块可用于“延伸”树的分支（例如，确保所有分支无论长度如何，都终止于距原点相同的位置）。延伸的终点位置可根据固定参考或节点位置指定。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 使用矩形坐标或圆形坐标时，可使用此模块确保树的所有分支无论分支长度如何，都终止于距原点相同的位置。
    /// 
    /// 为此，请将[终点锚点](#终点锚点)设为 `原点`，然后将[终点](#终点)偏移设为 x 轴上合适的点（即 x 坐标足够大，y 坐标为 0）。尝试不同的 x 坐标值，以获得合适的距离。
    /// </description>

    public static class MyModule
    {
        public const string Name = "分支延伸";
        public const string HelpText = "延伸末端分支。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.1.1");
        public const string Id = "fb385719-b376-49b0-8e99-aab7cf641966";
        public const ModuleTypes ModuleType = ModuleTypes.Plotting;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACFSURBVDhPpZI7EoAgDETB8XQ23oXeyp670Hg9nDBZBhOUj69JKBJ2k1hTwTkXOTXee7sdIb2vc6/mirJBi4cC+TOnnywcM72FQDUApAaKyCv8yjz9NiMdZAWjheDVQi8rx4xcYfMOymFN86eBskDIrXxaIKSCEUXqDsDsWhPDCiT9MwjxBkg2apg5bXDpAAAAAElFTkSuQmCC";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAC+SURBVEhL1ZXBDsIwCIbp4tN58V16N2q89128+HqzVGawFuYKPexLNkaTMfr/NAugEGO85nB5ZwAppXA8P2ZK4Xk/lfe1tQlvCp/iQ8g7mPGitIsfiWpZEJSGHjfTkshVFtEDS9ecA0WVxYfuKULdBUNvFLspX2sUdpPoywOvopy1g2ZGNFmSrcvkCrOxnMA73aUH04iuOepJzvLt5H+ARrfGUlrfQtnOWhGLT4tErrP/N24SSdTFR0yRUTqAF2omeii0IfLlAAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADSSURBVFhH7ZUxDsIwDEVTxOlYuEt2BIg9d2HheqUpIUSugl3kbyPEk1orGZra/v4ZgpAY42kKx8fqRUpp/sbucB3njcLtshftb/JLyOJwU6YKjPkpSzXWVABCVwNcz7V4VwGTnrMtyBlrZ93iroFtiWLoJFj6wLlEVWpvrVRPaSvg4nSLFqBVT3Gfgv8PsD7A3YBIH4DMPWXoOZsV7hqo5Epw/Ubw/VPwhLsrEFNAwd4VnAZQGnHXQJ15aXbaPtFWwMT5Pub3NcDRy97SBwAaCeEOlbh6iimUHe4AAAAASUVORK5CYII=";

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
            return new List<(string, string)>()
            {
                ( "Position", "Group:4"),
                
                /// <param name="方向参考:">
                /// 此参数用于确定分支延伸的方向。如果值为 `水平`，则分支延伸为水平方向；如果值为 `分支`，则延伸沿分支的方向进行。
                /// </param>
                ( "Orientation reference:", "ComboBox:1[\"水平\",\"分支\"]" ),
                
                /// <param name="起点:">
                /// 分支延伸起点相对于作为其来源的末端节点的偏移。x 坐标对应参考轴（即水平方向或沿分支方向），y 坐标对应垂直于参考轴的方向。
                /// </param>
                ( "Start:", "Point:[0,0]" ),
                
                /// <param name="终点锚点:">
                /// 分支延伸终点的锚点，用于确定计算[终点](#终点)偏移时所依据的点。如果值为 `节点`，则锚点对应作为分支延伸来源的节点。
                /// 如果值为 `原点`，且坐标模块为圆形坐标，则锚点对应根节点；如果坐标模块为矩形坐标，则锚点对应该节点沿树生长方向投影到一条过根节点且垂直于生长方向的直线上所得的投影点。
                /// </param>
                ( "End anchor:", "ComboBox:0[\"节点\",\"原点\"]" ),
                
                /// <param name="终点:">
                /// 分支延伸终点相对于[终点锚点](#终点锚点)的偏移。x 坐标对应参考轴（即水平方向或沿分支方向），y 坐标对应垂直于参考轴的方向。
                /// </param>
                ( "End:", "Point:[0,0]" ),

                ( "Appearance", "Group:6"),
                
                /// <param name="按节点自动设置描边颜色">
                /// 如果勾选此复选框，则每段分支延伸的颜色将通过算法以伪随机方式确定，使颜色分布美观且可复现，同一棵树多次渲染时结果相同。
                /// </param>
                ( "Auto stroke colour by node", "CheckBox:false"),
                
                /// <param name="线条不透明度:">
                /// 启用[按节点自动设置描边颜色](#按节点自动设置描边颜色)时所使用颜色的不透明度。
                /// </param>
                ( "Line opacity:", "Slider:1[\"0\",\"1\",\"{0:P0}\"]"),
                
                /// <param name="线条颜色:">
                /// 禁用[按节点自动设置描边颜色](#按节点自动设置描边颜色)时用于绘制分支延伸的颜色。该颜色可根据树中节点的属性值确定。
                /// 对于没有指定属性或属性值无效的节点，将使用默认值。默认用于确定颜色的属性是 `Color`。
                /// </param>
                ( "Line colour:", "ColourByNode:[" + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToColour[0]) + ",\"Color\",\"String\",\"0\",\"0\",\"0\",\"255\",\"true\"]" ),
                
                /// <param name="线宽:">
                /// 分支延伸的粗细。该值可根据树中节点的属性值确定。对于没有指定属性或属性值无效的节点，将使用默认值。默认用于确定分支粗细的属性是 `Thickness`。
                /// </param>
                ( "Line weight:", "NumericUpDownByNode:1[\"0\",\"Infinity\"," + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToDouble[1]) + ",\"Thickness\",\"Number\",\"true\"]" ),
                
                /// <param name="线端类型:">
                /// 绘制分支延伸时所使用的线端类型。
                /// </param>
                ( "Line cap:", "ComboBox:1[\"平头\",\"圆形\",\"方形\"]" ),
                
                /// <param name="虚线样式:">
                /// 绘制分支延伸时所使用的虚线样式。
                /// </param>
                ( "Line dash:", "Dash:[0,0,0]"),
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();

            if ((bool)currentParameterValues["Auto stroke colour by node"])
            {
                controlStatus.Add("Line opacity:", ControlStatus.Enabled);
                controlStatus.Add("Line colour:", ControlStatus.Hidden);
            }
            else
            {
                controlStatus.Add("Line opacity:", ControlStatus.Hidden);
                controlStatus.Add("Line colour:", ControlStatus.Enabled);
            }

            parametersToChange = new Dictionary<string, object>() { };

            return true;
        }

        public static Point[] PlotAction(TreeNode tree, Dictionary<string, object> parameterValues, Dictionary<string, Point> coordinates, Graphics graphics)
        {
            List<TreeNode> nodes = tree.GetChildrenRecursive();

            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            void updateMaxMin(Point pt)
            {
                minX = Math.Min(minX, pt.X);
                maxX = Math.Max(maxX, pt.X);
                minY = Math.Min(minY, pt.Y);
                maxY = Math.Max(maxY, pt.Y);
            }

            static double distance(Point p1, Point p2)
            {
                return Math.Sqrt((p1.X - p2.X) * (p1.X - p2.X) + (p1.Y - p2.Y) * (p1.Y - p2.Y));
            };

            static Point sumPoint(Point p1, Point p2)
            {
                return new Point(p1.X + p2.X, p1.Y + p2.Y);
            }

            static Point subtractPoint(Point p1, Point p2)
            {
                return new Point(p1.X - p2.X, p1.Y - p2.Y);
            }

            static Point multiplyPoint(Point p1, double scale)
            {
                return new Point(p1.X * scale, p1.Y * scale);
            }

            int reference = (int)parameterValues["Orientation reference:"];

            int branchReference;

            if (coordinates.TryGetValue("68e25ec6-5911-4741-8547-317597e1b792", out _))
            {
                // Rectangular coordinates
                branchReference = 0;
            }
            else if (coordinates.TryGetValue("d0ab64ba-3bcd-443f-9150-48f6e85e97f3", out _))
            {
                // Circular coordinates
                branchReference = 2;
            }
            else
            {
                // Radial coordinates
                branchReference = 1;
            }

            int endAnchor = (int)parameterValues["End anchor:"];

            Point deltaStart = (Point)parameterValues["Start:"];
            Point deltaEnd = (Point)parameterValues["End:"];

            bool autoStroke = (bool)parameterValues["Auto stroke colour by node"];
            double strokeOpacity = (double)parameterValues["Line opacity:"];

            ColourFormatterOptions Stroke = (ColourFormatterOptions)parameterValues["Line colour:"];
            Colour defaultStroke = Stroke.DefaultColour;
            Func<object, Colour?> strokeFormatter = Stroke.Formatter;

            NumberFormatterOptions WeightFO = (NumberFormatterOptions)parameterValues["Line weight:"];
            double defaultWeight = WeightFO.DefaultValue;
            Func<object, double?> weightFormatter = WeightFO.Formatter;

            LineCaps cap = (LineCaps)(int)parameterValues["Line cap:"];
            LineJoins join = (LineJoins)(2 - (int)parameterValues["Line cap:"]);
            LineDash dash = (LineDash)parameterValues["Line dash:"];

            Point rootPoint = coordinates[Modules.RootNodeId];
            coordinates.TryGetValue("", out Point circularCenter);

            foreach (TreeNode node in nodes)
            {
                if (node.Children.Count == 0)
                {
                    Colour strokeColour = defaultStroke;

                    if (!autoStroke)
                    {
                        if (node.Attributes.TryGetValue(Stroke.AttributeName, out object strokeAttributeObject) && strokeAttributeObject != null)
                        {
                            strokeColour = strokeFormatter(strokeAttributeObject) ?? defaultStroke;
                        }
                    }
                    else
                    {
                        strokeColour = Modules.AutoColour(node).WithAlpha(strokeOpacity);
                    }

                    double weight = defaultWeight;

                    if (node.Attributes.TryGetValue(WeightFO.AttributeName, out object weightAttributeObject) && weightAttributeObject != null)
                    {
                        weight = weightFormatter(weightAttributeObject) ?? defaultWeight;
                    }

                    Point startPoint = coordinates[node.Id];
                    Point angleStartPoint = startPoint;
                    double referenceStartAngle = 0;

                    if (reference == 0)
                    {

                    }
                    else
                    {
                        //Rectangular
                        if (branchReference == 0)
                        {
                            if (node.Parent != null)
                            {
                                Point parentPoint = coordinates[node.Parent.Id];

                                Point pA = coordinates[node.Parent.Children[0].Id];
                                Point pB = coordinates[node.Parent.Children[^1].Id];

                                double numerator = pA.Y + pB.Y - 2 * parentPoint.Y;
                                double denominator = pA.X + pB.X - 2 * parentPoint.X;

                                Point rectAnglePoint;

                                if (Math.Abs(numerator) > 1e-5 && Math.Abs(denominator) > 1e-5)
                                {
                                    double m = numerator / denominator;

                                    double x = (m * (parentPoint.Y - startPoint.Y + m * startPoint.X) + parentPoint.X) / (m * m + 1);
                                    double y = parentPoint.Y - (x - parentPoint.X) / m;

                                    rectAnglePoint = new Point(x, y);
                                }
                                else if (Math.Abs(numerator) > 1e-5)
                                {
                                    rectAnglePoint = new Point(startPoint.X, parentPoint.Y);
                                }
                                else if (Math.Abs(denominator) > 1e-5)
                                {
                                    rectAnglePoint = new Point(parentPoint.X, startPoint.Y);
                                }
                                else
                                {
                                    rectAnglePoint = startPoint;
                                }

                                if (reference == 1)
                                {
                                    referenceStartAngle = Math.Atan2(startPoint.Y - rectAnglePoint.Y, startPoint.X - rectAnglePoint.X);
                                }
                            }
                            else
                            {
                                Point parentPoint = coordinates[Modules.RootNodeId];

                                if (reference == 1)
                                {
                                    referenceStartAngle = Math.Atan2(startPoint.Y - parentPoint.Y, startPoint.X - parentPoint.X);
                                }
                            }
                        }
                        //Radial
                        else if (branchReference == 1)
                        {
                            Point parentPoint;

                            if (node.Parent != null)
                            {
                                parentPoint = coordinates[node.Parent.Id];
                            }
                            else
                            {
                                parentPoint = coordinates[Modules.RootNodeId];
                            }

                            if (reference == 1)
                            {
                                referenceStartAngle = Math.Atan2(startPoint.Y - parentPoint.Y, startPoint.X - parentPoint.X);
                            }

                        }
                        //Circular
                        else if (branchReference == 2)
                        {
                            Point parentPoint;

                            if (node.Parent != null)
                            {
                                parentPoint = coordinates[node.Parent.Id];
                            }
                            else
                            {
                                parentPoint = coordinates[Modules.RootNodeId];
                            }

                            double myRadius = distance(startPoint, circularCenter);
                            double parentRadius = distance(parentPoint, circularCenter);

                            Point realElbowPoint = sumPoint(startPoint, multiplyPoint(subtractPoint(circularCenter, startPoint), (myRadius - parentRadius) / myRadius));

                            if (reference == 1)
                            {
                                referenceStartAngle = Math.Atan2(startPoint.Y - realElbowPoint.Y, startPoint.X - realElbowPoint.X);
                            }
                        }
                    }

                    Point endPoint = coordinates[node.Id];
                    Point angleEndPoint = startPoint;
                    double referenceEndAngle = 0;


                    if (reference == 0)
                    {

                    }
                    else
                    {
                        //Rectangular
                        if (branchReference == 0)
                        {
                            if (node.Parent != null)
                            {
                                Point parentPoint = coordinates[node.Parent.Id];

                                Point pA = coordinates[node.Parent.Children[0].Id];
                                Point pB = coordinates[node.Parent.Children[^1].Id];

                                double numerator = pA.Y + pB.Y - 2 * parentPoint.Y;
                                double denominator = pA.X + pB.X - 2 * parentPoint.X;

                                Point rectAnglePoint;

                                if (Math.Abs(numerator) > 1e-5 && Math.Abs(denominator) > 1e-5)
                                {
                                    double m = numerator / denominator;

                                    double x = (m * (parentPoint.Y - endPoint.Y + m * endPoint.X) + parentPoint.X) / (m * m + 1);
                                    double y = parentPoint.Y - (x - parentPoint.X) / m;

                                    rectAnglePoint = new Point(x, y);
                                }
                                else if (Math.Abs(numerator) > 1e-5)
                                {
                                    rectAnglePoint = new Point(endPoint.X, parentPoint.Y);
                                }
                                else if (Math.Abs(denominator) > 1e-5)
                                {
                                    rectAnglePoint = new Point(parentPoint.X, endPoint.Y);
                                }
                                else
                                {
                                    rectAnglePoint = endPoint;
                                }

                                if (reference == 1)
                                {
                                    referenceEndAngle = Math.Atan2(endPoint.Y - rectAnglePoint.Y, endPoint.X - rectAnglePoint.X);
                                }

                                if (endAnchor == 1)
                                {
                                    Point branchVector = new Point(Math.Cos(referenceEndAngle), Math.Sin(referenceEndAngle));

                                    double d = (rootPoint.X - endPoint.X) * branchVector.X + (rootPoint.Y - endPoint.Y) * branchVector.Y;

                                    Point proj = new Point(endPoint.X + d * branchVector.X, endPoint.Y + d * branchVector.Y);

                                    angleEndPoint = new Point(-endPoint.X + proj.X * 2, -endPoint.Y + proj.Y * 2);
                                }
                            }
                            else
                            {
                                Point parentPoint = coordinates[Modules.RootNodeId];

                                if (endAnchor == 1)
                                {
                                    angleEndPoint = new Point(-endPoint.X + parentPoint.X * 2, -endPoint.Y + parentPoint.Y * 2);
                                }

                                if (reference == 1)
                                {
                                    referenceEndAngle = Math.Atan2(endPoint.Y - parentPoint.Y, endPoint.X - parentPoint.X);
                                }
                            }
                        }
                        //Radial
                        else if (branchReference == 1)
                        {
                            Point parentPoint;

                            if (node.Parent != null)
                            {
                                parentPoint = coordinates[node.Parent.Id];
                            }
                            else
                            {
                                parentPoint = coordinates[Modules.RootNodeId];
                            }

                            if (reference == 1)
                            {
                                referenceEndAngle = Math.Atan2(endPoint.Y - parentPoint.Y, endPoint.X - parentPoint.X);
                            }

                        }
                        //Circular
                        else if (branchReference == 2)
                        {
                            Point parentPoint;

                            if (node.Parent != null)
                            {
                                parentPoint = coordinates[node.Parent.Id];
                            }
                            else
                            {
                                parentPoint = coordinates[Modules.RootNodeId];
                            }

                            double myRadius = distance(endPoint, circularCenter);
                            double parentRadius = distance(parentPoint, circularCenter);

                            Point realElbowPoint = sumPoint(endPoint, multiplyPoint(subtractPoint(circularCenter, endPoint), (myRadius - parentRadius) / myRadius));

                            if (endAnchor == 1)
                            {
                                angleEndPoint = new Point(-endPoint.X + circularCenter.X * 2, -endPoint.Y + circularCenter.Y * 2);
                            }

                            if (reference == 1)
                            {
                                referenceEndAngle = Math.Atan2(endPoint.Y - realElbowPoint.Y, endPoint.X - realElbowPoint.X);
                            }
                        }
                    }

                    if (double.IsNaN(referenceStartAngle))
                    {
                        referenceStartAngle = 0;
                    }

                    if (double.IsNaN(referenceEndAngle))
                    {
                        referenceEndAngle = 0;
                    }

                    startPoint = new Point((startPoint.X + angleStartPoint.X) * 0.5 + deltaStart.X * Math.Cos(referenceStartAngle) - deltaStart.Y * Math.Sin(referenceStartAngle), (startPoint.Y + angleStartPoint.Y) * 0.5 + deltaStart.X * Math.Sin(referenceStartAngle) + deltaStart.Y * Math.Cos(referenceStartAngle));
                    endPoint = new Point((endPoint.X + angleEndPoint.X) * 0.5 + deltaEnd.X * Math.Cos(referenceEndAngle) - deltaEnd.Y * Math.Sin(referenceEndAngle), (endPoint.Y + angleEndPoint.Y) * 0.5 + deltaEnd.X * Math.Sin(referenceEndAngle) + deltaEnd.Y * Math.Cos(referenceEndAngle));

                    updateMaxMin(startPoint);
                    updateMaxMin(endPoint);

                    if (strokeColour.A > 0 && weight > 0)
                    {
                        graphics.StrokePath(new GraphicsPath().MoveTo(endPoint).LineTo(startPoint), strokeColour, weight, cap, join, dash, tag: node.Id);
                    }
                }
            }

            return new Point[] { new Point(minX, minY), new Point(maxX, maxY) };
        }
    }
}

