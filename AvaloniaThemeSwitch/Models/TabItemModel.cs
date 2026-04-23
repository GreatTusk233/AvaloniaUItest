using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaThemeSwitch.Models
{
    public class TabItemModel
    {
        /// <summary>
        /// 标签页标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 标签页对应的内容控件
        /// </summary>
        public Control Content { get; set; } = new();
        public bool CanClose { get; set; } = true;
    }
}
