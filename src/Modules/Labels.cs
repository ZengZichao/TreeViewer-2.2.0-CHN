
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

namespace Labels
{
    /// <summary>
    /// 此模块用于绘制显示属性值的标签。标签可根据节点和分支的位置设置锚点。
    /// </summary>

    /// <description>
    /// ## 更多信息
    /// 此模块可在树上绘制高度可定制的标签。
    /// 例如，标签可用于在叶端显示分类单元名称、在分支上显示分支长度，或在内部节点显示支持度。
    /// 可通过多种方式设置标签锚点，获得不同效果。
    /// 
    /// 此模块每个实例绘制的所有标签必须使用相同的字体、锚点和相对锚点的偏移量；因此，如果不同节点需要不同的这些属性值，则需为每组设置添加一个模块。
    /// </description>

    public static class MyModule
    {
        public const string Name = "标签";
        public const string HelpText = "在节点、叶端或分支上绘制标签。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.4.1");
        public const string Id = "ac496677-2650-4d92-8646-0812918bab03";
        public const ModuleTypes ModuleType = ModuleTypes.Plotting;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACBSURBVDhP7ZBLDoAgDESL8XRuvAt7o8Q9d3Hj9bCtA+EX4wF4SSklYWZSGrRYawOuv5jQFf585P0PhQCze++N9HcsWbYrZKUmSaB27aW4z9XE4lFNZjlAdCfp2EUSgWOTTD/ArRfbsZiKSGw4K3GOCZJ7Tp2iR73ELxyWp4W3ARE9ib495aTh5ykAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAKRSURBVEhL7VRNaBNBFJ7ZpG1QCZT24B+iJwN6EMGe9KAHTWKRoJQWURQPAYWQJiEY2ybLqjchJv6heBH8wYPaGEqseFBUkIqIJ1FBvBQqUjwEFGrcGb83mSxNsgr1Ikg/2H3fe/v2ffPezixbxP8Prm0bEonEac55pxDidqFQeK3DC4ahbROGh4d3ovgoaBr2SD36d3AVQNFBTQnz+YLRJmCapheGin7F9QJivalUai89+xMimXs9/WZ5iXYdtAlUq9UhFF0qpbTgmhQDHyLbiqBZWR0aK50LZUuff3R4ZoWQ38JjpS/B0ftHdYrriNRI/H7/hXw+/0hFGBvIZDLdmjsw7FoOiwkzya8KLg9IxmLYNjOGwS6Fs6XtlEPjcJBOp1fatt2PFb+zLEtQDPwaihyu1WokfJliDQiPLExakah2FYLZ8pTB5EtQEnjc1AG2pFq9YRhnVQAAP0PWbUwo/lZTB8Lo/EgW3awj23QOksnkFEwfRtMUx5mYRRc96C5QLBbf67ACPuwa25aH8MJ6yeQqhJYjNwB+48GpyEFnRPF4fBNMH3EIYQHtQDfU4cm6x1hoZHwfPuwdxuUnyXgJbS5D1lM8ynHJ1SIdAa/XO4gxEB3H9YFIC47jahJgHm6h6LTHY2ycsPZ8pxA66oVorjEbR0DPeA7jcd3zGNMOtL4Fp3wbfh3PgrFKF2e1DSj0vFGc8JOxzfUPK5WE4vRrgFkLkevk/wa36AYRtREmz4fnkP8GdGs4Wz4WypZDOAMJQ8iH9LwBJYCXIsqrj8cVPp/vpqYD2mLxYj9EnmC1FzmTFQROSC5oEjP1jHmIRqNtx7wVsVisyy1v18jdFZh9QLtsd2aiO3rlVYd2F/FPwdgvT0DmZW4lR60AAAAASUVORK5CYII=";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAOZSURBVFhH7ZVPSFRBHMdn3luDKIQMizAxOpR1iDSEtExKIl2tXUrKWx26VGi7igfJZRHNqFxXFIrqEIFUSqIruorRsfTQH6KoQx3KiLKiQIRydd/0/c3Oe+y2u3rZW37g+f3N7Mz8fu87b0a2zDL/PVxpQvr6+vSJiQk/53y1EGLG7/e71E8pQ1eakOzs7JNI3oYwD7obvJ6cnHwb+TU1aEqTcUKpBEXEtFNB0i2or6/Pge0fVPMxnj0UoG8ttuInxakgqQNIZL0t3vy8ClPugk1pIsxEPT6f71ldXZ1qyv7rkTA5lZ6hwrAwjqPgEibYGnj9C6/10TD4+NhFhzU/oQO1tbUFkHyK4cQVpTdJQUlDQ8NWFSek3DPYbzDxBMnp1OQh+SapjDs1jV0r9wRoSyUJC9A0zbIZ+/2KVNd1r+wA4XC4WoVxHPT2r+OMH0X4Ah+YW4RFgabxTDy74EQHjUF/kd0zdJbipQroUsra29u/QqYjrdjTEc3D5mPfIM5giyN/pMXROdrmfDrcfOQHnufBVke9EGxADhTiAElcAW632w7ZSDEsvEFqgm3wq3Cby+UqVnEcSB5QYTycvVG6mSSRA6a9YXx8kcEKbMdlFRJJt2ExOBOzpIKxDNKYU4C3XwmR9uJtLfujQf8EnClU23Qu0htPmTeYrhmhUwj3I1uWYDwLszNRQpocIIS8g2IuIhw1mnCbYiQSSEShSUyDwJAquNKvmhYVTYPVWP4upsg5gol3CD4hXMEEz8BK2zF3arTVmROzBei0bEVymhz9JCJuG+wXBopQ+T2ZXIhOpukbRlucW4ItzlI8xYyLUTVUYhVAVy9yHlLNqyhm5yLPMA3C+Cpsm9xLE8G1EqlMTAdbne5gcyWdnmhC8q+y1/oGsKh1tBYWFnxdXV3mkYsDW9UDqaQY69C86JsRFw76BZuSrX/AMdxLqU1LLQdQgLQT+mix5ERHR0cv5A/F5rwo5MWFygrKvIEdMlbYPYO3UHDM8ZUFwP4C/CArx4IPSJcC4+6TYt4+OJIrO4Gu8zuw/zPFmsFeljcFhnE190JnMPo0JkauYXUKZAFYrJQUzBmGEbmplgCJZQEKcz7DjTeFVZ2weoTasLsCVzP+KbFZFHbG4GG3HKiwvu6ampp0m802j2P1W3UtCZxbFQqF9O7ubrxdPGWNwUzdNpc7r2lfxpsd71U3O9wYWD/P0oyxS/bvqmuZZf5bGPsL0pFd1YnyZ4MAAAAASUVORK5CYII=";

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
                ( "属性", "Group:3" ),

                /// <param name="属性：">
                /// 此参数指定用于确定标签文本的属性。默认绘制每个节点的 `Name`。
                /// </param>
                ( "属性：", "AttributeSelector:Name" ),

                /// <param name="属性类型：">
                /// 此参数指定用于确定标签文本的属性类型，默认为 `String`。若所选类型与属性的实际类型不符（例如为 `Name` 属性选择 `Number`，或为 `Length` 属性选择 `String`），则不绘制标签。若不同节点的属性值类型不同，则只在类型与所选类型一致的节点上显示标签。
                /// </param>
                ( "属性类型：", "AttributeType:String"),

                /// <param name="属性格式...">
                /// 此参数确定如何使用所选属性的值生成标签文本。默认情况下，若[属性类型](#属性类型)为 `String`，标签文本就是属性值；若为 `Number`，标签文本就是保留两位有效数字的数值。
                /// </param>
                ( "属性格式...", "Formatter:[\"属性类型：\"," + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConverters[0]) + ",\"true\"]"),
                
                /// <param name="显示于：">
                /// 此参数确定在哪些节点上显示标签。若值为“叶节点”（即叶端），则只在末端节点（没有子节点的节点）上显示标签。若值为“内部节点”，则只在内部节点（至少有一个子节点的节点）上显示标签。若值为“所有节点”，则在叶端和内部节点上都显示标签。
                /// </param>
                ( "显示于：", "ComboBox:0[\"叶节点\",\"内部节点\",\"所有节点\"]" ),

                /// <param name="排除卡通节点">
                /// 此参数决定是否为已“卡通化”或折叠的节点显示标签。若选中此复选框，则不在已“卡通化”的节点上显示标签。
                /// </param>
                ( "排除卡通节点", "CheckBox:true" ),

                ( "位置", "Group:3"),

                //( "锚点：", "ComboBox:0[\"Node\",\"Mid-branch (rectangular)\",\"Mid-branch (radial)\",\"Mid-branch (circular)\",\"Centre of leaves\"]" ),

                /// <param name="锚点：">
                /// 此参数确定标签的锚点。若值为“节点”，则将每个标签的中部左缘锚定到对应节点。
                /// 若值为“枝中部”，则将标签的中心对齐到连接节点与其父节点的分支的中点。
                /// 若值为“叶节点中心”或“原点”，则对齐方式取决于当前坐标模块：
                /// 
                /// +------------------------------------+------------------------------------------------------------------------+------------------------------------------------------------------------+
                /// | 坐标模块                           | 叶节点中心                                                           | 原点                                                                 |
                /// +====================================+========================================================================+========================================================================+
                /// | “矩形”                            | 计算包含当前节点所有后代叶端的最小矩形，锚点对应于 | 节点在一条垂直于树展开方向且经过根节点的直线上的投 |
                /// |                                    | 此矩形的中心。                                                     | 影点。通常（即树为水平方向时），这意味着该点与根节点 |
                /// |                                    |                                                                        | 横坐标相同，与当前节点纵坐标相同。                              |
                /// +------------------------------------+------------------------------------------------------------------------+------------------------------------------------------------------------+
                /// | “径向”                            | 计算包含当前节点所有后代叶端的最小矩形，锚点对应于 | 根节点。                                                             |
                /// |                                    | 此矩形的中心。                                                     |                                                                        |
                /// +------------------------------------+------------------------------------------------------------------------+------------------------------------------------------------------------+
                /// | “圆形”                            | 使用极坐标计算叶端中心：计算当前节点所有后代叶端 | 根节点。                                                             |
                /// |                                    | 的最小和最大距离以及最小和最大角度。锚点距离为最小距 |                                                                        |
                /// |                                    | 离与最大距离的平均值，角度为最大角度与最小角度的平 |                                                                        |
                /// |                                    | 均值。                                                               |                                                                        |
                /// +------------------------------------+------------------------------------------------------------------------+------------------------------------------------------------------------+
                /// </param>
                ( "锚点：", "ComboBox:0[\"节点\",\"枝中部\",\"叶节点中心\",\"原点\"]" ),

                /// <param name="位置：">
                /// 此参数确定标签相对锚点的偏移量。`X` 坐标对应于[方向](#方向)相对[参照](#参照)所确定的直线；`Y` 坐标对应于与该直线垂直的直线。
                /// </param>
                ( "位置：", "Point:[5,0]" ),

                /// <param name="对齐方式：">
                /// 此参数确定标签相对锚点的对齐方式。若选择“默认”，当[锚点](#锚点)为“节点”“叶节点中心”或“原点”时，标签向外延伸；当锚点为“枝中部”时，标签以锚点为中心。
                /// </param>
                ( "对齐方式：", "ComboBox:0[\"默认\",\"向外\",\"居中\",\"向内\"]" ),

                ( "方向", "Group:2"),

                /// <param name="方向：">
                /// 此参数以角度为单位确定标签相对[参照](#参照)的方向。若为 `0°`，标签与参照（如分支）平行；若为 `90°`，标签与分支垂直，依此类推。
                /// </param>
                ( "方向：", "Slider:0[\"0\",\"360\",\"0°\"]" ),
                
                //( "参照：", "ComboBox:1[\"Horizontal\",\"Branch (rectangular)\",\"Branch (radial)\",\"Branch (circular)\"]" ),
                
                /// <param name="参照：">
                /// 此参数与[方向](#方向)共同确定标签文字流向的参照。
                /// 若为“水平”，则无论标签所指的分支方向如何，所有标签都沿同一方向绘制。若为“枝”，则每个标签沿连接节点与其父节点的分支的方向绘制。
                /// </param>
                ( "参照：", "ComboBox:1[\"水平\",\"枝\"]" ),

                ( "外观", "Group:4"),

                /// <param name="字体：">
                /// 此参数确定绘制标签所用的字体（字体族和字号）。
                /// </param>
                ( "字体：", "Font:[\"Helvetica\",\"10\"]" ),

                /// <param name="按节点自动配色">
                /// 若选中此复选框，则以伪随机算法确定每个标签的颜色，使颜色分布美观，同时确保多次渲染同一棵树时结果可复现。
                /// </param>
                ( "按节点自动配色", "CheckBox:false" ),

                /// <param name="不透明度：">
                /// 此参数确定启用[按节点自动配色](#按节点自动配色)选项时所用颜色的不透明度。
                /// </param>
                ( "不透明度：", "Slider:1[\"0\",\"1\",\"{0:P0}\"]"),

                /// <param name="文字颜色：">
                /// 此参数确定绘制每个标签所用的颜色（若未启用[按节点自动配色](#按节点自动配色)选项）。颜色可根据树中节点的属性值确定。
                /// 对于没有指定属性或属性值无效的节点，使用默认值。用于确定颜色的默认属性为 `Color`。
                /// </param>
                ( "文字颜色：", "ColourByNode:[" + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToColour[0]) + ",\"Color\",\"String\",\"0\",\"0\",\"0\",\"255\",\"true\"]" ),

                ( "背景", "Group:8"),
                
                /// <param name="按节点自动设置背景">
                /// 若选中此复选框，则以伪随机算法确定每个标签的背景颜色，使颜色分布美观，同时确保多次渲染同一棵树时结果可复现。
                /// </param>
                ( "按节点自动设置背景", "CheckBox:false" ),

                /// <param name="背景不透明度：">
                /// 此参数确定启用[按节点自动设置背景](#按节点自动设置背景)选项时所用颜色的不透明度。
                /// </param>
                ( "背景不透明度：", "Slider:1[\"0\",\"1\",\"{0:P0}\"]"),
                
                /// <param name="背景颜色：">
                /// 此参数确定绘制标签背景所用的颜色（若未启用[按节点自动设置背景](#按节点自动设置背景)选项）。颜色可根据树中节点的属性值确定。
                /// 对于没有指定属性或属性值无效的节点，使用默认值。用于确定颜色的默认属性为 `BackgroundColour`。
                /// </param>
                ( "背景颜色：", "ColourByNode:[" + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToColour[0]) + ",\"BackgroundColour\",\"String\",\"0\",\"0\",\"0\",\"0\",\"true\"]" ),

                /// <param name="边距：">
                /// 此参数确定标签与背景之间的边距（若未启用[固定大小](#固定大小)选项）。
                /// </param>
                ( "边距：", "Point:[5,2]" ),

                /// <param name="固定大小">
                /// 若选中此复选框，标签背景的大小不取决于标签文字。否则，背景大小取决于标签中文字的大小。
                /// </param>
                ( "固定大小", "CheckBox:false" ),
                
                /// <param name="宽度：">
                /// 此参数确定标签背景的宽度（若启用[固定大小](#固定大小)选项）。
                /// </param>
                ( "宽度：", "NumericUpDownByNode:50[\"0\",\"Infinity\"," + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToDouble[1]) + ",\"LabelWidth\",\"Number\",\"true\"]" ),
                
                /// <param name="高度：">
                /// 此参数确定标签背景的高度（若启用[固定大小](#固定大小)选项）。
                /// </param>
                ( "高度：", "NumericUpDownByNode:14[\"0\",\"Infinity\"," + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToDouble[1]) + ",\"LabelHeight\",\"Number\",\"true\"]" ),

                ( "边框", "Group:6"),
                
                /// <param name="边框粗细：">
                /// 此参数确定标签周围边框的粗细。
                /// </param>
                ( "边框粗细：", "NumericUpDownByNode:0[\"0\",\"Infinity\"," + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToDouble[1]) + ",\"BorderThickness\",\"Number\",\"true\"]" ),
                
                /// <param name="按节点自动设置边框">
                /// 若选中此复选框，则以伪随机算法确定每个标签边框的颜色，使颜色分布美观，同时确保多次渲染同一棵树时结果可复现。
                /// </param>
                ( "按节点自动设置边框", "CheckBox:true" ),

                /// <param name="边框不透明度：">
                /// 此参数确定启用[按节点自动设置边框](#按节点自动设置边框)选项时所用颜色的不透明度。
                /// </param>
                ( "边框不透明度：", "Slider:1[\"0\",\"1\",\"{0:P0}\"]"),
                
                /// <param name="边框颜色：">
                /// 此参数确定绘制标签边框所用的颜色（若未启用[按节点自动设置边框](#按节点自动设置边框)选项）。颜色可根据树中节点的属性值确定。
                /// 对于没有指定属性或属性值无效的节点，使用默认值。用于确定颜色的默认属性为 `BorderColour`。
                /// </param>
                ( "边框颜色：", "ColourByNode:[" + System.Text.Json.JsonSerializer.Serialize(Modules.DefaultAttributeConvertersToColour[0]) + ",\"BorderColour\",\"String\",\"0\",\"0\",\"0\",\"255\",\"true\"]" ),

                /// <param name="边框样式：">
                /// 绘制边框时使用的虚线样式。
                /// </param>
                ( "边框样式：", "Dash:[0,0,0]"),
                
                /// <param name="线条连接：">
                /// 边框转角处使用的线条连接方式。
                /// </param>
                ( "线条连接：", "ComboBox:1[\"斜接\",\"圆角\",\"斜角\"]" ),
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>()
            {

            };

            parametersToChange = new Dictionary<string, object>() { };

            if ((int)previousParameterValues["锚点："] != (int)currentParameterValues["锚点："] && currentParameterValues["位置："] == previousParameterValues["位置："])
            {
                parametersToChange.Add("位置：", new Point(0, 0));
            }

            if ((string)previousParameterValues["属性："] != (string)currentParameterValues["属性："])
            {
                string attributeName = (string)currentParameterValues["属性："];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if (!string.IsNullOrEmpty(attrType) && (string)previousParameterValues["属性类型："] == (string)currentParameterValues["属性类型："] && (string)currentParameterValues["属性类型："] != attrType)
                {
                    parametersToChange.Add("属性类型：", attrType);

                    if (previousParameterValues["属性格式..."] == currentParameterValues["属性格式..."])
                    {
                        if (attrType == "String")
                        {
                            parametersToChange.Add("属性格式...", new FormatterOptions(Modules.DefaultAttributeConverters[0]) { Parameters = new object[] { Modules.DefaultAttributeConverters[0], true } });
                        }
                        else if (attrType == "Number")
                        {
                            parametersToChange.Add("属性格式...", new FormatterOptions(Modules.DefaultAttributeConverters[1]) { Parameters = new object[] { 0, 2.0, 0.0, 0.0, false, true, Modules.DefaultAttributeConverters[1], true } });
                        }
                    }
                }
            }

            if ((string)previousParameterValues["属性类型："] != (string)currentParameterValues["属性类型："])
            {
                string attrType = (string)currentParameterValues["属性类型："];

                if (previousParameterValues["属性格式..."] == currentParameterValues["属性格式..."])
                {
                    if (attrType == "String")
                    {
                        parametersToChange.Add("属性格式...", new FormatterOptions(Modules.DefaultAttributeConverters[0]) { Parameters = new object[] { Modules.DefaultAttributeConverters[0], true } });
                    }
                    else if (attrType == "Number")
                    {
                        parametersToChange.Add("属性格式...", new FormatterOptions(Modules.DefaultAttributeConverters[1]) { Parameters = new object[] { 0, 2.0, 0.0, 0.0, false, true, Modules.DefaultAttributeConverters[1], true } });
                    }
                }
            }

            if ((bool)currentParameterValues["按节点自动配色"])
            {
                controlStatus.Add("不透明度：", ControlStatus.Enabled);
                controlStatus.Add("文字颜色：", ControlStatus.Hidden);
            }
            else
            {
                controlStatus.Add("不透明度：", ControlStatus.Hidden);
                controlStatus.Add("文字颜色：", ControlStatus.Enabled);
            }


            if ((bool)currentParameterValues["按节点自动设置背景"])
            {
                controlStatus.Add("背景不透明度：", ControlStatus.Enabled);
                controlStatus.Add("背景颜色：", ControlStatus.Hidden);
            }
            else
            {
                controlStatus.Add("背景不透明度：", ControlStatus.Hidden);
                controlStatus.Add("背景颜色：", ControlStatus.Enabled);
            }


            if ((bool)currentParameterValues["固定大小"])
            {
                controlStatus.Add("宽度：", ControlStatus.Enabled);
                controlStatus.Add("高度：", ControlStatus.Enabled);
            }
            else
            {
                controlStatus.Add("宽度：", ControlStatus.Hidden);
                controlStatus.Add("高度：", ControlStatus.Hidden);
            }

            if ((bool)currentParameterValues["按节点自动设置边框"])
            {
                controlStatus.Add("边框不透明度：", ControlStatus.Enabled);
                controlStatus.Add("边框颜色：", ControlStatus.Hidden);
            }
            else
            {
                controlStatus.Add("边框不透明度：", ControlStatus.Hidden);
                controlStatus.Add("边框颜色：", ControlStatus.Enabled);
            }

            return true;
        }

        public static Point[] PlotAction(TreeNode tree, Dictionary<string, object> parameterValues, Dictionary<string, Point> coordinates, Graphics graphics)
        {
            List<TreeNode> nodes = tree.GetChildrenRecursive();

            string attribute = (string)parameterValues["属性："];

            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            bool anyMaxMin = false;

            void updateMaxMin(Point pt)
            {
                anyMaxMin = true;
                minX = Math.Min(minX, pt.X);
                maxX = Math.Max(maxX, pt.X);
                minY = Math.Min(minY, pt.Y);
                maxY = Math.Max(maxY, pt.Y);
            }

            static Point rotatePoint(Point pt, double angle)
            {
                return new Point(pt.X * Math.Cos(angle) - pt.Y * Math.Sin(angle), pt.X * Math.Sin(angle) + pt.Y * Math.Cos(angle));
            }

            static Point sumPoint(Point pt1, Point pt2)
            {
                return new Point(pt1.X + pt2.X, pt1.Y + pt2.Y);
            }

            Font fnt = (Font)parameterValues["字体："];

            int showOn = (int)parameterValues["显示于："];
            int anchor = (int)parameterValues["锚点："];

            int alignment = (int)parameterValues["对齐方式："];

            Point delta = (Point)parameterValues["位置："];

            ColourFormatterOptions Fill = (ColourFormatterOptions)parameterValues["文字颜色："];
            Colour defaultFill = Fill.DefaultColour;
            Func<object, Colour?> fillFormatter = Fill.Formatter;


            bool autoColour = (bool)parameterValues["按节点自动配色"];
            double opacity = (double)parameterValues["不透明度："];

            bool backgroundAutoColour = (bool)parameterValues["按节点自动设置背景"];
            double backgroundOpacity = (double)parameterValues["背景不透明度："];

            ColourFormatterOptions BackgroundColour = (ColourFormatterOptions)parameterValues["背景颜色："];
            Colour defaultBackgroundColour = BackgroundColour.DefaultColour;
            Func<object, Colour?> backgroundFormatter = BackgroundColour.Formatter;

            bool fixedSize = (bool)parameterValues["固定大小"];
            Point margin = (Point)parameterValues["边距："];

            NumberFormatterOptions BackgroundWidth = (NumberFormatterOptions)parameterValues["宽度："];
            double defaultBackgroundWidth = BackgroundWidth.DefaultValue;
            Func<object, double?> backgroundWidthFormatter = BackgroundWidth.Formatter;

            NumberFormatterOptions BackgroundHeight = (NumberFormatterOptions)parameterValues["高度："];
            double defaultBackgroundHeight = BackgroundHeight.DefaultValue;
            Func<object, double?> backgroundHeightFormatter = BackgroundHeight.Formatter;

            NumberFormatterOptions BorderThickness = (NumberFormatterOptions)parameterValues["边框粗细："];
            double defaultBorderThickness = BorderThickness.DefaultValue;
            Func<object, double?> borderThicknessFormatter = BorderThickness.Formatter;

            bool borderAutoColour = (bool)parameterValues["按节点自动设置边框"];
            double borderOpacity = (double)parameterValues["边框不透明度："];

            ColourFormatterOptions BorderColour = (ColourFormatterOptions)parameterValues["边框颜色："];
            Colour defaultBorderColour = BorderColour.DefaultColour;
            Func<object, Colour?> borderColourFormatter = BorderColour.Formatter;

            LineJoins join = (LineJoins)(int)parameterValues["线条连接："];
            LineDash dash = (LineDash)parameterValues["边框样式："];

            double orientation = (double)parameterValues["方向："] * Math.PI / 180;
            int orientationReference = (int)parameterValues["参照："];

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

            if (anchor == 2)
            {
                anchor = 4;
            }

            if (anchor == 3)
            {
                anchor = 5;
            }

            if (anchor == 1)
            {
                anchor += branchReference;
            }

            if (orientationReference == 1)
            {
                orientationReference += branchReference;
            }

            bool excludeCartoonNodes = (bool)parameterValues["排除卡通节点"];

            Func<object, string> formatter = ((FormatterOptions)parameterValues["属性格式..."]).Formatter;

            Point rootPoint = coordinates[Modules.RootNodeId];
            coordinates.TryGetValue("92aac276-3af7-4506-a263-7220e0df5797", out Point circularCenter);

            foreach (TreeNode node in nodes)
            {
                if ((showOn == 2 || (showOn == 0 && node.Children.Count == 0) || (showOn == 1 && node.Children.Count > 0)) && (!excludeCartoonNodes || !node.Attributes.ContainsKey("0c3400fd-8872-4395-83bc-a5dc5f4967fe")))
                {
                    string attributeValue = "";

                    if (node.Attributes.TryGetValue(attribute, out object attributeObject) && attributeObject != null)
                    {
                        attributeValue = formatter(attributeObject);
                    }

                    if (!string.IsNullOrEmpty(attributeValue))
                    {
                        Colour fillColour = defaultFill;

                        if (!autoColour)
                        {
                            if (node.Attributes.TryGetValue(Fill.AttributeName, out object fillAttributeObject) && fillAttributeObject != null)
                            {
                                fillColour = fillFormatter(fillAttributeObject) ?? defaultFill;
                            }
                        }
                        else
                        {
                            fillColour = Modules.AutoColour(node).WithAlpha(opacity);
                        }

                        Colour backgroundColour = defaultBackgroundColour;

                        if (!backgroundAutoColour)
                        {
                            if (node.Attributes.TryGetValue(BackgroundColour.AttributeName, out object backgroundAttributeObject) && backgroundAttributeObject != null)
                            {
                                backgroundColour = backgroundFormatter(backgroundAttributeObject) ?? defaultBackgroundColour;
                            }
                        }
                        else
                        {
                            backgroundColour = Modules.AutoColour(node).WithAlpha(backgroundOpacity);
                        }

                        Colour borderColour = defaultBorderColour;

                        if (!borderAutoColour)
                        {
                            if (node.Attributes.TryGetValue(BorderColour.AttributeName, out object borderColourAttributeObject) && borderColourAttributeObject != null)
                            {
                                borderColour = backgroundFormatter(borderColourAttributeObject) ?? defaultBorderColour;
                            }
                        }
                        else
                        {
                            borderColour = Modules.AutoColour(node).WithAlpha(borderOpacity);
                        }

                        IEnumerable<FormattedText> formattedText;

                        if (fnt.FontFamily.IsStandardFamily)
                        {
                            formattedText = FormattedText.Format(attributeValue, (FontFamily.StandardFontFamilies)Array.IndexOf(FontFamily.StandardFamilies, fnt.FontFamily.FileName), fnt.FontSize);
                        }
                        else
                        {
                            formattedText = FormattedText.Format(attributeValue, fnt, fnt, fnt, fnt);
                        }

                        Font.DetailedFontMetrics textSize = formattedText.Measure();

                        double backgroundWidth = defaultBackgroundWidth;
                        double backgroundHeight = defaultBackgroundHeight;

                        if (fixedSize)
                        {
                            if (node.Attributes.TryGetValue(BackgroundWidth.AttributeName, out object backgroundWidthAttributeObject) && backgroundWidthAttributeObject != null)
                            {
                                backgroundWidth = backgroundWidthFormatter(backgroundWidthAttributeObject) ?? defaultBackgroundWidth;
                            }

                            if (node.Attributes.TryGetValue(BackgroundHeight.AttributeName, out object backgroundHeightAttributeObject) && backgroundHeightAttributeObject != null)
                            {
                                backgroundHeight = backgroundHeightFormatter(backgroundHeightAttributeObject) ?? defaultBackgroundHeight;
                            }
                        }
                        else
                        {
                            backgroundWidth = textSize.Width + margin.X * 2;
                            backgroundHeight = textSize.Height + margin.Y * 2;
                        }

                        double borderThickness = defaultBorderThickness;

                        if (node.Attributes.TryGetValue(BorderThickness.AttributeName, out object borderThicknessAttributeObject) && borderThicknessAttributeObject != null)
                        {
                            borderThickness = backgroundWidthFormatter(borderThicknessAttributeObject) ?? defaultBorderThickness;
                        }

                        Point point = coordinates[node.Id];

                        Point anglePoint = point;

                        if ((anchor == 1 || orientationReference == 1) && node.Parent != null)
                        {
                            Point parentPoint = coordinates[node.Parent.Id];

                            TreeNode parent = node.Parent;

                            while (point.Y - parentPoint.Y == 0 && point.X - parentPoint.X == 0 && parent.Parent != null)
                            {
                                parent = parent.Parent;
                                parentPoint = coordinates[parent.Id];
                            }

                            Point pA = coordinates[parent.Children[0].Id];
                            Point pB = coordinates[parent.Children[^1].Id];

                            double numerator = pA.Y + pB.Y - 2 * parentPoint.Y;
                            double denominator = pA.X + pB.X - 2 * parentPoint.X;

                            if (Math.Abs(numerator) > 1e-5 && Math.Abs(denominator) > 1e-5)
                            {
                                double m = numerator / denominator;

                                double x = (m * (parentPoint.Y - point.Y + m * point.X) + parentPoint.X) / (m * m + 1);
                                double y = parentPoint.Y - (x - parentPoint.X) / m;

                                anglePoint = new Point(x, y);
                            }
                            else if (Math.Abs(numerator) > 1e-5)
                            {
                                anglePoint = new Point(point.X, parentPoint.Y);
                            }
                            else if (Math.Abs(denominator) > 1e-5)
                            {
                                anglePoint = new Point(parentPoint.X, point.Y);
                            }
                            else
                            {
                                anglePoint = point;
                            }
                        }

                        if (anchor > 0 && node.Parent != null)
                        {
                            Point parentPoint = coordinates[node.Parent.Id];

                            if (anchor == 1)
                            {
                                point = new Point((point.X + anglePoint.X) * 0.5, (point.Y + anglePoint.Y) * 0.5);
                            }
                            else if (anchor == 2)
                            {
                                point = new Point((point.X + parentPoint.X) * 0.5, (point.Y + parentPoint.Y) * 0.5);
                            }
                            else if (anchor == 3)
                            {
                                double parentR = parentPoint.Modulus();
                                double myR = point.Modulus();
                                double myTheta = Math.Atan2(point.Y, point.X);

                                point = new Point((parentR + myR) * 0.5 * Math.Cos(myTheta), (parentR + myR) * 0.5 * Math.Sin(myTheta));
                            }
                        }
                        else if (anchor > 0 && node.Parent == null)
                        {
                            Point parentPoint = coordinates[Modules.RootNodeId];
                            point = new Point((point.X + parentPoint.X) * 0.5, (point.Y + parentPoint.Y) * 0.5);
                        }

                        if (anchor == 4)
                        {
                            if (branchReference == 2)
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
                            }
                            else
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
                            }
                        }



                        double rotationAngle = 0;

                        if (orientationReference > 0 && node.Parent != null)
                        {
                            if (orientationReference == 1)
                            {
                                double angle = Math.Atan2(point.Y - anglePoint.Y, point.X - anglePoint.X);
                                rotationAngle += angle;
                            }
                            else if (orientationReference == 2)
                            {
                                Point parentPoint = coordinates[node.Parent.Id];

                                TreeNode parent = node.Parent;

                                while (point.Y - parentPoint.Y == 0 && point.X - parentPoint.X == 0 && parent.Parent != null)
                                {
                                    parent = parent.Parent;
                                    parentPoint = coordinates[parent.Id];
                                }

                                double angle = Math.Atan2(point.Y - parentPoint.Y, point.X - parentPoint.X);
                                rotationAngle += angle;
                            }
                            else if (orientationReference == 3)
                            {
                                Point pt = coordinates[node.Id];

                                rotationAngle += Math.Atan2(pt.Y, pt.X);
                            }
                        }
                        else if (orientationReference > 0 && node.Parent == null)
                        {
                            if (orientationReference != 3)
                            {
                                Point parentPoint = coordinates[Modules.RootNodeId];
                                double angle = Math.Atan2(point.Y - parentPoint.Y, point.X - parentPoint.X);
                                rotationAngle += angle;
                            }
                            else
                            {
                                Point pt = coordinates[node.Id];

                                rotationAngle += Math.Atan2(pt.Y, pt.X);
                            }
                        }

                        while (Math.Abs(rotationAngle) > Math.PI)
                        {
                            rotationAngle -= 2 * Math.PI * Math.Sign(rotationAngle);
                        }

                        if (anchor == 5)
                        {
                            double referenceAngle = rotationAngle;

                            if (coordinates.TryGetValue("68e25ec6-5911-4741-8547-317597e1b792", out Point coordinateReference))
                            {
                                referenceAngle = Math.Atan2(coordinateReference.Y, coordinateReference.X);
                            }

                            if (branchReference == 0)
                            {
                                point = coordinates[node.Id];

                                Point branchVector = new Point(Math.Cos(referenceAngle), Math.Sin(referenceAngle));

                                double d = (rootPoint.X - point.X) * branchVector.X + (rootPoint.Y - point.Y) * branchVector.Y;

                                Point proj = new Point(point.X + d * branchVector.X, point.Y + d * branchVector.Y);

                                point = proj;
                            }
                            else if (branchReference == 1)
                            {
                                point = coordinates[Modules.RootNodeId];
                            }
                            else if (branchReference == 2)
                            {
                                point = circularCenter;
                            }
                        }

                        graphics.Save();

                        graphics.Translate(point.X, point.Y);
                        graphics.Rotate(rotationAngle);

                        graphics.Translate(delta.X, delta.Y);
                        graphics.Rotate(orientation);

                        double totalAngle = rotationAngle + orientation;

                        while (totalAngle > Math.PI)
                        {
                            totalAngle -= 2 * Math.PI;
                        }

                        while (totalAngle < -Math.PI)
                        {
                            totalAngle += 2 * Math.PI;
                        }

                        if (anchor == 0 || anchor == 4 || anchor == 5)
                        {
                            if (backgroundColour.A > 0)
                            {
                                if (alignment == 0 || alignment == 1)
                                {
                                    graphics.FillRectangle(-margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, backgroundColour, tag: node.Id);
                                }
                                else if (alignment == 2)
                                {
                                    graphics.FillRectangle(-backgroundWidth * 0.5, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, backgroundColour, tag: node.Id);
                                }
                                else if (alignment == 3)
                                {
                                    graphics.FillRectangle(-backgroundWidth + margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, backgroundColour, tag: node.Id);
                                }
                            }

                            if (borderColour.A > 0 && borderThickness > 0)
                            {
                                if (alignment == 0 || alignment == 1)
                                {
                                    graphics.StrokeRectangle(-margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, borderColour, borderThickness, lineJoin: join, lineDash: dash, tag: node.Id);
                                }
                                else if (alignment == 2)
                                {
                                    graphics.StrokeRectangle(-backgroundWidth * 0.5, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, borderColour, borderThickness, lineJoin: join, lineDash: dash, tag: node.Id);
                                }
                                else if (alignment == 3)
                                {
                                    graphics.StrokeRectangle(-backgroundWidth + margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, borderColour, borderThickness, lineJoin: join, lineDash: dash, tag: node.Id);
                                }
                            }

                            if (fillColour.A > 0)
                            {
                                if (Math.Abs(totalAngle) < Math.PI / 2)
                                {
                                    if (alignment == 0 || alignment == 1)
                                    {
                                        graphics.FillText(0, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 2)
                                    {
                                        graphics.FillText(-textSize.Width * 0.5, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 3)
                                    {
                                        graphics.FillText(-textSize.Width, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }

                                }
                                else
                                {
                                    graphics.Save();
                                    graphics.Rotate(Math.PI);

                                    if (alignment == 0 || alignment == 1)
                                    {
                                        graphics.FillText(-textSize.Width, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 2)
                                    {
                                        graphics.FillText(-textSize.Width * 0.5, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 3)
                                    {
                                        graphics.FillText(0, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }

                                    graphics.Restore();
                                }
                            }

                            if (alignment == 0 || alignment == 1)
                            {
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-margin.X - borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-margin.X - borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + margin.X) + borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + margin.X) + borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                            }
                            else if (alignment == 2)
                            {
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) - borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) - borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) * 0.5 + borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) * 0.5 + borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                            }
                            else if (alignment == 3)
                            {
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + margin.X) - borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + margin.X) - borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(margin.X + borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(margin.X + borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                            }
                        }
                        else if (anchor == 1 || anchor == 2 || anchor == 3)
                        {
                            if (backgroundColour.A > 0)
                            {
                                if (alignment == 0 || alignment == 2)
                                {
                                    graphics.FillRectangle(-backgroundWidth * 0.5, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, backgroundColour, tag: node.Id);
                                }
                                else if (alignment == 1)
                                {
                                    graphics.FillRectangle(-margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, backgroundColour, tag: node.Id);
                                }
                                else if (alignment == 3)
                                {
                                    graphics.FillRectangle(-backgroundWidth + margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, backgroundColour, tag: node.Id);
                                }
                            }

                            if (borderColour.A > 0 && borderThickness > 0)
                            {
                                if (alignment == 0 || alignment == 2)
                                {
                                    graphics.StrokeRectangle(-backgroundWidth * 0.5, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, borderColour, borderThickness, lineJoin: join, lineDash: dash, tag: node.Id);
                                }
                                else if (alignment == 1)
                                {
                                    graphics.StrokeRectangle(-margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, borderColour, borderThickness, lineJoin: join, lineDash: dash, tag: node.Id);
                                }
                                else if (alignment == 3)
                                {
                                    graphics.StrokeRectangle(-backgroundWidth + margin.X, -backgroundHeight * 0.5, backgroundWidth, backgroundHeight, borderColour, borderThickness, lineJoin: join, lineDash: dash, tag: node.Id);
                                }
                            }

                            if (fillColour.A > 0)
                            {
                                if (Math.Abs(totalAngle) < Math.PI / 2)
                                {
                                    if (alignment == 0 || alignment == 2)
                                    {
                                        graphics.FillText(-textSize.Width * 0.5, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 1)
                                    {
                                        graphics.FillText(0, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 3)
                                    {
                                        graphics.FillText(-textSize.Width, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                }
                                else
                                {
                                    graphics.Save();
                                    graphics.Rotate(Math.PI);
                                    if (alignment == 0 || alignment == 2)
                                    {
                                        graphics.FillText(-textSize.Width * 0.5, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 1)
                                    {
                                        graphics.FillText(-textSize.Width, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }
                                    else if (alignment == 3)
                                    {
                                        graphics.FillText(0, 0, formattedText, fillColour, TextBaselines.Middle, tag: node.Id);
                                    }

                                    graphics.Restore();
                                }
                            }

                            if (alignment == 0 || alignment == 2)
                            {
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) * 0.5 - borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) * 0.5 - borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) * 0.5 + borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + 2 * margin.X) * 0.5 + borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                            }
                            else if (alignment == 1)
                            {
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-margin.X - borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-margin.X - borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + margin.X) + borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(Math.Max(backgroundWidth, textSize.Width + margin.X) + borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                            }
                            else if (alignment == 3)
                            {
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + margin.X) - borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(-Math.Max(backgroundWidth, textSize.Width + margin.X) - borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(margin.X + borderThickness * 0.5, -Math.Max(textSize.Height, backgroundHeight) * 0.5 - borderThickness * 0.5), orientation)), rotationAngle)));
                                updateMaxMin(sumPoint(point, rotatePoint(sumPoint(delta, rotatePoint(new Point(margin.X + borderThickness * 0.5, Math.Max(textSize.Height, backgroundHeight) * 0.5 + borderThickness * 0.5), orientation)), rotationAngle)));
                            }
                        }

                        graphics.Restore();
                    }
                }
            }

            if (anyMaxMin)
            {
                return new Point[] { new Point(minX, minY), new Point(maxX, maxY) };
            }
            else
            {
                return new Point[] { new Point(), new Point() };
            }
        }
    }
}

