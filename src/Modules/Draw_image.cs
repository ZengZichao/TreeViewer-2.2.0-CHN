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
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using PhyloTree;
using TreeViewer;
using VectSharp;
using VectSharp.SVG;

namespace Draw_image
{
    /// <summary>
    /// 此模块用于绘制已作为附件加载的图像文件。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 更改所选的“图像”或“图像格式”时，“图像大小”文本框会更新为图像的原始大小，
    /// 这有助于为图像确定合适的“宽度”和“高度”。
    /// 
    /// 如果图像为 SVG 格式，则将其作为矢量图像加载。SVG 的大多数功能均受支持，但并非全部功能，
    /// 尤其是渐变不受支持。如果需要嵌入包含不支持功能的图像，必须将其转换为其他格式。
    /// 
    /// 尽管 PDF 和 XPS 是矢量格式，这些格式的图像在绘制到树上之前仍会被栅格化。
    /// “缩放因子”参数可用于确定栅格化的分辨率。
    /// </description>

    public static class MyModule
    {
        public const string Name = "绘制图像";
        public const string HelpText = "绘制图像。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.1.0");
        public const string Id = "a26abc43-1b12-40c9-9e23-bd3de2718829";
        public const ModuleTypes ModuleType = ModuleTypes.Plotting;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAChSURBVDhPYywqKvrPQAkAGUAuAOllgppDEHx9eJDh9eFmMAaxYYBoA749OgRlobKJNgAXINoALjk7KAuVjWHA0n03oCxUwC1vzyBqWwvGIDYMoBgA0rzswC2chmAThxsA0wwC2AzBZTjcAJhmGEBWjM9wvIEIUxztpAEVgQBky/AaAAIwQ7Y2+UFFUAFBA0AAnyFEGQACOA2hNDNRmJ0ZGAB8BdOyhXKg3QAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAD6SURBVEhLtZYhDsIwFIYfCBIUIHAIBJILILgCnmvMY+AswAmwhATBBRCEIBA4BKBIZiB/6VvK1m7d2n7m9S2v/9dmYqtFUfShkEAQCmTXpceJ+Hml13FN9/1CVPSMF8H7dqD4cRFrVPSMnxvIcEbtvQganYFc/VB7L4Jmb5SEoqJn/Nyg3afWcErd8UxU9IwXQR5GwXJ7kis3tAKEr3ZnL5KMgMOBrSRv5k+ghjNFEt5jmkkEunDGFKDuMc0kAlM4kw7QHUgn0b5kE2qA6UBpSSkB4IDNfCKfZFHlpQXARsJUEgBbSWUBsJE4CUCRxFkAciWhP/qBf1uIvh3/VWmXLP3CAAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEmSURBVFhH5Ze7DcIwEIYNJdS00LIEIDEAC7BFUtNAnTFgA1rEYwlEBy01tKDf8oFjHNt5HJHgk6IcJ/v+T8ZNGlEUPUSNNNW7Nl4nkCSJbHyLOI7lm/0EbueduB4W8kFtwiqAwPtlr34JWZsSrAJ6OGH2ar+ErAKt7lBVb8weq0C7N0oFokZPh/0vQGBnMJOPGQ5++w6E4BVYbo6q4sEpgPDV9sQqkSlA4aCIROh6q4AeTuSRoP0h6z8EbOFEyFB9f8j6lIArnHANte33SaQEfOGEbahL3iWReQl96ENd4USWRGEBQEOn477quLFJlBIANHQ9n6iOG/OkSguAvBI6lQiAohKVCYAiEpUKgLwSlQuAPBIsAiBUgk0AhEjU/mn271/HQjwBO4zOVKtbBG4AAAAASUVORK5CYII=";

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
                /// <param name="Image file" display="图像文件" />
                ( "Image file", "Group:4"),
                
                /// <param name="Image:" display="图像：">
                /// 此参数用于选择包含图像文件的附件。
                /// </param>
                ( "Image:", "Attachment:" ),
                
                /// <param name="Image format:" display="图像格式：">
                /// 此参数用于选择图像的格式。选择错误的格式会导致图像无法绘制在图中。
                /// </param>
                ( "Image format:", "ComboBox:0[\"SVG\",\"PDF\",\"XPS\",\"CBZ\",\"PNG\",\"JPEG\",\"BMP\",\"GIF\",\"TIFF\",\"PNM\",\"PAM\",\"EPUB\",\"FB2\"]"),
                
                /// <param name="Image size:" display="图像大小：">
                /// 此只读文本框显示图像文件的原始大小（宽度 × 高度）。只有当所选图像格式正确时才会显示。
                /// </param>
                ( "Image size:", "TextBox:" ),

                /// <param name="Scale factor:" display="缩放因子：">
                /// 此参数确定绘制栅格图像时使用的缩放因子。如果图像为 SVG 格式，则此参数无效。
                /// 对于 PDF 和 XPS 等图像格式，此参数确定栅格化的分辨率；因此，增大此值可使绘制的图像更清晰。
                /// </param>
                ( "Scale factor:", "NumericUpDown:1[\"0.001\",\"Infinity\"]" ),

                /// <param name="Position" display="位置" />
                ( "Position", "Group:4"),
                
                /// <param name="Node:" display="节点：">
                /// 此参数确定用作图像定位锚点的节点。如果只选择一个节点，锚点对应该节点；
                /// 如果选择多个节点，锚点对应这些节点的最近共同祖先（LCA）。节点根据其 `Name` 选择。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),
                
                /// <param name="Anchor:" display="锚点：">
                /// 此参数确定图像中心的锚点。如果值为 `节点`，图像中心锚定到对应节点。
                /// 如果值为 `枝中点`，图像中心与连接该节点及其父节点的枝的中点对齐。
                /// 如果值为 `叶节点中心` 或 `原点`，对齐方式取决于当前坐标模块：
                /// 
                /// - `矩形`：计算包含当前节点所有后代叶节点的最小矩形，锚点对应该矩形的中心。
                /// `原点`对应将该节点沿垂直于树生长方向的直线投影所得的投影点，该直线经过根节点。
                /// 通常（即树为水平方向时），这意味着该点的水平坐标与根节点相同，垂直坐标与当前节点相同。
                /// - `径向`：与`矩形`相同，计算包含当前节点所有后代叶节点的最小矩形；`原点`对应根节点。
                /// - `环形`：使用极坐标计算叶节点中心。计算当前节点所有后代叶节点的最小和最大距离及最小和最大角度，
                /// 锚点的距离为最小和最大距离的平均值，角度为最大和最小角度的平均值；`原点`对应根节点。
                /// </param>
                ( "Anchor:", "ComboBox:0[\"节点\",\"枝中点\",\"叶节点中心\",\"原点\"]" ),
                
                /// <param name="Orientation reference:" display="方向参考：">
                /// 此参数确定计算图像中心相对于锚点的偏移时所依据的方向。如果值为 `水平`，
                /// 偏移量的 `X` 坐标对应水平位移，`Y` 坐标对应垂直位移；如果值为 `枝`，
                /// `X` 坐标对应沿枝方向的位移，`Y` 坐标对应垂直于枝方向的位移。
                /// </param>
                ( "Orientation reference:", "ComboBox:1[\"水平\",\"枝\"]" ),
                
                /// <param name="Position:" display="位置：">
                /// 此参数确定图像相对于锚点的偏移。`X` 坐标对应由“方向参考”确定的直线，
                /// `Y` 坐标对应垂直于该直线的方向。
                /// </param>
                ( "Position:", "Point:[0,0]" ),

                /// <param name="Size" display="大小" />
                ( "Size", "Group:2"),
                
                /// <param name="Width:" display="宽度：">
                /// 图像的宽度，以绘图单位表示。为获得最佳效果，宽度与“高度”的比值应与
                /// “图像大小”文本框中显示的图像原始宽度与高度之比相同。
                /// </param>
                ( "Width:", "NumericUpDown:100[\"0\",\"Infinity\"]" ),
                
                /// <param name="Height:" display="高度：">
                /// 图像的高度，以绘图单位表示。为获得最佳效果，“宽度”与高度的比值应与
                /// “图像大小”文本框中显示的图像原始宽度与高度之比相同。
                /// </param>
                ( "Height:", "NumericUpDown:100[\"0\",\"Infinity\"]" ),
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>();

            controlStatus["Scale factor:"] = ((int)currentParameterValues["Image format:"] != 0) ? ControlStatus.Enabled : ControlStatus.Hidden;

            if (currentParameterValues["Image:"] == null)
            {
                controlStatus["Image size:"] = ControlStatus.Hidden;
            }

            if (currentParameterValues["Image:"] != previousParameterValues["Image:"] || (int)currentParameterValues["Image format:"] != (int)previousParameterValues["Image format:"])
            {
                controlStatus["Image size:"] = ControlStatus.Hidden;

                int format = (int)currentParameterValues["Image format:"];
                bool isSvg = format == 0;

                Attachment image = (Attachment)currentParameterValues["Image:"];

                try
                {
                    if (image != null)
                    {
                        byte[] imageBytes = image.GetBytes();

                        if (isSvg)
                        {
                            Parser.ParseImageURI = VectSharp.MuPDFUtils.ImageURIParser.Parser(Parser.ParseSVGURI);

                            Page imagePage;
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                imagePage = Parser.FromStream(ms);
                            }

                            parametersToChange.Add("Image size:", imagePage.Width.ToString(System.Globalization.CultureInfo.InvariantCulture) + "x" + imagePage.Height.ToString(System.Globalization.CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            MuPDFCore.InputFileTypes imageType = (MuPDFCore.InputFileTypes)(format - 1);

                            VectSharp.MuPDFUtils.RasterImageStream imageStream;

                            IntPtr imagePtr = Marshal.AllocHGlobal(imageBytes.Length);
                            Marshal.Copy(imageBytes, 0, imagePtr, imageBytes.Length);

                            try
                            {
                                imageStream = new VectSharp.MuPDFUtils.RasterImageStream(imagePtr, imageBytes.Length, imageType);
                            }
                            catch (Exception ex)
                            {
                                throw ex.InnerException;
                            }
                            finally
                            {
                                Marshal.FreeHGlobal(imagePtr);
                            }

                            parametersToChange.Add("Image size:", imageStream.Width.ToString(System.Globalization.CultureInfo.InvariantCulture) + "x" + imageStream.Height.ToString(System.Globalization.CultureInfo.InvariantCulture));

                            imageStream.Dispose();
                        }
                    }

                    controlStatus["Image size:"] = ControlStatus.Disabled;
                }
                catch
                {
                    controlStatus["Image size:"] = ControlStatus.Hidden;
                }
            }

            return true;
        }

        public static Point[] PlotAction(TreeNode tree, Dictionary<string, object> parameterValues, Dictionary<string, Point> coordinates, Graphics graphics)
        {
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

            int format = (int)parameterValues["Image format:"];
            bool isSvg = format == 0;

            double width = (double)parameterValues["Width:"];
            double height = (double)parameterValues["Height:"];
            double scaleFactor = (double)parameterValues["Scale factor:"];

            string[] nodeElements = (string[])parameterValues["Node:"];

            TreeNode node = tree.GetLastCommonAncestor(nodeElements);

            if (node == null)
            {
                throw new Exception("找不到请求的节点！如果更改了某些节点的名称，请重新选择该节点！");
            }

            int anchor = (int)parameterValues["Anchor:"];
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

            Point delta = (Point)parameterValues["Position:"];

            Point rootPoint = coordinates[Modules.RootNodeId];
            coordinates.TryGetValue("92aac276-3af7-4506-a263-7220e0df5797", out Point circularCenter);

            Point point = coordinates[node.Id];
            Point anglePoint = point;
            double referenceAngle = 0;

            if (reference == 0 && anchor == 0)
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

                            double x = (m * (parentPoint.Y - point.Y + m * point.X) + parentPoint.X) / (m * m + 1);
                            double y = parentPoint.Y - (x - parentPoint.X) / m;

                            rectAnglePoint = new Point(x, y);
                        }
                        else if (Math.Abs(numerator) > 1e-5)
                        {
                            rectAnglePoint = new Point(point.X, parentPoint.Y);
                        }
                        else if (Math.Abs(denominator) > 1e-5)
                        {
                            rectAnglePoint = new Point(parentPoint.X, point.Y);
                        }
                        else
                        {
                            rectAnglePoint = point;
                        }

                        if (reference == 1)
                        {
                            referenceAngle = Math.Atan2(point.Y - rectAnglePoint.Y, point.X - rectAnglePoint.X);
                        }

                        if (anchor == 1)
                        {
                            anglePoint = rectAnglePoint;
                        }
                        else if (anchor == 2)
                        {
                            double minXChild = double.MaxValue;
                            double maxXChild = double.MinValue;
                            double minYChild = double.MaxValue;
                            double maxYChild = double.MinValue;


                            foreach (TreeNode leaf in node.GetLeaves())
                            {
                                Point pt = coordinates[leaf.Id];

                                minXChild = Math.Min(minXChild, pt.X);
                                maxXChild = Math.Max(maxXChild, pt.X);
                                minYChild = Math.Min(minYChild, pt.Y);
                                maxYChild = Math.Max(maxYChild, pt.Y);
                            }

                            point = new Point((minXChild + maxXChild) * 0.5, (minYChild + maxYChild) * 0.5);
                            anglePoint = point;
                        }
                        else if (anchor == 3)
                        {
                            Point branchVector = new Point(Math.Cos(referenceAngle), Math.Sin(referenceAngle));

                            double d = (rootPoint.X - point.X) * branchVector.X + (rootPoint.Y - point.Y) * branchVector.Y;

                            Point proj = new Point(point.X + d * branchVector.X, point.Y + d * branchVector.Y);

                            anglePoint = new Point(-point.X + proj.X * 2, -point.Y + proj.Y * 2);
                        }
                    }
                    else
                    {
                        Point parentPoint = coordinates[Modules.RootNodeId];


                        if (reference == 1)
                        {
                            referenceAngle = Math.Atan2(point.Y - parentPoint.Y, point.X - parentPoint.X);
                        }

                        if (anchor == 1)
                        {
                            anglePoint = parentPoint;
                        }
                        else if (anchor == 2)
                        {
                            double minXChild = double.MaxValue;
                            double maxXChild = double.MinValue;
                            double minYChild = double.MaxValue;
                            double maxYChild = double.MinValue;


                            foreach (TreeNode leaf in node.GetLeaves())
                            {
                                Point pt = coordinates[leaf.Id];

                                minXChild = Math.Min(minXChild, pt.X);
                                maxXChild = Math.Max(maxXChild, pt.X);
                                minYChild = Math.Min(minYChild, pt.Y);
                                maxYChild = Math.Max(maxYChild, pt.Y);
                            }

                            point = new Point((minXChild + maxXChild) * 0.5, (minYChild + maxYChild) * 0.5);
                            anglePoint = point;
                        }
                        else if (anchor == 3)
                        {
                            anglePoint = new Point(-point.X + parentPoint.X * 2, -point.Y + parentPoint.Y * 2);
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

                    if (anchor == 1)
                    {
                        anglePoint = parentPoint;
                    }
                    else if (anchor == 2)
                    {
                        double minXChild = double.MaxValue;
                        double maxXChild = double.MinValue;
                        double minYChild = double.MaxValue;
                        double maxYChild = double.MinValue;


                        foreach (TreeNode leaf in node.GetLeaves())
                        {
                            Point pt = coordinates[leaf.Id];

                            minXChild = Math.Min(minXChild, pt.X);
                            maxXChild = Math.Max(maxXChild, pt.X);
                            minYChild = Math.Min(minYChild, pt.Y);
                            maxYChild = Math.Max(maxYChild, pt.Y);
                        }

                        point = new Point((minXChild + maxXChild) * 0.5, (minYChild + maxYChild) * 0.5);
                        anglePoint = point;
                    }
                    else if (anchor == 3)
                    {
                        point = coordinates[Modules.RootNodeId];
                    }

                    if (reference == 1)
                    {
                        referenceAngle = Math.Atan2(point.Y - parentPoint.Y, point.X - parentPoint.X);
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

                    double myRadius = distance(point, circularCenter);
                    double parentRadius = distance(parentPoint, circularCenter);

                    Point realElbowPoint = sumPoint(point, multiplyPoint(subtractPoint(circularCenter, point), (myRadius - parentRadius) / myRadius));

                    if (anchor == 1)
                    {
                        anglePoint = realElbowPoint;
                    }
                    else if (anchor == 2)
                    {
                        double minR = double.MaxValue;
                        double maxR = double.MinValue;
                        double minTheta = double.MaxValue;
                        double maxTheta = double.MinValue;


                        foreach (TreeNode leaf in node.GetLeaves())
                        {
                            Point pt = coordinates[leaf.Id];

                            double r = pt.Modulus();
                            double theta = Math.Atan2(pt.Y, pt.X);

                            minR = Math.Min(minR, r);
                            maxR = Math.Max(maxR, r);
                            minTheta = Math.Min(minTheta, theta);
                            maxTheta = Math.Max(maxTheta, theta);
                        }

                        point = new Point((minR + maxR) * 0.5 * Math.Cos((minTheta + maxTheta) * 0.5), (minR + maxR) * 0.5 * Math.Sin((minTheta + maxTheta) * 0.5));
                        anglePoint = point;
                        realElbowPoint = circularCenter;
                    }
                    else if (anchor == 3)
                    {
                        anglePoint = new Point(-point.X + circularCenter.X * 2, -point.Y + circularCenter.Y * 2);
                    }

                    if (reference == 1)
                    {
                        referenceAngle = Math.Atan2(point.Y - realElbowPoint.Y, point.X - realElbowPoint.X);
                    }
                }
            }

            if (double.IsNaN(referenceAngle))
            {
                referenceAngle = 0;
            }

            point = new Point((point.X + anglePoint.X) * 0.5, (point.Y + anglePoint.Y) * 0.5);

            point = new Point(point.X + delta.X * Math.Cos(referenceAngle) - delta.Y * Math.Sin(referenceAngle), point.Y + delta.X * Math.Sin(referenceAngle) + delta.Y * Math.Cos(referenceAngle));

            Attachment image = (Attachment)parameterValues["Image:"];

            if (image != null && width > 0 && height > 0)
            {
                byte[] imageBytes = image.GetBytes();

                if (isSvg)
                {
                    Parser.ParseImageURI = VectSharp.MuPDFUtils.ImageURIParser.Parser(Parser.ParseSVGURI);

                    Page imagePage;
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        imagePage = Parser.FromStream(ms);
                    }

                    graphics.Save();
                    graphics.Translate(point.X - width * 0.5, point.Y - height * 0.5);
                    graphics.Scale(width / imagePage.Width, height / imagePage.Height);

                    graphics.DrawGraphics(0, 0, imagePage.Graphics);

                    graphics.Restore();
                }
                else
                {
                    MuPDFCore.InputFileTypes imageType = (MuPDFCore.InputFileTypes)(format - 1);

                    VectSharp.MuPDFUtils.RasterImageStream imageStream;

                    IntPtr imagePtr = Marshal.AllocHGlobal(imageBytes.Length);
                    Marshal.Copy(imageBytes, 0, imagePtr, imageBytes.Length);

                    try
                    {
                        imageStream = new VectSharp.MuPDFUtils.RasterImageStream(imagePtr, imageBytes.Length, imageType, scale: scaleFactor);
                    }
                    catch (Exception ex)
                    {
                        throw ex.InnerException;
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(imagePtr);
                    }

                    graphics.DrawRasterImage(point.X - width * 0.5, point.Y - height * 0.5, width, height, imageStream);
                }
            }

            Point topLeft = new Point(point.X - width * 0.5, point.Y - height * 0.5);
            Point bottomRight = new Point(point.X + width * 0.5, point.Y + height * 0.5);
            return new Point[] { topLeft, bottomRight };
        }
    }
}
