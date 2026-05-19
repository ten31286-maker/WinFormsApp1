using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    /// <summary>
    /// Методы расширения для элементов управления
    /// </summary>
    public static class ControlExtensions
    {
        /// <summary>
        /// Добавляет эффект тени к Panel
        /// </summary>
        public static void ShadowEffect(this Panel panel)
        {
            panel.BorderStyle = BorderStyle.Fixed3D;
            panel.BackColor = Color.White;
        }
    }
}
