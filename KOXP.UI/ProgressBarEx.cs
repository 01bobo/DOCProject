using System.Drawing;
using System.Windows.Forms;

namespace KOXP.UI;

public class ProgressBarEx : ProgressBar
{
	private SolidBrush? brush;

	public ProgressBarEx()
	{
		SetStyle(ControlStyles.UserPaint, value: true);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		if (brush == null || brush.Color != ForeColor)
		{
			brush = new SolidBrush(ForeColor);
		}
		Rectangle bounds = new Rectangle(0, 0, base.Width, base.Height);
		if (ProgressBarRenderer.IsSupported)
		{
			ProgressBarRenderer.DrawHorizontalBar(e.Graphics, bounds);
		}
		bounds.Width = (int)((double)bounds.Width * ((double)base.Value / (double)base.Maximum)) - 4;
		bounds.Height -= 4;
		e.Graphics.FillRectangle(brush, 2, 2, bounds.Width, bounds.Height);
	}
}
