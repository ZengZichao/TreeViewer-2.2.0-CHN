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

﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using PhyloTree;
using TreeViewer;
using Avalonia;
using Avalonia.Controls;
using VectSharp;
using System.Runtime.InteropServices;

namespace ParseTipStates
{
    /// <summary>
    /// 此模块可用于从作为附件加载的单独文件中解析树节点的属性。
    /// </summary>
    /// 
    /// <description>
    /// <![CDATA[
    /// ## 更多信息
    /// 
    /// 此模块可用于从文本文件读取“复杂”属性。如果只是想加载“存在-缺失”
    /// 数据，_添加属性_ 模块也可能适合您的需求。
    /// 
    /// 此模块读取文本文件的每一行，并使用所选分隔符进行拆分。您可以选择文件中
    /// 哪一列包含要与节点的指定属性匹配的值。其他列表示将附加到匹配分类单元
    /// 的属性。
    /// 
    /// 可以一次解析多个属性；如果存在标题行，则可以使用它来指定要加载的
    /// 属性名称。或者，可以通过[列标题](#column-headers)参数指定要加载的属性。这些标题应与文件中
    /// 各列的标题相对应。如果[匹配列](#match-column)为 `1`，则可以省略
    /// 第一列的标题（该列将与[匹配属性](#match-attribute)匹配）。否则，必须为
    /// [匹配列](#match-column)提供标题，即使该标题不会被使用。
    /// 
    /// 例如，假设：
    ///  * [分隔符](#separator)为 `\s`（即空白字符）
    ///  * [匹配列](#match-column)为 `1`
    ///  * [匹配属性](#match-attribute)为 `Name`（且[匹配属性类型](#match-attribute-type)为 `String`）
    ///  * [列标题](#column-headers)为 `State1 State2`
    /// 
    /// 在这种情况下，以下文件将为名为 `Nostoc` 的分类单元分配值为 `A` 的 `State1` 和值为 `5` 的 `State2`，并为
    /// 名为 `Synechococcus` 的分类单元分配值为 `B` 的 `State1` 和值为 `3` 的 `State2`：
    /// 
    /// ```
    /// Nostoc          A   5
    /// Synechococcus   B   3
    /// ```
    ///
    /// 相反，考虑以下情况：
    ///  * [分隔符](#separator)为 `,`（即逗号）
    ///  * [匹配列](#match-column)为 `2`
    ///  * [匹配属性](#match-attribute)为 `Name`（且[匹配属性类型](#match-attribute-type)为 `String`）
    ///  * [列标题](#column-headers)为 `State1,Genus,State2`
    /// 
    /// 在这里，以下文件将为名为 `Nostoc` 的分类单元分配值为 `A` 的 `State1` 和值为 `5` 的 `State2`，并为
    /// 名为 `Synechococcus` 的分类单元分配值为 `B` 的 `State1` 和值为 `3` 的 `State2`：
    /// 
    /// ```
    /// A,Nostoc,5
    /// B,Synechococcus,3
    /// ```
    /// 
    /// `预览` 按钮可用于根据当前设置预览文件中数据的解析结果。
    /// ]]>
    /// </description>

    public static class MyModule
    {
        public const string Name = "解析节点状态";
        public const string HelpText = "从附件加载节点状态数据。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("2.1.3");
        public const string Id = "716b55a3-02d9-4007-a830-8326d407b24c";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAABlSURBVDhPY2SYV/yfARdI6mUEUUVFRTjVMEFpssGoAVQwYOABY2fkVpyJpHy5NzghIQOv2o3/tzX7w8VHUjSC/A7EDlC2A4gPYpPiAkcg3g9hgmkQn3gDgCF/AEiBNYFoCJ+BAQA6NRzgaIL55gAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACISURBVEhLY2SYV/yfgViQ1MsIooqKiojWwwSlaQZGLSAIRi0gCEYtGAGAsTNyK9EFV/lyb3Bhhw141W78v63ZH0N+NBURBKMWEAQUWQBKmkDsAOWCAYgPEodyKfaBIxDvh1kCpfdDxcGAIguAGesAkAJbAhaAGg4VBwOK4wDJEhBAMZyBgYEBAM31JvCuv471AAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACzSURBVFhHY2SYV/yfgRyQ1MsIZYFBUVERWeYwQekBA6MOGHXAqANGHTDqgFEHjIJRwNgZuZWslkz5cm+UFhEu4FW7EWz+tmZ/rOpHs+GoA0YdMPwcAMz3W0B5H4gdoEJwABKDym2BCtEkBLyh9H5kR0DZ+yE8uBqaOMARSoNACZQGAWQ2XA3VHQAscg8AKZgFcJ8CAYztCFUDBjRJhGiOQAYoloMATRwAAlgcgWE5AwMDAwDUYDD82LV19wAAAABJRU5ErkJggg==";
        private static string Icon48Base64 = "iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmHAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEMSURBVGhD7ZixDoIwFEWLX6arDs6ufgIOTkaNk4O/4OrsoCv+GfbBk5RYWjSEC8k9CXktgXJPgDxCYq6b3HTN+pLoqEaapp1fa6J1tFAADQXQUAANBdBQAA0F0FAADQXQUADN6AUIIQRLcl49Ov/dt70tvL8WY8x394Mt+3Jmjs/TUuZBhtYHPuEFd9wIOzEaCqChABoKoOldQLqt3XLdpro7ihzrnFd1aMQdcDts1kZCj8nKWUG1xhAeoaCEJ3wNhMBMq4tXIhC+WqN3AfuF+bLFK6HVxRte1yiAPEIBiRi18ALsHfhD4iu8AH2Jf5DwhhegAkILicbwAlxACEgEwwuDEBA8EtHwxhjzBue3Vijn46yZAAAAAElFTkSuQmCC";
        private static string Icon64Base64 = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAYAAACqaXHeAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAFuSURBVHhe7ZqxbsIwGISdPlm7tgNz1z5COnSqoGLqwCuwMneAlb4ZzcGBkta4NqDIv/77pOjiSLFynyCypTRh+boLY/KyaHgWpW3bUZ/njukWCWC6RQKYbpEAplskgOkWCWC6RQKYbpEAplskgOkWCWC6RQKYbpEAplskgOkWCWAKIYQQQrij+Xxej/pNztvqKfmNUCmP71+zLqaHUfjYzCcYZ2N6JfirPJjyWjbWl8L98kdi186izRDTLRLAdIsEMN0iAUy3SADTLVULwLq+O3Y87nm5GNzbm2ewV6hWAB+0v67fogjPs+E928Noz2DDVPMvILapKZIQKX/kNLfFd0CWhET5ATULeGDGSErIKH+au1oBm/nku4ukBGaMZHnOvafqv0CGhFIG5UH174AbSvhTHph4Cd5AQrQ8MCEAXCHhbHlgRgC4QEKyPDAlABRI+Lc8MCcAZEjIKg9MCgAJCdnlgVkBICKhqHwIIfwAVld0RFDqXp8AAAAASUVORK5CYII=";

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

        public static Page GetIcon32(double scaling)
        {
            byte[] bytes;

            if (scaling <= 1)
            {

                bytes = Convert.FromBase64String(Icon32Base64);
            }
            else if (scaling <= 1.5)
            {
                bytes = Convert.FromBase64String(Icon48Base64);
            }
            else
            {
                bytes = Convert.FromBase64String(Icon64Base64);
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
                ( "ParentWindow", "Window:" ),

                ("Parsing", "Group:4"),
                
                /// <param name="Data file:">
                /// 此参数用于选择包含待解析数据文件的附件。
                /// </param>
                ("Data file:", "Attachment:"),
                
                /// <param name="Lines to skip:">
                /// 此参数确定文件开头要跳过的行数（例如数据文件包含标题行时很有用）。
                /// 注意，如果希望[使用标题行指定列标题](#use-first-row-as-header)，
                /// 则不能跳过该行。
                /// </param>
                ("Lines to skip:", "NumericUpDown:0[\"0\",\"Infinity\",\"1\",\"0\"]"),
                
                /// <param name="Separator:" default="`\s`">
                /// 此参数包含用于拆分数据文件各行的分隔符。如果勾选[正则表达式](#regex)复选框，
                /// 则可以使用正则表达式转义字符，包括：
                /// 
                /// * `\t` 匹配制表符
                /// * `\s` 匹配空白字符（例如空格或制表符）
                /// 
                /// 注意，由于空元素本来就会被丢弃，因此连续出现多个分隔符不会有问题
                /// （例如 `A     B` 与 `A B` 的解析效果相同）。
                /// </param>
                ("Separator:", "TextBox:\\s"),
                
                /// <param name="Regex">
                /// 如果勾选此复选框，则使用正则表达式匹配分隔符。这样可以例如
                /// 使用转义字符或执行高级匹配（例如，启用此选项后，可使用 `\s|,|;`
                /// 作为分隔符，解析由空格、逗号和/或分号分隔状态的文件）。
                /// </param>
                ("Regex", "CheckBox:true"),

                ("Matching", "Group:3"),

                /// <param name="Match column:">
                /// 此参数确定包含与[匹配属性](#match-attribute)进行比较的值的列。
                /// </param>
                ("Match column:", "NumericUpDown:1[\"1\",\"Infinity\",\"1\",\"0\"]"),

                /// <param name="Match attribute:">
                /// 此参数确定与[匹配列](#match-column)中的值进行比较的属性。
                /// </param>
                ("Match attribute:", "AttributeSelector:Name"),

                /// <param name="Match attribute type:">
                /// 此参数确定[匹配属性](#match-attribute)的类型。
                /// </param>
                ("Match attribute type:", "AttributeType:String"),

                ("New attribute", "Group:4"),
                
                /// <param name="Attribute(s):" default="`State`" display="">
                /// 此参数确定用于存储所解析状态的属性名称。如果需要从文件中解析多个属性，
                /// 可以将此参数设为一个字符串，它将按照与数据相同的分隔符进行拆分
                /// （例如，如果分隔符为 `;`，且要解析的属性名为 `State1`
                /// 和 `State2`，则此参数的可选值为 `State1;State2`）。
                /// </param>
                ("Attribute(s):", "TextBox:State"),

                /// <param name="Use first row as header">
                /// 如果勾选此复选框，则假定数据文件的第一行为标题行，其中包含用于存储所解析状态的
                /// 属性名称。如果未勾选此复选框，则需要在[列标题](#column-headers)参数中
                /// 手动指定列标题。
                /// </param>
                ("Use first row as header", "CheckBox:false" ),

                /// <param name="Column header(s):" default="`State`">
                /// 此参数应包含文件中数据列的标题。这些标题也将用作
                /// 存储所解析状态的属性名称。不同列的名称应使用与数据相同的分隔符分隔
                /// （例如，如果分隔符为 `;`，且要解析的属性名为 `State1`
                /// 和 `State2`，则此参数的可选值为 `State1;State2`）。
                /// 
                /// 如果[匹配列](#match-column)为 `1`，则可以省略第一列的标题。否则，应为所有列提供标题；
                /// 没有对应标题的数据列将被忽略。
                /// </param>
                ("Column header(s):", "TextBox:State"),

                ("Multiple attributes should use the same separator as the data", "Label:[\"Left\",\"Italic\",\"#808080\"]"),

                /// <param name="Attribute type: ">
                /// 此参数确定所解析属性的类型。如果为 `String`，则即使内容表示数字，
                /// 也会将属性存储为字符串（例如，数字 `1` 将存储为字符串 `"1"`）。根据您打算如何分析数据，
                /// 这可能符合也可能不符合预期；例如，如果属性表示离散字符状态，
                /// 则应将其解析为字符串；如果表示连续字符状态，
                /// 则将其解析为数字可能更合适。
                /// 
                /// 如果所选值为 `String` 或 `Number`，则该设置将应用于数据中的所有列。相反，如果所选值为 `Auto`，
                /// 则将分别评估每个属性，确定其是否可以表示为
                /// String 或 Number。
                /// </param>
                ("Attribute type: ", "ComboBox:2[\"String\",\"Number\",\"Auto\"]"),
                
                /// <param name="PreviewApplyButtons" display="预览/应用">
                /// The `Preview` button shows a preview of the data that will be parsed from the selected attachment file. The `Apply`
                /// button applies the changes to the other parameters and signals to the downstream modules that the tree should be
                /// redrawn.
                /// </param>
                ("PreviewApplyButtons", "Buttons:[\"预览\",\"应用\"]")
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>() { { "Attribute(s):", ControlStatus.Hidden } };
            parametersToChange = new Dictionary<string, object>() { { "PreviewApplyButtons", -1 } };

            if ((string)currentParameterValues["Attribute(s):"] != "State" && (string)currentParameterValues["Column header(s):"] == "State")
            {
                parametersToChange["Column header(s):"] = (string)currentParameterValues["Attribute(s):"];
            }

            if ((string)previousParameterValues["Match attribute:"] != (string)currentParameterValues["Match attribute:"])
            {
                string attributeName = (string)currentParameterValues["Match attribute:"];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if (!string.IsNullOrEmpty(attrType) && (string)previousParameterValues["Match attribute type:"] == (string)currentParameterValues["Match attribute type:"])
                {
                    parametersToChange.Add("Match attribute type:", attrType);
                }
            }

            Attachment previousAttachment = (Attachment)previousParameterValues["Data file:"];
            Attachment newAttachment = (Attachment)currentParameterValues["Data file:"];

            if ((int)currentParameterValues["PreviewApplyButtons"] == 0)
            {
                ShowPreview((MainWindow)currentParameterValues["ParentWindow"], currentParameterValues);
            }

            if ((bool)currentParameterValues["Use first row as header"])
            {
                controlStatus["Column header(s):"] = ControlStatus.Hidden;
                controlStatus["Multiple attributes should use the same separator as the data"] = ControlStatus.Hidden;
            }
            else
            {
                controlStatus["Column header(s):"] = ControlStatus.Enabled;
                controlStatus["Multiple attributes should use the same separator as the data"] = ControlStatus.Enabled;
            }

            return (int)currentParameterValues["PreviewApplyButtons"] == 1 || (previousAttachment != newAttachment);
        }

        private static async void ShowPreview(MainWindow window, Dictionary<string, object> parameterValues)
        {
            if (window != null)
            {
                try
                {
                    int skipLines = (int)(double)parameterValues["Lines to skip:"];
                    string separatorString = (string)parameterValues["Separator:"];
                    bool separatorRegex = (bool)parameterValues["Regex"];

                    int attributeType = (int)parameterValues["Attribute type: "];

                    string attributeName = (string)parameterValues["Column header(s):"];
                    Attachment attachment = (Attachment)parameterValues["Data file:"];
                    int matchColumn = (int)(double)parameterValues["Match column:"];
                    string matchAttribute = (string)parameterValues["Match attribute:"];
                    string matchAttributeType = (string)parameterValues["Match attribute type:"];

                    bool useHeaderRow = (bool)parameterValues["Use first row as header"];

                    if (attachment != null)
                    {
                        Regex separator;

                        if (separatorRegex)
                        {
                            separator = new Regex(separatorString);
                        }
                        else
                        {
                            separator = new Regex(Regex.Escape(separatorString));
                        }

                        string[] lines = attachment.GetLines();

                        List<object[]> attributes = new List<object[]>();

                        string[] attributeNames;

                        if (useHeaderRow)
                        {
                            try
                            {
                                string[] splitLine = (from el in separator.Split(lines[skipLines]) where !string.IsNullOrEmpty(el) select el).ToArray();
                                attributeNames = splitLine;
                            }
                            catch
                            {
                                attributeNames = new string[0];
                            }
                        }
                        else
                        {
                            attributeNames = (from el in separator.Split(Regex.Unescape(attributeName)) where !string.IsNullOrEmpty(el) select el.Trim()).ToArray();
                        }

                        for (int i = skipLines + (useHeaderRow ? 1 : 0); i < lines.Length; i++)
                        {
                            if (!string.IsNullOrEmpty(lines[i]))
                            {
                                string[] splitLine = (from el in separator.Split(lines[i]) where !string.IsNullOrEmpty(el) select el).ToArray();
                                if (splitLine.Length > matchColumn)
                                {
                                    object[] attribute = new object[splitLine.Length];
                                    for (int j = 0; j < splitLine.Length; j++)
                                    {
                                        if (attributeType == 0)
                                        {
                                            attribute[j] = splitLine[j];
                                        }
                                        else if (attributeType == 1)
                                        {
                                            if (double.TryParse(splitLine[j], out double parsed))
                                            {
                                                attribute[j] = parsed;
                                            }
                                            else
                                            {
                                                attribute[j] = double.NaN;
                                            }
                                        }
                                        else if (attributeType == 2)
                                        {
                                            if (double.TryParse(splitLine[j], out double parsed))
                                            {
                                                attribute[j] = parsed;
                                            }
                                            else
                                            {
                                                attribute[j] = splitLine[j];
                                            }
                                        }
                                    }

                                    attributes.Add(attribute);
                                }
                            }
                        }


                        ChildWindow previewWindow = new ChildWindow() { FontFamily = window.FontFamily, FontSize = 14, Icon = window.Icon, Width = 800, Height = 450, Title = "数据预览", WindowStartupLocation = WindowStartupLocation.CenterOwner };

                        Grid windowGrid = new Grid() { Margin = new Thickness(10) };
                        windowGrid.RowDefinitions.Add(new RowDefinition(0, GridUnitType.Auto));
                        windowGrid.RowDefinitions.Add(new RowDefinition(0, GridUnitType.Auto));
                        windowGrid.RowDefinitions.Add(new RowDefinition(0, GridUnitType.Auto));
                        windowGrid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
                        previewWindow.Content = windowGrid;

                        Avalonia.Controls.Grid headerGrid = new Avalonia.Controls.Grid() { Margin = new Avalonia.Thickness(0, 0, 0, 5) };
                        headerGrid.ColumnDefinitions.Add(new Avalonia.Controls.ColumnDefinition(0, Avalonia.Controls.GridUnitType.Auto));
                        headerGrid.ColumnDefinitions.Add(new Avalonia.Controls.ColumnDefinition(1, Avalonia.Controls.GridUnitType.Star));
                        headerGrid.Children.Add(new DPIAwareBox(GetIcon32) { Width = 32, Height = 32 });

                        {
                            Avalonia.Controls.TextBlock blk = new Avalonia.Controls.TextBlock() { FontSize = 16, Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(0, 114, 178)), Text = "数据预览", Margin = new Avalonia.Thickness(10, 0, 0, 0), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
                            Avalonia.Controls.Grid.SetColumn(blk, 1);
                            headerGrid.Children.Add(blk);
                        }

                        windowGrid.Children.Add(headerGrid);



                        StackPanel rowCountPanel = new StackPanel() { Orientation = Avalonia.Layout.Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 5), HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left };
                        rowCountPanel.Children.Add(new TextBlock() { Text = "预览行数：", VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center });
                        NumericUpDown rowCountNud = new NumericUpDown() { Minimum = 1, Maximum = attributes.Count, Value = Math.Min(50, attributes.Count), Margin = new Thickness(5, 0, 0, 0), Width = 150, FormatString = "0" };
                        rowCountPanel.Children.Add(rowCountNud);
                        Grid.SetRow(rowCountPanel, 1);
                        windowGrid.Children.Add(rowCountPanel);

                        StackPanel legendPanel = new StackPanel() { Orientation = Avalonia.Layout.Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 5), HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left };

                        legendPanel.Children.Add(new Avalonia.Controls.Shapes.Rectangle() { Width = 12, Height = 12, Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(0, 78, 138)), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center });

                        legendPanel.Children.Add(new TextBlock() { Text = "字符串值", VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 13, Margin = new Thickness(5, 0, 0, 0) });

                        legendPanel.Children.Add(new Avalonia.Controls.Shapes.Rectangle() { Width = 12, Height = 12, Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(166, 55, 0)), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) });
                        legendPanel.Children.Add(new TextBlock() { Text = "数值", VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 13, Margin = new Thickness(5, 0, 0, 0) });

                        Grid.SetRow(legendPanel, 2);
                        windowGrid.Children.Add(legendPanel);

                        ScrollViewer scroller = new ScrollViewer() { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, Padding = new Avalonia.Thickness(0, 0, 16, 16), AllowAutoHide = false };
                        Grid.SetRow(scroller, 3);
                        windowGrid.Children.Add(scroller);

                        BuildPreviewTable(rowCountNud, attributes, matchColumn, attributeNames, scroller);

                        rowCountNud.ValueChanged += (s, e) =>
                        {
                            BuildPreviewTable(rowCountNud, attributes, matchColumn, attributeNames, scroller);
                        };

                        await previewWindow.ShowDialog2(window);
                    }
                    else
                    {
                        await new MessageBox("注意！", "未选择附件！").ShowDialog2(window);
                    }
                }
                catch (Exception ex)
                {
                    await new MessageBox("错误！", string.Format(Zh.T("An error occurred while loading the preview!\n{0}"), ex.Message)).ShowDialog2(window);
                }
            }

        }

        private static void BuildPreviewTable(NumericUpDown rowCountNud, List<object[]> attributes, int matchColumn, string[] attributeNames, ScrollViewer scroller)
        {
            int previewRows = Math.Min((int)rowCountNud.Value, attributes.Count);

            Grid previewGrid = new Grid();
            previewGrid.RowDefinitions.Add(new RowDefinition(0, GridUnitType.Auto));

            int columnCount = (from el in attributes select el.Length).Max();

            for (int i = 0; i < columnCount; i++)
            {
                previewGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star) { MinWidth = 150 });
            }

            if (matchColumn == 1 && attributeNames.Length < columnCount)
            {
                {
                    TextBlock blk = new TextBlock()
                    {
                        FontWeight = Avalonia.Media.FontWeight.Bold,
                        FontStyle = Avalonia.Media.FontStyle.Italic,
                        Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(128, 128, 128)),
                        Text = "[match column]",
                        Margin = new Thickness(5),
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    };
                    previewGrid.Children.Add(blk);
                }

                for (int i = 0; i < attributeNames.Length; i++)
                {
                    TextBlock blk = new TextBlock() { FontWeight = Avalonia.Media.FontWeight.Bold, Text = attributeNames[i], Margin = new Thickness(5), TextWrapping = Avalonia.Media.TextWrapping.Wrap, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
                    Grid.SetColumn(blk, i + 1);
                    previewGrid.Children.Add(blk);
                }
            }
            else
            {
                for (int i = 0; i < Math.Min(attributeNames.Length, columnCount); i++)
                {
                    TextBlock blk;

                    if (i != matchColumn - 1)
                    {
                        blk = new TextBlock() { FontWeight = Avalonia.Media.FontWeight.Bold, Text = attributeNames[i], Margin = new Thickness(5), TextWrapping = Avalonia.Media.TextWrapping.Wrap, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
                    }
                    else
                    {
                        blk = new TextBlock() { FontWeight = Avalonia.Media.FontWeight.Bold, FontStyle = Avalonia.Media.FontStyle.Italic, Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(128, 128, 128)), Text = attributeNames[i] + " " + Zh.T("[match column]"), Margin = new Thickness(5), TextWrapping = Avalonia.Media.TextWrapping.Wrap, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
                    }

                    Grid.SetColumn(blk, i);
                    previewGrid.Children.Add(blk);
                }
            }

            previewGrid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Pixel));

            {
                Canvas canvas = new Canvas() { Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(0, 0, 0)), Height = 1 };
                Grid.SetRow(canvas, 1);
                Grid.SetColumnSpan(canvas, columnCount);
                previewGrid.Children.Add(canvas);
            }

            for (int i = 0; i < previewRows; i++)
            {
                previewGrid.RowDefinitions.Add(new RowDefinition(0, GridUnitType.Auto));


                {
                    Canvas canvas = new Canvas() { Background = Avalonia.Media.Brushes.Transparent, ZIndex = -100 };
                    Grid.SetRow(canvas, i + 2);
                    Grid.SetColumnSpan(canvas, columnCount);

                    canvas.PointerEnter += (s, e) =>
                    {
                        canvas.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(220, 220, 220));
                    };

                    canvas.PointerLeave += (s, e) =>
                    {
                        canvas.Background = Avalonia.Media.Brushes.Transparent;
                    };

                    previewGrid.Children.Add(canvas);
                }

                for (int j = 0; j < attributes[i].Length; j++)
                {
                    string stringValue;
                    bool isString;

                    if (attributes[i][j] is string strVal)
                    {
                        stringValue = strVal;
                        isString = true;
                    }
                    else if (attributes[i][j] is double dblVal)
                    {
                        stringValue = dblVal.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        isString = false;
                    }
                    else
                    {
                        continue;
                    }

                    TextBlock blk;

                    if (j != matchColumn - 1)
                    {
                        blk = new TextBlock() { Text = stringValue, Margin = new Thickness(5), TextWrapping = Avalonia.Media.TextWrapping.Wrap, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, IsHitTestVisible = false };

                        if (isString)
                        {
                            blk.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(0, 78, 138));
                        }
                        else
                        {
                            blk.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(166, 55, 0));
                        }
                    }
                    else
                    {
                        blk = new TextBlock() { FontStyle = Avalonia.Media.FontStyle.Italic, Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(128, 128, 128)), Text = stringValue, Margin = new Thickness(5), TextWrapping = Avalonia.Media.TextWrapping.Wrap, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, IsHitTestVisible = false };
                    }

                    if (j >= attributeNames.Length + 1 || (matchColumn != 1 && j >= attributeNames.Length))
                    {
                        blk.FontStyle = Avalonia.Media.FontStyle.Italic;
                        blk.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(128, 128, 128));
                    }

                    Grid.SetColumn(blk, j);
                    Grid.SetRow(blk, i + 2);
                    previewGrid.Children.Add(blk);
                }
            }

            scroller.Content = previewGrid;
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            int skipLines = (int)(double)parameterValues["Lines to skip:"];
            string separatorString = (string)parameterValues["Separator:"];
            bool separatorRegex = (bool)parameterValues["Regex"];

            int attributeType = (int)parameterValues["Attribute type: "];

            string attributeName = (string)parameterValues["Column header(s):"];
            Attachment attachment = (Attachment)parameterValues["Data file:"];
            int matchColumn = (int)(double)parameterValues["Match column:"];
            string matchAttribute = (string)parameterValues["Match attribute:"];
            string matchAttributeType = (string)parameterValues["Match attribute type:"];
            bool useHeaderRow = (bool)parameterValues["Use first row as header"];

            if (attachment != null)
            {
                Regex separator;

                if (separatorRegex)
                {
                    separator = new Regex(separatorString);
                }
                else
                {
                    separator = new Regex(Regex.Escape(separatorString));
                }

                string[] lines = attachment.GetLines();

                Dictionary<string, object[]> attributes = new Dictionary<string, object[]>();

                string[] attributeNames;

                if (useHeaderRow)
                {
                    try
                    {
                        string[] splitLine = (from el in separator.Split(lines[skipLines]) where !string.IsNullOrEmpty(el) select el).ToArray();
                        attributeNames = splitLine;
                    }
                    catch
                    {
                        attributeNames = new string[0];
                    }
                }
                else
                {
                    attributeNames = (from el in separator.Split(Regex.Unescape(attributeName)) where !string.IsNullOrEmpty(el) select el.Trim()).ToArray();
                }

                for (int i = skipLines + (useHeaderRow ? 1 : 0); i < lines.Length; i++)
                {
                    if (!string.IsNullOrEmpty(lines[i]))
                    {
                        string[] splitLine = (from el in separator.Split(lines[i]) where !string.IsNullOrEmpty(el) select el).ToArray();
                        if (splitLine.Length > matchColumn)
                        {
                            object[] attribute = new object[splitLine.Length];
                            for (int j = 0; j < splitLine.Length; j++)
                            {
                                if (attributeType == 0)
                                {
                                    attribute[j] = splitLine[j];
                                }
                                else if (attributeType == 1)
                                {
                                    if (double.TryParse(splitLine[j], out double parsed))
                                    {
                                        attribute[j] = parsed;
                                    }
                                    else
                                    {
                                        attribute[j] = double.NaN;
                                    }
                                }
                                else if (attributeType == 2)
                                {
                                    if (double.TryParse(splitLine[j], out double parsed))
                                    {
                                        attribute[j] = parsed;
                                    }
                                    else
                                    {
                                        attribute[j] = splitLine[j];
                                    }
                                }
                            }

                            attributes.Add(splitLine[matchColumn - 1], attribute);
                        }
                    }
                }

                Dictionary<double, object[]> doubleAttributes = null;

                if (matchAttributeType == "Number")
                {
                    doubleAttributes = new Dictionary<double, object[]>();

                    foreach (KeyValuePair<string, object[]> kvp in attributes)
                    {
                        if (double.TryParse(kvp.Key, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedKey) && !double.IsNaN(parsedKey))
                        {
                            doubleAttributes[parsedKey] = kvp.Value;
                        }
                    }
                }

                List<TreeNode> nodes = tree.GetChildrenRecursive();

                for (int i = 0; i < nodes.Count; i++)
                {
                    if (matchAttributeType == "Number")
                    {
                        if (nodes[i].Attributes.TryGetValue(matchAttribute, out object matchAttributeObject) && matchAttributeObject != null && matchAttributeObject is double matchAttributeValue && !double.IsNaN(matchAttributeValue))
                        {
                            if (doubleAttributes.TryGetValue(matchAttributeValue, out object[] attribute))
                            {
                                for (int j = 0; j < attribute.Length; j++)
                                {
                                    if (j != matchColumn - 1)
                                    {
                                        int attributeIndex = j;

                                        if (j >= matchColumn - 1 && matchColumn == 1 && attributeNames.Length < attribute.Length)
                                        {
                                            attributeIndex--;
                                        }

                                        nodes[i].Attributes[attributeNames[attributeIndex]] = attribute[j];
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (nodes[i].Attributes.TryGetValue(matchAttribute, out object matchAttributeObject) && matchAttributeObject != null && matchAttributeObject is string matchAttributeValue && !string.IsNullOrEmpty(matchAttributeValue))
                        {
                            if (attributes.TryGetValue(matchAttributeValue, out object[] attribute))
                            {
                                for (int j = 0; j < attribute.Length; j++)
                                {
                                    if (j != matchColumn - 1)
                                    {
                                        int attributeIndex = j;

                                        if (j >= matchColumn - 1 && matchColumn == 1 && attributeNames.Length < attribute.Length)
                                        {
                                            attributeIndex--;
                                        }

                                        if (attributeIndex < attributeNames.Length)
                                        {
                                            nodes[i].Attributes[attributeNames[attributeIndex]] = attribute[j];
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}