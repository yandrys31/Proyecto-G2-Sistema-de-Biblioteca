using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public static class RedondeoHelper
{
    /// <summary>
    /// Redondea las esquinas de un control o formulario.
    /// </summary>
    /// <param name="control">Control o Form a redondear.</param>
    /// <param name="radio">Radio de curvatura en píxeles.</param>
    public static void Redondear(Control control, int radio)
    {
        if (control == null || radio <= 0) return;

        AplicarRegion(control, radio);

        control.SizeChanged -= Control_SizeChanged;
        control.Tag = radio;
        control.SizeChanged += Control_SizeChanged;
    }

    public static void RedondearControles(Control.ControlCollection controles, int radio, params Type[]? tiposPermitidos)
    {
        foreach (Control ctrl in controles)
        {
            bool coincide = tiposPermitidos == null || tiposPermitidos.Length == 0 ||
                            Array.Exists(tiposPermitidos, t => t.IsInstanceOfType(ctrl));

            if (coincide)
            {
                Redondear(ctrl, radio);
            }

            if (ctrl.HasChildren)
            {
                RedondearControles(ctrl.Controls, radio, tiposPermitidos);
            }
        }
    }

    private static void Control_SizeChanged(object? sender, EventArgs e)
    {
        if (sender is Control ctrl && ctrl.Tag is int radio)
        {
            AplicarRegion(ctrl, radio);
        }
    }

    private static void AplicarRegion(Control control, int radio)
    {
        int diametro = radio * 2;
        Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
        if (rect.Width < diametro) diametro = Math.Max(2, rect.Width);
        if (rect.Height < diametro) diametro = Math.Max(2, rect.Height);

        using (GraphicsPath path = new GraphicsPath())
        {
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, diametro, diametro, 180, 90);
            path.AddArc(rect.Right - diametro, rect.Y, diametro, diametro, 270, 90);
            path.AddArc(rect.Right - diametro, rect.Bottom - diametro, diametro, diametro, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diametro, diametro, diametro, 90, 90);
            path.CloseFigure();

            Region? regionAnterior = control.Region;
            control.Region = new Region(path);
            regionAnterior?.Dispose();
        }
    }
}