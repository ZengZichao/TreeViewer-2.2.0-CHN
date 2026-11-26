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

using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaColorPicker;
using System.Threading.Tasks;

namespace TreeViewer
{
    public partial class ColourPickerWindow : ChildWindow, IColorPickerWindow
    {
        /// <summary>
        /// <see cref="ColorPicker"/> 中当前选定的颜色。
        /// </summary>
        public Color Color
        {
            get => this.FindControl<ColorPicker>("ColorPicker").Color;
            set
            {
                this.FindControl<ColorPicker>("ColorPicker").Color = value;
            }
        }

        /// <summary>
        /// 表示先前选定的 <see cref="Avalonia.Media.Color"/>（例如，如果使用 <see cref="ColorPicker"/> 更改对象的颜色，则该值表示对象先前的颜色）。设置为 <see langword="null" /> 可隐藏先前颜色的显示。
        /// </summary>
        public Color? PreviousColor
        {
            get => this.FindControl<ColorPicker>("ColorPicker").PreviousColor;
            set
            {
                this.FindControl<ColorPicker>("ColorPicker").PreviousColor = value;
            }
        }

        private bool Result = false;

        /// <summary>
        /// 创建新的 <see cref="ColorPickerWindow"/> 实例。
        /// </summary>
        public ColourPickerWindow()
        {
            this.InitializeComponent();

            this.FindControl<ColorPicker>("ColorPicker").FindControl<TextBox>("Hex_Box").Padding = new Thickness(5, 2, 5, 2);

            this.FindControl<Button>("OKButton").Click += (s, e) =>
            {
                this.Result = true;
                this.Close();
            };

            this.FindControl<Button>("CancelButton").Click += (s, e) =>
            {
                this.Result = false;
                this.Close();
            };
        }

        /// <summary>
        /// 创建新的 <see cref="ColorPickerWindow"/> 实例，并将 <see cref="Color"/> 和 <see cref="PreviousColor"/> 设置为指定的值。
        /// </summary>
        /// <param name="previousColor">先前选择的颜色。</param>
        public ColourPickerWindow(Color? previousColor) : this()
        {
            this.PreviousColor = previousColor;

            if (previousColor != null)
            {
                this.Color = previousColor.Value;
            }
        }

        /// <summary>
        /// 将 <see cref="ColorPickerWindow"/> 显示为对话框。
        /// </summary>
        /// <param name="parent"><see cref="ColorPickerWindow"/> 的所有者窗口。</param>
        /// <returns>如果用户单击“OK”按钮，则返回选定的 <see cref="Avalonia.Media.Color"/>；否则返回 <see langword="null"/>。</returns>
        public new async Task<Color?> ShowDialog(Window parent)
        {
            await this.ShowDialog2(parent);

            if (this.Result)
            {
                return this.Color;
            }
            else
            {
                return null;
            }
        }


        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
