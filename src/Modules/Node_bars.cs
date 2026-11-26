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

namespace NodeBars
{
    /// <summary>
    /// 此模块在树中的节点上绘制“条”，用于显示例如与每个节点关联的年龄范围。
    /// 
    /// 只有在使用 _矩形_ 或 _圆形_ 坐标时才能应用此模块。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 用于确定与每个节点关联的范围的属性必须是可解析为“Range”的字符串。
    /// 这意味着列表中有两个数值，以逗号（`,`）、分号（`;`）或
    /// 下划线（`_`）分隔，并且可以选择用方括号（`[]`）或花括号（`{}`）括起来。以下
    /// 都是有效范围的示例：
    /// 
    /// * `[ 2.5, 3 ]`
    /// * `2.5,3`
    /// * `{ 4.67_6.5 }`
    /// * `1;3`
    /// * `2_4`
    /// 
    /// 范围中各元素的顺序无关紧要。如果列表包含两个以上的元素，
    /// 则不是有效范围。
    /// </description>

    public static class MyModule
    {
        public const string Name = "节点条形图";
        public const string HelpText = "绘制节点条形图。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.4");
        public const string Id = "319e8f63-d6c9-4dac-9419-0b621dcd5f23";
        public const ModuleTypes ModuleType = ModuleTypes.Plotting;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAABuSURBVDhPY2QgEhQVFf2HMskDuAxggtK0AV61G7HaiizOAqXhAObUvr4+cPjgMgQnQPYrMS7AALgCi2aBCE8HIGdta/bHycflAkaQBCjAsPkL2QCCAN0AvAGFD+ByKi5AcSAOvAEYoUxaGDAwAAD7sTf88fSNCQAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACzSURBVEhL5ZRBDoQgDEXBeDo33oX9RI177uLG6zlUO4aY0oIdTYwvIZUghU8/WKPAOdeH0G09mgrjWdjkaoKCBRp2SbQKRC5fIJvmMy3QsEtC/ZN0UewQ772VksfMY7vn5Y7oLw6pMSaB3ePnSry7IyUqsyz4DptyLlqlH2sQIx0PsE/+FShVRGo8LCA+dhZ2UeJzzkUU9z0VoIBTIY0XA0eXU0SJ59+DF9xkLZyCAaMCY77qgFMBXTuLNQAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADESURBVFhH7ZU7DoMwDIaTHq8Ld8lelYo9d2HhejSmHiiP2A4OMPiTosgiUn5+P+KdMiGENm3vX0TzwF0T9uVVSA6MsDAkqeGACBNQLOD56kdYGJLsnVd3IMboYWFIQh7c6mu4QPL3c4au+buT48A9+/q2NXDaIIJcLvOZY++8ugNSTABnDkwFxR0ukgIEVg5Q7UV9T3xwL0NBgAg/t0wyYiUtmOPyIlxxdgpIB6SjVZ3aAmwSmgATwH4Na8Fx4NjrlsW5L2y3b0k6H05nAAAAAElFTkSuQmCC";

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
            string putativeAttribute = "Name";

            foreach (KeyValuePair<string, object> kvp in tree.Attributes)
            {
                double[] parsed = ParseRange(kvp.Value);
                if (parsed != null && parsed.Length >= 2)
                {
                    putativeAttribute = kvp.Key;
                    break;
                }
            }

            return new List<(string, string)>()
            {
                /// <param name="Attribute:" default="任意范围属性">
                /// 此参数确定用于指定与每个节点关联的范围的属性。
                /// 如果树中存在任何可解析为范围的属性，则该属性将用作
                /// 此参数的默认值。
                /// </param>
                ( "Attribute:", "AttributeSelector:" + putativeAttribute ),

                ( "Appearance", "Group:5" ),
                
                /// <param name="Show on:">
                /// 此参数确定在哪些节点上显示条。如果值为 `Leaves`，则
                /// 仅在末端节点（没有子节点的节点）上显示条。如果值为 `Internal
                /// nodes`，则仅在内部节点（至少有一个子节点的节点）上显示条。
                /// 如果值为 `All nodes`，则在叶端和内部节点上都显示条。
                /// </param>
                ( "Show on:", "ComboBox:1[\"Leaves\",\"Internal nodes\",\"All nodes\"]" ),
                
                /// <param name="Exclude cartoon nodes">
                /// 此参数确定是否为已“卡通化”或
                /// 折叠的节点显示条。如果选中此复选框，则不为已“卡通化”的节点显示条。
                /// </param>
                ( "Exclude cartoon nodes", "CheckBox:true" ),
                
                /// <param name="Auto colour by node">
                /// 如果选中此复选框，每条的颜色将通过算法以伪随机方式确定，
                /// 旨在实现美观的颜色分布，同时在多次渲染同一棵树时结果可复现。
                /// </param>
                ( "Auto colour by node", "CheckBox:true"),
                
                /// <param name="Opacity:">
                /// 启用[按节点自动着色](#auto-colour-by-node)
                /// 选项时，此参数确定所使用颜色的不透明度。
                /// </param>
                ( "Opacity:", "Slider:1[\"0\",\"1\",\"{0:P0}\"]" ),
                
                /// <param name="Colour:">
                /// 此参数确定用于绘制每条的颜色（如果禁用了[按节点自动着色](#auto-colour-by-node)
                /// 选项）。可以根据树中节点某个属性的值来确定颜色。
                /// 对于不具有指定属性（或属性值无效）的节点，使用
                /// 默认值。用于确定颜色的默认属性为 `Color`。
                /// </param>
                ( "Colour:", "ColourByNode:[" + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToColour[0]) + ",\"Color\",\"String\",\"0\",\"0\",\"0\",\"255\",\"true\"]" ),
                
                /// <param name="Thickness:">
                /// 此参数确定条的粗细。
                /// </param>
                ( "Thickness:", "NumericUpDown:2[\"1\",\"Infinity\",\"1\",\"0\"]"),

                ( "Whiskers", "Group:3" ),
                
                /// <param name="Whiskers " display="须线">
                /// 如果选中此复选框，条将带有“须线”，即用于标示
                /// 每条起点和终点的小型垂直标记。
                /// </param>
                ( "Whiskers ", "CheckBox:true"),
                
                /// <param name="Whisker size:">
                /// 此参数控制须线的高度。
                /// </param>
                ( "Whisker size:", "NumericUpDown:10[\"1\",\"Infinity\",\"1\",\"0\"]"),
                
                /// <param name="Whisker thickness:">
                /// 此参数控制须线的粗细。
                /// </param>
                ( "Whisker thickness:", "NumericUpDown:2[\"1\",\"Infinity\",\"1\",\"0\"]")
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>() { };

            if ((bool)currentParameterValues["Auto colour by node"])
            {
                controlStatus.Add("Opacity:", ControlStatus.Enabled);
                controlStatus.Add("Colour:", ControlStatus.Hidden);
            }
            else
            {
                controlStatus.Add("Opacity:", ControlStatus.Hidden);
                controlStatus.Add("Colour:", ControlStatus.Enabled);
            }

            parametersToChange = new Dictionary<string, object>() { };

            return true;
        }

        static double[] ParseRange(object range)
        {
            if (!(range is string stringRange))
            {
                return null;
            }
            else
            {
                stringRange = stringRange.Replace("{", "").Replace("}", "").Replace("_", ",").Replace(";", ",").Replace("[", "").Replace("]", "");
                stringRange = "[" + stringRange + "]";
                List<double> tbr = null;

                try
                {
                    tbr = System.Text.Json.JsonSerializer.Deserialize<List<double>>(stringRange, Modules.DefaultSerializationOptions);
                    tbr.Sort((a, b) => Math.Sign(b - a));
                }
                catch
                {

                }

                if (tbr != null)
                {
                    return tbr.ToArray();
                }
                else
                {
                    return null;
                }
            }
        }

        public static Point[] PlotAction(TreeNode tree, Dictionary<string, object> parameterValues, Dictionary<string, Point> coordinates, Graphics graphics)
        {
            double thickness = (double)parameterValues["Thickness:"];
            double whiskerSize = (double)parameterValues["Whisker size:"];
            double whiskerThickness = (double)parameterValues["Whisker thickness:"];
            bool whiskers = (bool)parameterValues["Whiskers "];

            int showOn = (int)parameterValues["Show on:"];
            bool excludeCartoonNodes = (bool)parameterValues["Exclude cartoon nodes"];

            bool autoColourByNode = (bool)parameterValues["Auto colour by node"];
            double opacity = (double)parameterValues["Opacity:"];
            ColourFormatterOptions customColour = (ColourFormatterOptions)parameterValues["Colour:"];
            Colour defaultFill = customColour.DefaultColour;
            Func<object, Colour?> fillFormatter = customColour.Formatter;
            string attributeName = (string)parameterValues["Attribute:"];

            Point scalePoint;

            bool circularCoordinates = false;

            if (coordinates.TryGetValue("68e25ec6-5911-4741-8547-317597e1b792", out scalePoint))
            {
                circularCoordinates = false;
            }
            else if (coordinates.TryGetValue("d0ab64ba-3bcd-443f-9150-48f6e85e97f3", out scalePoint))
            {
                circularCoordinates = true;
            }
            else
            {
                throw new Exception("坐标模块不受支持！");
            }

            List<TreeNode> nodes = tree.GetChildrenRecursive();

            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            bool anyPoint = false;

            void updateMaxMin(Point pt)
            {
                anyPoint = true;
                minX = Math.Min(minX, pt.X);
                maxX = Math.Max(maxX, pt.X);
                minY = Math.Min(minY, pt.Y);
                maxY = Math.Max(maxY, pt.Y);
            }

            static Point sumPoint(Point pt1, Point pt2)
            {
                return new Point(pt1.X + pt2.X, pt1.Y + pt2.Y);
            }

            static double distance(Point pt1, Point pt2)
            {
                return Math.Sqrt((pt1.X - pt2.X) * (pt1.X - pt2.X) + (pt1.Y - pt2.Y) * (pt1.Y - pt2.Y));
            }

            static Point rotatePoint(Point pt, double angle)
            {
                return new Point(pt.X * Math.Cos(angle) - pt.Y * Math.Sin(angle), pt.X * Math.Sin(angle) + pt.Y * Math.Cos(angle));
            }

            static Point normalizePoint(Point pt)
            {
                double modulus = Math.Sqrt(pt.X * pt.X + pt.Y * pt.Y);
                return new Point(pt.X / modulus, pt.Y / modulus);
            }

            double totalTreeLength = tree.LongestDownstreamLength();

            if (!circularCoordinates)
            {
                Point perpScale = normalizePoint(rotatePoint(scalePoint, Math.PI / 2));
                Point parallScale = normalizePoint(scalePoint);

                for (int i = 0; i < nodes.Count; i++)
                {
                    if ((showOn == 2 || (showOn == 0 && nodes[i].Children.Count == 0) || (showOn == 1 && nodes[i].Children.Count > 0)) && (!excludeCartoonNodes || !nodes[i].Attributes.ContainsKey("0c3400fd-8872-4395-83bc-a5dc5f4967fe")))
                    {
                        if (nodes[i].Attributes.TryGetValue(attributeName, out object attribute) && attribute != null)
                        {
                            double[] range = ParseRange(attribute);

                            if (range != null && range.Length == 2 && range[0] != range[1])
                            {
                                Colour colour = defaultFill;

                                if (autoColourByNode)
                                {
                                    colour = Modules.AutoColour(nodes[i]).WithAlpha(opacity);
                                }
                                else if (nodes[i].Attributes.TryGetValue(customColour.AttributeName, out object fillAttributeObject) && fillAttributeObject != null)
                                {
                                    colour = fillFormatter(fillAttributeObject) ?? defaultFill;
                                }


                                double age = totalTreeLength - nodes[i].UpstreamLength();
                                double deltaLeft = age - range[0];
                                double deltaRight = range[1] - age;


                                Point leftPoint = sumPoint(new Point(-scalePoint.X * deltaRight, -scalePoint.Y * deltaRight), coordinates[nodes[i].Id]);
                                Point rightPoint = sumPoint(new Point(scalePoint.X * deltaLeft, scalePoint.Y * deltaLeft), coordinates[nodes[i].Id]);

                                GraphicsPath pth = new GraphicsPath();

                                if (!whiskers)
                                {
									updateMaxMin(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), leftPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), rightPoint));
									updateMaxMin(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), rightPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), leftPoint));
									
                                    pth.MoveTo(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), leftPoint)).Close();
                                }
                                else
                                {
									updateMaxMin(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint));
									updateMaxMin(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint));
									
                                    pth.MoveTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint));
                                    pth.LineTo(sumPoint(new Point(perpScale.X * thickness * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * thickness * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(perpScale.X * thickness * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * thickness * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * thickness * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * thickness * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint)).Close();
                                }

                                graphics.FillPath(pth, colour, tag: nodes[i].Id);
                            }
                        }
                    }
                }
            }
            else
            {
                Point rootPoint = coordinates[Modules.RootNodeId];

                for (int i = 0; i < nodes.Count; i++)
                {
                    if ((showOn == 2 || (showOn == 0 && nodes[i].Children.Count == 0) || (showOn == 1 && nodes[i].Children.Count > 0)) && (!excludeCartoonNodes || !nodes[i].Attributes.ContainsKey("0c3400fd-8872-4395-83bc-a5dc5f4967fe")))
                    {
                        if (nodes[i].Attributes.TryGetValue(attributeName, out object attribute) && attribute != null)
                        {
                            double[] range = ParseRange(attribute);

                            if (range != null && range.Length == 2 && range[0] != range[1])
                            {
                                Colour colour = defaultFill;

                                if (autoColourByNode)
                                {
                                    colour = Modules.AutoColour(nodes[i]).WithAlpha(opacity);
                                }
                                else if (nodes[i].Attributes.TryGetValue(customColour.AttributeName, out object fillAttributeObject) && fillAttributeObject != null)
                                {
                                    colour = fillFormatter(fillAttributeObject) ?? defaultFill;
                                }


                                double age = totalTreeLength - nodes[i].UpstreamLength();
                                double deltaRight = age - range[0];
                                double deltaLeft = range[1] - age;

                                Point point = coordinates[nodes[i].Id];

                                double r = distance(point, rootPoint);
                                double theta = Math.Atan2(point.Y - rootPoint.Y, point.X - rootPoint.X);

                                Point leftPoint = sumPoint(rootPoint, new Point((r - scalePoint.X * deltaLeft) * Math.Cos(theta), (r - scalePoint.X * deltaLeft) * Math.Sin(theta)));
                                Point rightPoint = sumPoint(rootPoint, new Point((r + scalePoint.X * deltaRight) * Math.Cos(theta), (r + scalePoint.X * deltaRight) * Math.Sin(theta)));

                                Point perpScale = new Point(Math.Sin(theta), -Math.Cos(theta));
                                Point parallScale = new Point(Math.Cos(theta), Math.Sin(theta));

                                GraphicsPath pth = new GraphicsPath();

                                if (!whiskers)
                                {
									updateMaxMin(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), leftPoint));
									updateMaxMin(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), rightPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), rightPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), leftPoint));
									
                                    pth.MoveTo(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(perpScale.X * thickness * 0.5, perpScale.Y * thickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5, -perpScale.Y * thickness * 0.5), leftPoint)).Close();
                                }
                                else
                                {
									updateMaxMin(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint));
									updateMaxMin(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint));
									updateMaxMin(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint));
									
                                    pth.MoveTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint));
                                    pth.LineTo(sumPoint(new Point(perpScale.X * thickness * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * thickness * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(perpScale.X * thickness * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * thickness * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * thickness * 0.5 + parallScale.Y * whiskerThickness * 0.5), rightPoint)).LineTo(sumPoint(new Point(-perpScale.X * thickness * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * thickness * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint));
                                    pth.LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 - parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 - parallScale.Y * whiskerThickness * 0.5), leftPoint)).LineTo(sumPoint(new Point(-perpScale.X * (thickness + whiskerSize) * 0.5 + parallScale.X * whiskerThickness * 0.5, -perpScale.Y * (thickness + whiskerSize) * 0.5 + parallScale.Y * whiskerThickness * 0.5), leftPoint)).Close();
                                }

                                graphics.FillPath(pth, colour, tag: nodes[i].Id);
                            }
                        }
                    }
                }
            }

            if (!anyPoint)
            {
                minX = minY = maxX = maxY = 0;
            }

            return new Point[] { new Point(minX, minY), new Point(maxX, maxY) };
        }

    }
}
