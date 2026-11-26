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
using Avalonia.Controls;

namespace a5a8eb0c8713945839e9e375749a98973
{
    /// <summary>
    /// 此模块定义树图中的一个区域，可使用“导出”模块（ID `d5d75840-4a71-4b81-bfc4-431736792abb`）选择该区域进行导出。
    /// 
    /// 矩形区域通过[锚节点](#锚点)以及矩形左上角和右下角相对于锚节点的坐标确定。可使用[“从当前视图”按钮](#从当前视图)将裁剪区域设为树图中当前可见的区域。
    /// 
    /// 为便于设置裁剪区域，此模块还会绘制突出显示所选区域的辅助线；选定区域后，应取消选中[“显示辅助线”复选框](#显示辅助线)以隐藏辅助线（否则它们会出现在导出的图中，这通常并不需要）。
    /// </summary>
    public static class MyModule
    {
        public const string Name = "裁剪区域";
        public const string HelpText = "指定要裁剪的绘图区域。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.Plotting;

        public const string Id = "5a8eb0c8-7139-4583-9e9e-375749a98973";

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAABVSURBVDhPY0AGXrUb/0OZOAG6GiYoTTag2ABGYpxNNKBaGBQVFf0HYSgXg48McIZBX18fI5SJwsYLBk80YvMvyWGAHohQJn5AThgM0oRECqDQAAYGAAuBM6ehKVKdAAAAAElFTkSuQmCC";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADGSURBVEhL3ZRBEoMgDEWx09P1OOw71gtwl56wJfqjQUig1S7om2GACPkxibo9t/vzheXHlO5eMP+M/gWGIzn/irOLfMWc4b1PDocQBixnas+ZlhpMpcuwTctOpyZADsYY7WPZbsA2xmGKmAIxSnKSiUjnOKOiCnBapAjtQeKczzbxn78Kynkca3S0ljWxUAXYIRztuyUpPJ8tYb6BdC67RRaeRTRqKVJbUYrMBoWWGlCUWQpgM50XObtN+/9dN30HR+hdwLk3/FpsEYRclm8AAAAASUVORK5CYII=";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEWSURBVFhH7ZbBDsIgDIY349N58V12N3Pxzrt48fWUskJQWtrOyQ7uSwiMQfvTlmXdJ6fL/QkNH1eDs3vAfjN2Af0v8m1h8wgUtL4FR+xJhmEoNjjnehySWPdYUzBhX0OzJmERMPmTXHHMgmvUIrQCwODowysKwDWjbyoRGgHx5KKI3Lk2EkVxxEp93M7FO8JBovYO4OyaipCLhOS8hvUWvIkIEzOLnJNwH4xv4eyaI7A2iwRAzn1Lp4FxXhMWzALyggsTM+IV5TAJyJ3nBcfdDg1VAd5YCi3nPEKJgB5swJhDE4FoULxqhAjYU0WbAtF5JBcRJgQsNaDKr/bkEVMRejSG1c5JWn8J97/igtYp2DwC/y6g617vZ7kcvSir0wAAAABJRU5ErkJggg==";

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
                ( "Window", "Window:" ),
                ( "StateData", "InstanceStateData:"),

                ( "裁剪区域", "Group:5"),

                /// <param name="区域名称：">
                /// 此参数确定导出树图时用于选择裁剪区域的易读名称。
                /// </param>
                ( "区域名称：", "TextBox:" + Id ),
                
                /// <param name="锚点：">
                /// 此参数确定用于定位裁剪辅助线的节点。若只选择一个节点，则该节点就是锚点；若选择多个节点，则锚点为它们最近的共同祖先（LCA）。节点根据其 `Name` 进行选择。
                /// </param>
                ( "锚点：", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),

                /// <param name="左上角：">
                /// 此参数确定裁剪区域左上角相对于[锚点](#锚点)的位置。
                /// </param>
                ( "左上角：", "Point:[-20,-20]"),
                
                /// <param name="右下角：">
                /// 此参数确定裁剪区域右下角相对于[锚点](#锚点)的位置。
                /// </param>
                ( "右下角：", "Point:[20,20]"),
                
                /// <param name="从当前视图">
                /// 此按钮根据屏幕当前可见的区域设置裁剪区域。
                /// </param>
                ( "从当前视图", "Button:"),

                ( "辅助线", "Group:4" ),

                /// <param name="显示辅助线">
                /// 此复选框决定是否绘制辅助线。导出树图前，您可能希望隐藏辅助线。
                /// </param>
                ( "显示辅助线", "CheckBox:true" ),
                
                /// <param name="辅助线颜色：">
                /// 此参数确定辅助线的颜色。
                /// </param>
                ( "辅助线颜色：", "Colour:[134, 202, 255, 255]" ),
                
                /// <param name="辅助线粗细：">
                /// 此参数确定辅助线的粗细。
                /// </param>
                ( "辅助线粗细：", "NumericUpDown:1[\"0\",\"Infinity\"]" ),

                /// <param name="边距：">
                /// 此参数确定辅助线超出裁剪区域的距离。
                /// </param>
                ( "边距：", "NumericUpDown:10[\"-Infinity\",\"Infinity\"]" ),

            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "从当前视图", false } };

            if (!(bool)currentParameterValues["显示辅助线"])
            {
                controlStatus["辅助线颜色："] = ControlStatus.Hidden;
                controlStatus["辅助线粗细："] = ControlStatus.Hidden;
                controlStatus["边距："] = ControlStatus.Hidden;
            }
            else
            {
                controlStatus["辅助线颜色："] = ControlStatus.Enabled;
                controlStatus["辅助线粗细："] = ControlStatus.Enabled;
                controlStatus["边距："] = ControlStatus.Enabled;
            }

            if ((string)currentParameterValues["区域名称："] == Id)
            {
                int regionsCount;

                InstanceStateData stateData = (InstanceStateData)currentParameterValues["StateData"];

                if (!stateData.Tags.TryGetValue(Id, out object cropRegionsObject) || cropRegionsObject == null || !(cropRegionsObject is Dictionary<string, (string, Rectangle)> cropRegions))
                {
                    regionsCount = 0;
                }
                else
                {
                    regionsCount = cropRegions.Count;
                }

                parametersToChange["区域名称："] = "区域 " + (regionsCount + 1).ToString();
            }

            if ((bool)currentParameterValues["从当前视图"])
            {
                MainWindow parentWindow = currentParameterValues["Window"] as MainWindow;
                TreeNode treeNode = tree as TreeNode;

                if (parentWindow != null && treeNode != null)
                {
                    string[] nodeElements = (string[])currentParameterValues["锚点："];

                    TreeNode anchorNode = treeNode.GetLastCommonAncestor(nodeElements);

                    if (anchorNode != null)
                    {
                        Point pt = parentWindow.Coordinates[anchorNode.Id];


                        Rectangle rectangle = parentWindow.GetVisibleRegion();

                        parametersToChange["左上角："] = new Point(rectangle.Location.X - pt.X, rectangle.Location.Y - pt.Y);
                        parametersToChange["右下角："] = new Point(rectangle.Location.X + rectangle.Size.Width - pt.X, rectangle.Location.Y + rectangle.Size.Height - pt.Y);
                    }
                }
            }

            return true;
        }

        public static Point[] PlotAction(TreeNode tree, Dictionary<string, object> parameterValues, Dictionary<string, Point> coordinates, Graphics graphics)
        {
            InstanceStateData stateData = (InstanceStateData)parameterValues["StateData"];

            string[] nodeElements = (string[])parameterValues["锚点："];

            TreeNode anchorNode = tree.GetLastCommonAncestor(nodeElements);

            if (anchorNode == null)
            {
                throw new Exception("找不到指定的节点！如果您更改了某些节点的 Name，请重新选择节点！");
            }

            Point topLeft = (Point)parameterValues["左上角："];
            Point bottomRight = (Point)parameterValues["右下角："];

            string regionName = (string)parameterValues["区域名称："];

            bool showGuides = (bool)parameterValues["显示辅助线"];

            Point pt = coordinates[anchorNode.Id];

            double top = Math.Min(pt.Y + topLeft.Y, pt.Y + bottomRight.Y);
            double left = Math.Min(pt.X + topLeft.X, pt.X + bottomRight.X);
            double right = Math.Max(pt.X + topLeft.X, pt.X + bottomRight.X);
            double bottom = Math.Max(pt.Y + topLeft.Y, pt.Y + bottomRight.Y);

            double lineWidth = (double)parameterValues["辅助线粗细："];
            Colour guideColour = (Colour)parameterValues["辅助线颜色："];
            double margin = (double)parameterValues["边距："];

            string currInstanceGuid = (string)parameterValues[Modules.ModuleIDKey];

            if (showGuides)
            {
                graphics.StrokePath(new GraphicsPath().MoveTo(left - margin * lineWidth, top).LineTo(right + margin * lineWidth, top), guideColour, lineWidth, tag: anchorNode.Id);
                graphics.StrokePath(new GraphicsPath().MoveTo(left - margin * lineWidth, bottom).LineTo(right + margin * lineWidth, bottom), guideColour, lineWidth, tag: anchorNode.Id);
                graphics.StrokePath(new GraphicsPath().MoveTo(left, top - margin * lineWidth).LineTo(left, bottom + margin * lineWidth), guideColour, lineWidth, tag: anchorNode.Id);
                graphics.StrokePath(new GraphicsPath().MoveTo(right, top - margin * lineWidth).LineTo(right, bottom + margin * lineWidth), guideColour, lineWidth, tag: anchorNode.Id);

                Point center = new Point((left + right) * 0.5, (top + bottom) * 0.5);

                graphics.Save();
                graphics.Translate(center);

                double arrowSize = lineWidth * 3;

                void drawArrow(Point target)
                {
                    graphics.Save();
                    graphics.Rotate(Math.Atan2(target.Y, target.X));
                    double shaftLength = target.Modulus() - arrowSize * 2;
                    graphics.FillPath(new GraphicsPath().MoveTo(shaftLength, arrowSize).LineTo(shaftLength + arrowSize * 2, 0).LineTo(shaftLength, -arrowSize).LineTo(shaftLength, -lineWidth).LineTo(0, 0).LineTo(shaftLength, lineWidth).Close(), guideColour.WithAlpha(guideColour.A * 0.5), tag: anchorNode.Id);
                    graphics.Restore();
                }

                drawArrow(new Point(left - center.X + lineWidth, top - center.Y + lineWidth));
                drawArrow(new Point(left - center.X + lineWidth, bottom - center.Y - lineWidth));
                drawArrow(new Point(right - center.X - lineWidth, top - center.Y + lineWidth));
                drawArrow(new Point(right - center.X - lineWidth, bottom - center.Y - lineWidth));
                graphics.Restore();
            }

            if (!stateData.Tags.TryGetValue(Id, out object cropRegionsObject) || cropRegionsObject == null || !(cropRegionsObject is Dictionary<string, (string, Rectangle)> cropRegions))
            {
                cropRegions = new Dictionary<string, (string, Rectangle)>();
                stateData.Tags[Id] = cropRegions;
            }

            cropRegions[currInstanceGuid] = (regionName, new Rectangle(new Point(left, top), new Point(right, bottom)));

            return new Point[] { new Point(), new Point() };
        }
    }
}
