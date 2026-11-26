// TreeViewer 2.2.0 Chinese Localization
// SPDX-License-Identifier: AGPL-3.0-only

using Avalonia.Controls;
using Avalonia.Controls.Platform;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TreeViewer
{
    internal class ZhSystemDialog : ISystemDialogImpl
    {
        private readonly ISystemDialogImpl inner;

        public ZhSystemDialog(ISystemDialogImpl inner)
        {
            this.inner = inner;
        }

        public async Task<string[]> ShowFileDialogAsync(FileDialog dialog, Window parent)
        {
            string title = dialog.Title;
            List<FileDialogFilter> originalFilters = dialog.Filters;
            List<FileDialogFilter> translatedFilters = null;

            dialog.Title = Zh.T(title);
            if (originalFilters != null)
            {
                translatedFilters = new List<FileDialogFilter>(originalFilters.Count);
                foreach (FileDialogFilter filter in originalFilters)
                {
                    translatedFilters.Add(new FileDialogFilter { Name = Zh.T(filter.Name), Extensions = filter.Extensions });
                }

                dialog.Filters = translatedFilters;
            }

            try
            {
                return await inner.ShowFileDialogAsync(dialog, parent);
            }
            finally
            {
                dialog.Title = title;
                dialog.Filters = originalFilters;
            }
        }

        public async Task<string> ShowFolderDialogAsync(OpenFolderDialog dialog, Window parent)
        {
            string title = dialog.Title;
            dialog.Title = Zh.T(title);

            try
            {
                return await inner.ShowFolderDialogAsync(dialog, parent);
            }
            finally
            {
                dialog.Title = title;
            }
        }
    }
}
