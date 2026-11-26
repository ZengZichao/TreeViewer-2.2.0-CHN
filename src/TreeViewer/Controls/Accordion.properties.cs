/*
    TreeViewer - Cross-platform software to draw phylogenetic trees
    Copyright (C) 2021  Giorgio Bianchini
 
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

using Avalonia.Data.Converters;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace TreeViewer
{
    public partial class Accordion
    {
        /// <summary>
        /// 定义 <see cref="IsOpen"/> 属性。
        /// </summary>
        public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<Accordion, bool>(nameof(IsOpen), false);

        /// <summary>
        /// 确定 <see cref="Accordion"/> 是否处于展开或折叠状态。
        /// </summary>
        public bool IsOpen
        {
            get => GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="TransitionDuration"/> 属性。
        /// </summary>
        public static readonly StyledProperty<TimeSpan> TransitionDurationProperty = AvaloniaProperty.Register<Accordion, TimeSpan>(nameof(TransitionDuration), TimeSpan.FromMilliseconds(100));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 展开或折叠时动画的时长。
        /// </summary>
        public TimeSpan TransitionDuration
        {
            get => GetValue(TransitionDurationProperty);
            set => SetValue(TransitionDurationProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="AccordionContent"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Control> AccordionContentProperty = AvaloniaProperty.Register<Accordion, Control>(nameof(AccordionContent), null);

        /// <summary>
        /// 确定 <see cref="Accordion"/> 的内容。
        /// </summary>
        public Control AccordionContent
        {
            get => GetValue(AccordionContentProperty);
            set => SetValue(AccordionContentProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="AccordionHeader"/> 属性。
        /// </summary>
        public static readonly StyledProperty<object> AccordionHeaderProperty = AvaloniaProperty.Register<Accordion, object>(nameof(AccordionHeader), null);

        /// <summary>
        /// 确定 <see cref="Accordion"/> 的标题。
        /// </summary>
        public object AccordionHeader
        {
            get => GetValue(AccordionHeaderProperty);
            set => SetValue(AccordionHeaderProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="HeaderBackground"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> HeaderBackgroundProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(HeaderBackground), new SolidColorBrush(Color.FromArgb(0, 0, 0, 0)));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 标题的背景色。
        /// </summary>
        public Brush HeaderBackground
        {
            get => GetValue(HeaderBackgroundProperty);
            set => SetValue(HeaderBackgroundProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="HeaderHoverBackground"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> HeaderHoverBackgroundProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(HeaderHoverBackground), new SolidColorBrush(Color.FromRgb(197, 197, 197)));

        /// <summary>
        /// 确定鼠标悬停在 <see cref="Accordion"/> 标题上时标题的背景色。
        /// </summary>
        public Brush HeaderHoverBackground
        {
            get => GetValue(HeaderHoverBackgroundProperty);
            set => SetValue(HeaderHoverBackgroundProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="HeaderPressedBackground"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> HeaderPressedBackgroundProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(HeaderPressedBackground), new SolidColorBrush(Color.FromRgb(150, 150, 150)));

        /// <summary>
        /// 确定在 <see cref="Accordion"/> 标题上按下鼠标时标题的背景色。
        /// </summary>
        public Brush HeaderPressedBackground
        {
            get => GetValue(HeaderPressedBackgroundProperty);
            set => SetValue(HeaderPressedBackgroundProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="BottomBarBrush"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> BottomBarBrushProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(BottomBarBrush), new SolidColorBrush(Color.FromRgb(0, 114, 178)));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 展开时底部栏的颜色。
        /// </summary>
        public Brush BottomBarBrush
        {
            get => GetValue(BottomBarBrushProperty);
            set => SetValue(BottomBarBrushProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="ContentBackground"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> ContentBackgroundProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(ContentBackground), new SolidColorBrush(Color.FromArgb(0, 0, 0, 0)));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 内容的背景色。
        /// </summary>
        public Brush ContentBackground
        {
            get => GetValue(ContentBackgroundProperty);
            set => SetValue(ContentBackgroundProperty, value);
        }

       /* public static readonly StyledProperty<IBrush> ForegroundProperty = TextBlock.ForegroundProperty.AddOwner<Accordion>();

        public IBrush Foreground
        {
            get { return GetValue(ForegroundProperty); }
            set { SetValue(ForegroundProperty, value); }
        }*/



        /// <summary>
        /// 定义 <see cref="HeaderForeground"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> HeaderForegroundProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(HeaderForeground), new SolidColorBrush(Colors.Black));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 标题的前景色。
        /// </summary>
        public Brush HeaderForeground
        {
            get => GetValue(HeaderForegroundProperty);
            set => SetValue(HeaderForegroundProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="HeaderForegroundOpen"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> HeaderForegroundOpenProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(HeaderForegroundOpen), new SolidColorBrush(Color.FromRgb(0, 114, 178)));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 展开时标题的前景色。
        /// </summary>
        public Brush HeaderForegroundOpen
        {
            get => GetValue(HeaderForegroundOpenProperty);
            set => SetValue(HeaderForegroundOpenProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="HeaderForegroundClosed"/> 属性。
        /// </summary>
        public static readonly StyledProperty<Brush> HeaderForegroundClosedProperty = AvaloniaProperty.Register<Accordion, Brush>(nameof(HeaderForegroundClosed), new SolidColorBrush(Colors.Black));

        /// <summary>
        /// 确定 <see cref="Accordion"/> 折叠时标题的前景色。
        /// </summary>
        public Brush HeaderForegroundClosed
        {
            get => GetValue(HeaderForegroundClosedProperty);
            set => SetValue(HeaderForegroundClosedProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="BottomBarThickness"/> 属性。
        /// </summary>
        public static readonly StyledProperty<double> BottomBarThicknessProperty = AvaloniaProperty.Register<Accordion, double>(nameof(BottomBarThickness), 4);

        /// <summary>
        /// 确定 <see cref="Accordion"/> 展开时底部栏的粗细。
        /// </summary>
        public double BottomBarThickness
        {
            get => GetValue(BottomBarThicknessProperty);
            set => SetValue(BottomBarThicknessProperty, value);
        }

        /// <summary>
        /// 定义 <see cref="ArrowSize"/> 属性。
        /// </summary>
        public static readonly StyledProperty<double> ArrowSizeProperty = AvaloniaProperty.Register<Accordion, double>(nameof(ArrowSize), 18);

        /// <summary>
        /// 确定用于指示 <see cref="Accordion"/> 状态的箭头大小。
        /// </summary>
        public double ArrowSize
        {
            get => GetValue(ArrowSizeProperty);
            set => SetValue(ArrowSizeProperty, value);
        }

        /// <summary>
        /// 折叠面板标题中箭头的可能位置。
        /// </summary>
        public enum ArrowPositions
        {
            /// <summary>
            /// 不显示任何箭头。
            /// </summary>
            Neither = 0b00,

            /// <summary>
            /// 在左侧显示一个箭头。
            /// </summary>
            Left = 0b01,

            /// <summary>
            /// 在右侧显示一个箭头。
            /// </summary>
            Right = 0b10,

            /// <summary>
            /// 在折叠面板标题的左右两侧均显示箭头。
            /// </summary>
            Both = 0b11
        }

        /// <summary>
        /// 定义 <see cref="ArrowPosition"/> 属性。
        /// </summary>
        public static readonly StyledProperty<ArrowPositions> ArrowPositionProperty = AvaloniaProperty.Register<Accordion, ArrowPositions>(nameof(ArrowPosition), ArrowPositions.Left);

        /// <summary>
        /// 确定用于指示 <see cref="Accordion"/> 状态的箭头位置。
        /// </summary>
        public ArrowPositions ArrowPosition
        {
            get => GetValue(ArrowPositionProperty);
            set => SetValue(ArrowPositionProperty, value);
        }
    }

    /// <summary>
    /// 将 <see cref="Accordion.ArrowPositions"/> 转换为 <see cref="bool"/> 值。
    /// </summary>
    public class AccordionArrowPositionConverter : IValueConverter
    {
        /// <inheritdoc/>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Accordion.ArrowPositions pos && parameter is string s && int.TryParse(s, out int i))
            {
                return (((int)pos) & i) != 0;
            }
            else
            {
                return false;
            }
        }

        /// <inheritdoc/>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b && b)
            {
                return Accordion.ArrowPositions.Both;
            }
            else
            {
                return Accordion.ArrowPositions.Neither;
            }
        }
    }

    /// <summary>
    /// 将折叠面板的展开状态转换为折叠面板箭头的旋转角度。
    /// </summary>
    public class AccordionAngleConverter
    {
        internal bool ReturnLastValue { private get; set; } = false;

        private TransformOperations LastValue = TransformOperations.Identity;
        private static TransformOperations Rotate180Transform { get; }

        static AccordionAngleConverter()
        {
            TransformOperations.Builder builder = new TransformOperations.Builder(1);
            builder.AppendRotate(Math.PI);
            Rotate180Transform = builder.Build();
        }

        /// <inheritdoc/>
        public TransformOperations Convert(bool value)
        {
            if (ReturnLastValue)
            {
                return LastValue;
            }

            if (value)
            {
                LastValue = Rotate180Transform;
                return Rotate180Transform;
            }
            else
            {
                LastValue = TransformOperations.Identity;
                return TransformOperations.Identity;
            }
        }
    }


    /// <summary>
    /// 将折叠面板的展开状态转换为容器的高度。
    /// </summary>
    public class AccordionHeightConverter
    {
        internal Border ContentGrid { private get; set; } = null;
        internal Accordion Parent { private get; set; } = null;

        internal bool ReturnLastValue { private get; set; } = false;

        private double LastValue = 0;

        /// <inheritdoc/>
        public double Convert(bool value)
        {
            if (ReturnLastValue)
            {
                return LastValue;
            }

            if (value)
            {
                if (ContentGrid != null && Parent != null)
                {
                    ContentGrid.Measure(new Avalonia.Size(Parent.Bounds.Width - 20, double.PositiveInfinity));

                    LastValue = ContentGrid.DesiredSize.Height;
                    return LastValue;
                }
                else
                {
                    LastValue = 0;
                    return 0;
                }
            }
            else
            {
                LastValue = 0;
                return 0;
            }
        }
    }
}
